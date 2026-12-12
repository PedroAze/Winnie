namespace Finance.Domain.Assistente;

public sealed class TransacaoOpenFinance
{
    public Guid Id { get; private set; }
    public Guid PessoaId { get; private set; }
    public Guid ContaId { get; private set; }
    public string TransactionId { get; private set; } = "";
    public DateTimeOffset Data { get; private set; }
    public string Descricao { get; private set; } = "";
    /// <summary>Valor como o banco enviou. O sinal depende do tipo de conta (no cartão, compra vem positiva).</summary>
    public decimal Valor { get; private set; }
    /// <summary>
    /// Valor do ponto de vista da pessoa: negativo quando o dinheiro saiu, positivo quando entrou,
    /// em qualquer tipo de conta. É o que os resumos somam.
    /// </summary>
    public decimal ValorEfetivo { get; private set; }
    public string Moeda { get; private set; } = "";
    public string? Estado { get; private set; }
    public string? Tipo { get; private set; }
    public string? CategoriaPessoal { get; private set; }
    public string? DescricaoPessoal { get; private set; }
    public string Revisao { get; private set; } = "pendente";
    public bool RequerConciliacao { get; private set; }
    public bool ConciliacaoDefinidaPelaPessoa { get; private set; }
    /// <summary>A outra ponta de uma movimentação interna (transferência entre contas próprias ou pagamento de fatura).</summary>
    public Guid? ContrapartidaId { get; private set; }
    /// <summary>A pessoa desfez um par desta transação; ela não volta a ser pareada automaticamente.</summary>
    public bool ContrapartidaRecusada { get; private set; }
    /// <summary>Aplicação ou resgate de investimento da própria pessoa; fica fora dos totais, como um par.</summary>
    public bool Investimento { get; private set; }
    /// <summary>A pessoa disse que não é investimento; a marcação automática não volta.</summary>
    public bool InvestimentoRecusado { get; private set; }
    public DateTimeOffset AtualizadaEm { get; private set; }

    /// <summary>Transfer between own accounts, card bill payment or investment: left out of the totals.</summary>
    public bool IsInternalMovement => ContrapartidaId is not null || Investimento;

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
        ValorEfetivo = CalcularValorEfetivo(valor, Tipo);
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
        ValorEfetivo = CalcularValorEfetivo(valor, Tipo);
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

    /// <summary>Links two transactions of the same person as the two sides of an internal transfer.</summary>
    public static void Pair(TransacaoOpenFinance outgoing, TransacaoOpenFinance incoming)
    {
        if (outgoing.Id == incoming.Id || outgoing.PessoaId != incoming.PessoaId)
            throw new InvalidOperationException("Only two different transactions of the same person can be paired.");
        if (outgoing.ContrapartidaId is not null || incoming.ContrapartidaId is not null)
            throw new InvalidOperationException("The transaction is already paired.");
        if (outgoing.ContrapartidaRecusada || incoming.ContrapartidaRecusada)
            throw new InvalidOperationException("The person already rejected a pair for this transaction.");
        outgoing.ContrapartidaId = incoming.Id;
        incoming.ContrapartidaId = outgoing.Id;
    }

    /// <summary>
    /// Breaks an automatic pair that no longer holds after reconciliation ran again (for example,
    /// a new transaction now ties with it). Both transactions can be paired again later.
    /// </summary>
    public static void Unpair(TransacaoOpenFinance one, TransacaoOpenFinance other)
    {
        if (one.ContrapartidaId != other.Id || other.ContrapartidaId != one.Id)
            throw new InvalidOperationException("The transactions are not paired with each other.");
        one.ContrapartidaId = null;
        other.ContrapartidaId = null;
    }

    /// <summary>The person says the pair is wrong: it is broken and neither side is paired automatically again.</summary>
    public static void RejectPair(TransacaoOpenFinance one, TransacaoOpenFinance other)
    {
        Unpair(one, other);
        one.ContrapartidaRecusada = true;
        other.ContrapartidaRecusada = true;
    }

    /// <summary>Marks or unmarks the transaction as an investment movement, unless the person rejected the mark.</summary>
    public void ApplyInvestmentRecognition(bool recognized)
        => Investimento = recognized && !InvestimentoRecusado;

    /// <summary>The person says it is not an investment: it goes back into the totals and is never marked again.</summary>
    public void RejectInvestment()
    {
        if (!Investimento) throw new InvalidOperationException("The transaction is not marked as an investment.");
        Investimento = false;
        InvestimentoRecusado = true;
    }

    // Medido nos dados do Pluggy (spec 019): DEBIT é sempre saída e CREDIT sempre entrada,
    // mas o sinal do valor se inverte no cartão. Sem tipo reconhecido, vale o sinal.
    private static decimal CalcularValorEfetivo(decimal valor, string? tipo) => tipo?.ToUpperInvariant() switch
    {
        "DEBIT" => -Math.Abs(valor),
        "CREDIT" => Math.Abs(valor),
        _ => valor
    };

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
