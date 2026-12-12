namespace Finance.Mobile.Core.Apresentacao;

/// <summary>Um código que a API grava e devolve, com o texto que a pessoa vê na tela.</summary>
public sealed record OpcaoRotulada(string Codigo, string Rotulo);

/// <summary>
/// A API fala em códigos estáveis em inglês ("health", "outflow"); a tela mostra português.
/// Os códigos ficam só aqui, para que uma tela nunca envie um rótulo no lugar do código.
/// </summary>
public static class RotulosAssistente
{
    public const string SemCategoria = "Sem categoria";

    /// <summary>Categorias das transações do Open Finance, na ordem em que aparecem na tela.</summary>
    public static IReadOnlyList<OpcaoRotulada> CategoriasOpenFinance { get; } =
    [
        new("food", "Alimentação"), new("housing", "Moradia"), new("transport", "Transporte"),
        new("health", "Saúde"), new("education", "Educação"), new("leisure", "Lazer"),
        new("subscriptions", "Assinaturas"), new("salary", "Salário"), new("transfer", "Transferência"),
        new("investments", "Investimentos"), new("other", "Outros"),
    ];

    /// <summary>Categorias das movimentações confirmadas a partir de notificações.</summary>
    public static IReadOnlyList<OpcaoRotulada> CategoriasPessoais { get; } =
    [
        new("unidentified", "Não identificada"), new("food", "Alimentação"), new("housing", "Moradia"),
        new("transport", "Transporte"), new("health", "Saúde"), new("leisure", "Lazer"),
        new("education", "Educação"), new("shopping", "Compras"), new("services", "Serviços"),
        new("income", "Remuneração"), new("other", "Outras"),
    ];

    public static IReadOnlyList<OpcaoRotulada> Revisoes { get; } =
    [
        new("pending", "Pendente"), new("confirmed", "Confirmada"), new("discarded", "Descartada"),
        new("needs_reconciliation", "Requer conciliação"),
    ];

    public static IReadOnlyList<OpcaoRotulada> Sentidos { get; } = [new("inflow", "Entrada"), new("outflow", "Saída")];

    private static readonly Dictionary<string, string> Diversos = new(StringComparer.Ordinal)
    {
        // Motivos e formas de confirmação das notificações capturadas.
        ["unsupported_format"] = "Formato ainda não reconhecido; confira os dados.",
        ["possibly_related_update"] = "Pode ser atualização de uma notificação anterior.",
        ["review_window_expired"] = "Prazo de revisão expirado.",
        ["automatic"] = "automática",
        ["person"] = "você",
        ["notification"] = "da notificação",
        ["estimated_from_receipt"] = "estimada pelo recebimento",
        ["unknown"] = "desconhecido",
    };

    /// <summary>Rótulo de qualquer categoria; um código desconhecido aparece como veio.</summary>
    public static string Categoria(string? codigo)
        => string.IsNullOrWhiteSpace(codigo)
            ? SemCategoria
            : Rotulo(CategoriasOpenFinance, codigo) ?? Rotulo(CategoriasPessoais, codigo) ?? codigo;

    public static string Revisao(string? codigo) => Rotulo(Revisoes, codigo) ?? codigo ?? "";

    /// <summary>Motivo, confirmação, procedência da data ou estado desconhecido.</summary>
    public static string Texto(string? codigo)
        => codigo is not null && Diversos.TryGetValue(codigo, out var rotulo) ? rotulo : codigo ?? "";

    /// <summary>Posição do código na lista, para pré-selecionar um campo; 0 quando não está nela.</summary>
    public static int Indice(IReadOnlyList<OpcaoRotulada> opcoes, string? codigo)
    {
        for (var i = 0; i < opcoes.Count; i++)
            if (string.Equals(opcoes[i].Codigo, codigo, StringComparison.Ordinal)) return i;
        return 0;
    }

    private static string? Rotulo(IReadOnlyList<OpcaoRotulada> opcoes, string? codigo)
        => opcoes.FirstOrDefault(x => string.Equals(x.Codigo, codigo, StringComparison.Ordinal))?.Rotulo;
}
