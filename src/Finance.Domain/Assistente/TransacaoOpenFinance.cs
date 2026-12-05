namespace Finance.Domain.Assistente;

public sealed class TransacaoOpenFinance
{
    public Guid Id { get; private set; }
    public Guid PessoaId { get; private set; }
    public Guid ContaId { get; private set; }
    public string TransactionId { get; private set; } = "";
    public DateTimeOffset Data { get; private set; }
    public string Descricao { get; private set; } = "";
    public decimal Valor { get; private set; }
    public string Moeda { get; private set; } = "";
    public string? Estado { get; private set; }
    public string? Tipo { get; private set; }
    public string? CategoriaPessoal { get; private set; }
    public string? DescricaoPessoal { get; private set; }
    public string Revisao { get; private set; } = "pendente";
    public bool RequerConciliacao { get; private set; }
    public bool ConciliacaoDefinidaPelaPessoa { get; private set; }
    public DateTimeOffset AtualizadaEm { get; private set; }

    private TransacaoOpenFinance() { }

    public TransacaoOpenFinance(
        Guid id, Guid pessoaId, Guid contaId, string transactionId,
        DateTimeOffset data, string descricao, decimal valor, string moeda,
        string? estado, string? tipo, DateTimeOffset atualizadaEm)
    {
        if (id == Guid.Empty || pessoaId == Guid.Empty || contaId == Guid.Empty)
            throw new ArgumentException("Identidades obrigatorias.");
        if (string.IsNullOrWhiteSpace(transactionId) || transactionId.Trim().Length > 200)
            throw new ArgumentException("TransactionId invalido.", nameof(transactionId));
        Id = id;
        PessoaId = pessoaId;
        ContaId = contaId;
        TransactionId = transactionId.Trim();
        Data = data;
        Descricao = NormalizarObrigatorio(descricao, 500, nameof(descricao));
        Valor = valor;
        Moeda = NormalizarObrigatorio(moeda, 3, nameof(moeda));
        Estado = Normalizar(estado, 30);
        Tipo = Normalizar(tipo, 50);
        Revisao = "pendente";
        RequerConciliacao = ClassificarConciliacao(estado, tipo);
        AtualizadaEm = atualizadaEm;
    }

    public void Atualizar(
        DateTimeOffset data, string descricao, decimal valor, string moeda,
        string? estado, string? tipo, DateTimeOffset atualizadaEm)
    {
        Data = data;
        Descricao = NormalizarObrigatorio(descricao, 500, nameof(descricao));
        Valor = valor;
        Moeda = NormalizarObrigatorio(moeda, 3, nameof(moeda));
        Estado = Normalizar(estado, 30);
        Tipo = Normalizar(tipo, 50);
        if (!ConciliacaoDefinidaPelaPessoa)
            RequerConciliacao = ClassificarConciliacao(estado, tipo);
        AtualizadaEm = atualizadaEm;
    }

    public void Revisar(string revisao, string? categoriaPessoal, string? descricaoPessoal, bool? requerConciliacao)
    {
        if (revisao is not ("pendente" or "confirmada" or "descartada" or "requer_conciliacao"))
            throw new ArgumentException("Estado de revisão inválido.", nameof(revisao));
        Revisao = revisao;
        CategoriaPessoal = Normalizar(categoriaPessoal, 100);
        DescricaoPessoal = Normalizar(descricaoPessoal, 500);
        if (requerConciliacao.HasValue)
        {
            RequerConciliacao = requerConciliacao.Value;
            ConciliacaoDefinidaPelaPessoa = true;
        }
    }

    public bool SugerirCategoria(string? categoria)
    {
        if (!string.IsNullOrWhiteSpace(CategoriaPessoal)) return false;
        var normalizada = Normalizar(categoria, 100);
        if (normalizada is null) return false;
        CategoriaPessoal = normalizada;
        return true;
    }

    private static bool ClassificarConciliacao(string? estado, string? tipo)
        => string.Equals(tipo, "TRANSFER", StringComparison.OrdinalIgnoreCase)
            || string.Equals(estado, "PENDING", StringComparison.OrdinalIgnoreCase);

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
