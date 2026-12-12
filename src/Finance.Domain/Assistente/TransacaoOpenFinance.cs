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

    /// <summary>Transferência entre contas próprias, pagamento de fatura ou investimento: não entra nos totais.</summary>
    public bool MovimentacaoInterna => ContrapartidaId is not null || Investimento;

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

    /// <summary>Liga duas transações da mesma pessoa como as duas pontas de uma movimentação interna.</summary>
    public static void Parear(TransacaoOpenFinance saida, TransacaoOpenFinance entrada)
    {
        if (saida.Id == entrada.Id || saida.PessoaId != entrada.PessoaId)
            throw new InvalidOperationException("Só transações diferentes da mesma pessoa formam um par.");
        if (saida.ContrapartidaId is not null || entrada.ContrapartidaId is not null)
            throw new InvalidOperationException("A transação já faz parte de um par.");
        if (saida.ContrapartidaRecusada || entrada.ContrapartidaRecusada)
            throw new InvalidOperationException("A pessoa já recusou um par para esta transação.");
        saida.ContrapartidaId = entrada.Id;
        entrada.ContrapartidaId = saida.Id;
    }

    /// <summary>Desfaz o par e impede que qualquer uma das duas volte a ser pareada automaticamente.</summary>
    public static void Desfazer(TransacaoOpenFinance uma, TransacaoOpenFinance outra)
        => Romper(uma, outra, recusadoPelaPessoa: true);

    /// <summary>
    /// Desfaz um par automático que deixou de valer quando a conciliação foi refeita (por exemplo,
    /// chegou uma transação que empata com ele). Não é recusa: as duas podem ser pareadas de novo.
    /// </summary>
    public static void Separar(TransacaoOpenFinance uma, TransacaoOpenFinance outra)
        => Romper(uma, outra, recusadoPelaPessoa: false);

    /// <summary>
    /// Marca ou desmarca como investimento conforme a conciliação reconheceu. Respeita a recusa
    /// da pessoa. Devolve verdadeiro quando a marcação mudou.
    /// </summary>
    public bool DefinirInvestimento(bool reconhecido)
    {
        var novo = reconhecido && !InvestimentoRecusado;
        if (novo == Investimento) return false;
        Investimento = novo;
        return true;
    }

    /// <summary>A pessoa diz que não é investimento: volta aos totais e não é marcada de novo.</summary>
    public void RecusarInvestimento()
    {
        if (!Investimento) throw new InvalidOperationException("A transação não está marcada como investimento.");
        Investimento = false;
        InvestimentoRecusado = true;
    }

    private static void Romper(TransacaoOpenFinance uma, TransacaoOpenFinance outra, bool recusadoPelaPessoa)
    {
        if (uma.ContrapartidaId != outra.Id || outra.ContrapartidaId != uma.Id)
            throw new InvalidOperationException("As transações não formam um par.");
        foreach (var transacao in new[] { uma, outra })
        {
            transacao.ContrapartidaId = null;
            transacao.ContrapartidaRecusada |= recusadoPelaPessoa;
        }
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
