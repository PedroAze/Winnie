using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Finance.Api.Tests.Assistente;

// As migrations renomeiam tabelas e colunas à mão (para não perder dados); este teste garante que
// o resultado é o mesmo esquema que o modelo atual criaria do zero.
public class EsquemaMigradoTests
{
    // Sem column_default: AddColumn em tabela com linhas exige um DEFAULT que o modelo não declara.
    private const string Colunas = """
        SELECT table_name || '.' || column_name || ' ' || data_type || ' null=' || is_nullable
        FROM information_schema.columns
        WHERE table_schema = 'public' AND table_name <> '__EFMigrationsHistory'
        """;

    private const string Restricoes = """
        SELECT rel.relname || ' ' || con.conname || ' ' || pg_get_constraintdef(con.oid)
        FROM pg_constraint con
        JOIN pg_class rel ON rel.oid = con.conrelid
        JOIN pg_namespace ns ON ns.oid = rel.relnamespace
        WHERE ns.nspname = 'public' AND rel.relname <> '__EFMigrationsHistory'
        """;

    private const string Indices = """
        SELECT indexdef FROM pg_indexes
        WHERE schemaname = 'public' AND tablename <> '__EFMigrationsHistory'
        """;

    [Fact]
    public async Task Banco_migrado_tem_as_mesmas_colunas_que_o_modelo_atual()
    {
        var (migrado, criado) = await LerDosDoisBancosAsync(Colunas);
        AssertMesmoEsquema(criado, migrado);
    }

    [Fact]
    public async Task Banco_migrado_tem_as_mesmas_restricoes_que_o_modelo_atual()
    {
        var (migrado, criado) = await LerDosDoisBancosAsync(Restricoes);
        AssertMesmoEsquema(criado, migrado);
    }

    [Fact]
    public async Task Banco_migrado_tem_os_mesmos_indices_que_o_modelo_atual()
    {
        var (migrado, criado) = await LerDosDoisBancosAsync(Indices);
        AssertMesmoEsquema(criado, migrado);
    }

    private static void AssertMesmoEsquema(List<string> criado, List<string> migrado)
    {
        Assert.Empty(criado.Except(migrado));
        Assert.Empty(migrado.Except(criado));
    }

    private static async Task<(List<string> Migrado, List<string> Criado)> LerDosDoisBancosAsync(string consulta)
    {
        using var migrado = new AssistenteFixture();
        using var criado = new AssistenteFixture(migrar: false);
        await using (var db = criado.Context())
        {
            await db.Database.EnsureCreatedAsync();
        }

        return (await LerAsync(migrado.ConnectionString, consulta), await LerAsync(criado.ConnectionString, consulta));
    }

    private static async Task<List<string>> LerAsync(string connectionString, string consulta)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(consulta, connection);
        await using var reader = await command.ExecuteReaderAsync();
        var linhas = new List<string>();
        while (await reader.ReadAsync())
        {
            linhas.Add(reader.GetString(0));
        }

        linhas.Sort(StringComparer.Ordinal);
        return linhas;
    }
}
