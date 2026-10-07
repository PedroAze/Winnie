namespace Finance.Domain.Assistente;

public sealed record DadosMovimentacao(decimal Valor, string Moeda, string Tipo, DateOnly Data,
    string Categoria = "nao_identificada", string? Fonte = null, string? Descricao = null);

public sealed class MovimentacaoPessoal
{
    public Guid Id { get; private set; }
    public Guid PessoaId { get; private set; }
    public Guid ObservacaoId { get; private set; }
    public string Banco { get; private set; } = "";
    public decimal Valor { get; private set; }
    public string Moeda { get; private set; } = "";
    public string Tipo { get; private set; } = "";
    public DateOnly Data { get; private set; }
    public string Categoria { get; private set; } = "";
    public string? Fonte { get; private set; }
    public string? Descricao { get; private set; }
    public string Confirmacao { get; private set; } = "";
    public string ProcedenciaData { get; private set; } = "";
    public MovimentacaoPessoal(Guid id, Guid pessoaId, Guid observacaoId, string banco,
        DadosMovimentacao dados, string confirmacao = "pessoa", string procedenciaData = "pessoa") {
        if (id == Guid.Empty || pessoaId == Guid.Empty || observacaoId == Guid.Empty)
            throw new ArgumentException("Identidade obrigatoria.");
        if (banco is not ("nubank" or "itau" or "bradesco")) throw new ArgumentException("Banco invalido.");
        if (confirmacao is not ("automatica" or "pessoa")) throw new ArgumentException("Confirmacao invalida.");
        if (procedenciaData is not ("notificacao" or "estimada_recebimento" or "pessoa")) throw new ArgumentException("Procedencia invalida.");
        Validar(dados);
        Id = id; PessoaId = pessoaId; ObservacaoId = observacaoId; Banco = banco;
        Aplicar(dados); Confirmacao = confirmacao; ProcedenciaData = procedenciaData;
    }
    public void Corrigir(DadosMovimentacao dados)
    {
        Validar(dados);
        Aplicar(dados);
        ProcedenciaData = "pessoa";
    }

    private static readonly HashSet<string> Categorias = new(StringComparer.Ordinal)
    { "alimentacao", "moradia", "transporte", "saude", "lazer", "educacao", "compras", "servicos", "remuneracao", "outras", "nao_identificada" };

    private static void Validar(DadosMovimentacao dados)
    {
        ArgumentNullException.ThrowIfNull(dados);
        if (dados.Valor <= 0) throw new ArgumentOutOfRangeException(nameof(dados.Valor), "Valor deve ser positivo.");
        if (decimal.Round(dados.Valor, 2) != dados.Valor) throw new ArgumentException("Precisao monetaria invalida.", nameof(dados.Valor));
        if (dados.Moeda != "BRL") throw new ArgumentException("Moeda deve ser BRL.", nameof(dados.Moeda));
        if (dados.Tipo is not ("entrada" or "saida")) throw new ArgumentException("Tipo invalido.", nameof(dados.Tipo));
        if (!Categorias.Contains(dados.Categoria)) throw new ArgumentException("Categoria invalida.", nameof(dados.Categoria));
        if (dados.Fonte is not null && (dados.Fonte.Trim().Length is < 1 or > 200)) throw new ArgumentException("Fonte invalida.", nameof(dados.Fonte));
        if (dados.Descricao?.Length > 500) throw new ArgumentException("Descricao invalida.", nameof(dados.Descricao));
    }

    private void Aplicar(DadosMovimentacao dados)
    {
        Valor = dados.Valor; Moeda = dados.Moeda; Tipo = dados.Tipo; Data = dados.Data;
        Categoria = dados.Categoria; Fonte = dados.Fonte?.Trim(); Descricao = dados.Descricao;
    }
}
