using Microsoft.Data.SqlClient;
using Npgsql;

var aplicar = args.Contains("--aplicar", StringComparer.OrdinalIgnoreCase);
var confirmouBackup = args.Contains("--backup-confirmado", StringComparer.OrdinalIgnoreCase);
var origemTexto = Environment.GetEnvironmentVariable("FINANCE_MIGRACAO_SQLSERVER");
var destinoTexto = Environment.GetEnvironmentVariable("FINANCE_MIGRACAO_POSTGRES");

if (string.IsNullOrWhiteSpace(origemTexto) || string.IsNullOrWhiteSpace(destinoTexto))
    throw new InvalidOperationException("Defina FINANCE_MIGRACAO_SQLSERVER e FINANCE_MIGRACAO_POSTGRES fora do código-fonte.");
if (aplicar && !confirmouBackup)
    throw new InvalidOperationException("Para copiar, informe --aplicar --backup-confirmado após salvar um backup do SQL Server.");

var tabelas = new[]
{
    "AspNetRoles", "AspNetUsers", "EstabelecimentosCnpj", "RegrasCategoriaEstabelecimento",
    "AspNetRoleClaims", "AspNetUserClaims", "AspNetUserLogins", "AspNetUserRoles", "AspNetUserTokens",
    "Pessoas", "ConexoesOpenFinance", "Instalacoes", "ContasOpenFinance", "Observacoes",
    "TransacoesOpenFinance", "MovimentacoesPessoais"
};

await using var origem = new SqlConnection(origemTexto);
await using var destino = new NpgsqlConnection(destinoTexto);
await origem.OpenAsync();
await destino.OpenAsync();

var contagensOrigem = new Dictionary<string, long>();
foreach (var tabela in tabelas)
    contagensOrigem[tabela] = await ContarSqlServer(origem, tabela);

Console.WriteLine("Prévia de contagens (origem SQL Server):");
foreach (var item in contagensOrigem) Console.WriteLine($"- {item.Key}: {item.Value}");

if (!aplicar)
{
    Console.WriteLine("Simulação concluída. Nenhum dado foi alterado.");
    return;
}

foreach (var tabela in tabelas)
{
    if (await ContarPostgreSql(destino, tabela) != 0)
        throw new InvalidOperationException($"O destino não está vazio: {tabela}. A cópia foi cancelada.");
}

await using var transacao = await destino.BeginTransactionAsync();
try
{
    foreach (var tabela in tabelas)
        await CopiarTabela(origem, destino, tabela);

    foreach (var tabela in tabelas)
    {
        var destinoContagem = await ContarPostgreSql(destino, tabela);
        if (destinoContagem != contagensOrigem[tabela])
            throw new InvalidOperationException($"Contagem divergente em {tabela}. A transação será desfeita.");
    }

    await AjustarSequencias(destino, "AspNetRoleClaims", "Id");
    await AjustarSequencias(destino, "AspNetUserClaims", "Id");
    await transacao.CommitAsync();
    Console.WriteLine("Cópia concluída e validada por contagens agregadas.");
}
catch
{
    await transacao.RollbackAsync();
    throw;
}

static async Task<long> ContarSqlServer(SqlConnection conexao, string tabela)
{
    await using var comando = new SqlCommand($"SELECT COUNT_BIG(*) FROM [{tabela}]", conexao);
    return Convert.ToInt64(await comando.ExecuteScalarAsync());
}

static async Task<long> ContarPostgreSql(NpgsqlConnection conexao, string tabela)
{
    await using var comando = new NpgsqlCommand($"SELECT COUNT(*) FROM {Identificador(tabela)}", conexao);
    return Convert.ToInt64(await comando.ExecuteScalarAsync());
}

static async Task CopiarTabela(SqlConnection origem, NpgsqlConnection destino, string tabela)
{
    await using var consultar = new SqlCommand($"SELECT * FROM [{tabela}]", origem);
    await using var leitor = await consultar.ExecuteReaderAsync();
    var colunas = Enumerable.Range(0, leitor.FieldCount).Select(leitor.GetName).ToArray();
    var copy = $"COPY {Identificador(tabela)} ({string.Join(", ", colunas.Select(Identificador))}) FROM STDIN (FORMAT BINARY)";
    using var importador = destino.BeginBinaryImport(copy);
    while (await leitor.ReadAsync())
    {
        importador.StartRow();
        for (var indice = 0; indice < leitor.FieldCount; indice++)
        {
            if (await leitor.IsDBNullAsync(indice)) importador.WriteNull();
            else if (string.Equals(leitor.GetDataTypeName(indice), "date", StringComparison.OrdinalIgnoreCase)
                && leitor.GetValue(indice) is DateTime data) importador.Write(DateOnly.FromDateTime(data));
            else importador.Write(leitor.GetValue(indice));
        }
    }
    importador.Complete();
}

static async Task AjustarSequencias(NpgsqlConnection conexao, string tabela, string coluna)
{
    var tabelaParaSequencia = $"\"{tabela}\"";
    var sql = $"SELECT setval(pg_get_serial_sequence('{tabelaParaSequencia}', '{coluna}'), COALESCE((SELECT MAX({Identificador(coluna)}) FROM {Identificador(tabela)}), 1), true)";
    await using var comando = new NpgsqlCommand(sql, conexao);
    await comando.ExecuteNonQueryAsync();
}

static string Identificador(string valor) => $"\"{valor.Replace("\"", "\"\"")}\"";
