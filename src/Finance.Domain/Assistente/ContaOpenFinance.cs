namespace Finance.Domain.Assistente;

public sealed class ContaOpenFinance
{
    public Guid Id { get; private set; }
    public Guid PessoaId { get; private set; }
    public Guid ConexaoId { get; private set; }
    public string AccountId { get; private set; } = "";
    public string Tipo { get; private set; } = "";
    public string? Subtipo { get; private set; }
    public string? Numero { get; private set; }
    public string? Nome { get; private set; }
    public string? NomeComercial { get; private set; }
    public decimal? Saldo { get; private set; }
    public string? Moeda { get; private set; }
    public DateTimeOffset AtualizadaEm { get; private set; }

    private ContaOpenFinance() { }

    public ContaOpenFinance(
        Guid id,
        Guid pessoaId,
        Guid conexaoId,
        string accountId,
        string tipo,
        string? subtipo,
        string? numero,
        string? nome,
        string? nomeComercial,
        decimal? saldo,
        string? moeda,
        DateTimeOffset atualizadaEm)
    {
        if (id == Guid.Empty || pessoaId == Guid.Empty || conexaoId == Guid.Empty)
            throw new ArgumentException("Identidades obrigatorias.");
        if (string.IsNullOrWhiteSpace(accountId) || accountId.Trim().Length > 200)
            throw new ArgumentException("AccountId invalido.", nameof(accountId));

        Id = id;
        PessoaId = pessoaId;
        ConexaoId = conexaoId;
        AccountId = accountId.Trim();
        Tipo = NormalizarObrigatorio(tipo, 30, nameof(tipo));
        Subtipo = Normalizar(subtipo, 50);
        Numero = Normalizar(numero, 100);
        Nome = Normalizar(nome, 200);
        NomeComercial = Normalizar(nomeComercial, 200);
        Saldo = saldo;
        Moeda = Normalizar(moeda, 3);
        AtualizadaEm = atualizadaEm;
    }

    public void Atualizar(
        string tipo,
        string? subtipo,
        string? numero,
        string? nome,
        string? nomeComercial,
        decimal? saldo,
        string? moeda,
        DateTimeOffset atualizadaEm)
    {
        Tipo = NormalizarObrigatorio(tipo, 30, nameof(tipo));
        Subtipo = Normalizar(subtipo, 50);
        Numero = Normalizar(numero, 100);
        Nome = Normalizar(nome, 200);
        NomeComercial = Normalizar(nomeComercial, 200);
        Saldo = saldo;
        Moeda = Normalizar(moeda, 3);
        AtualizadaEm = atualizadaEm;
    }

    private static string NormalizarObrigatorio(string valor, int tamanho, string nome)
        => Normalizar(valor, tamanho) ?? throw new ArgumentException("Valor obrigatorio.", nome);

    private static string? Normalizar(string? valor, int tamanho)
    {
        if (valor is null) return null;
        var normalizado = valor.Trim();
        if (normalizado.Length == 0) return null;
        if (normalizado.Length > tamanho)
            throw new ArgumentException($"Valor deve ter no maximo {tamanho} caracteres.");
        return normalizado;
    }
}
