namespace Finance.Mobile.Core.Presentation;

/// <summary>Um código que a API grava e devolve, com o texto que a pessoa vê na tela.</summary>
public sealed record LabeledOption(string Code, string Label);

/// <summary>
/// A API fala em códigos estáveis em inglês ("health", "outflow"); a tela mostra português.
/// Os códigos ficam só aqui, para que uma tela nunca envie um rótulo no lugar do código.
/// </summary>
public static class AssistantLabels
{
    public const string Uncategorized = "Sem categoria";

    /// <summary>Categorias das transações do Open Finance, na ordem em que aparecem na tela.</summary>
    public static IReadOnlyList<LabeledOption> OpenFinanceCategories { get; } =
    [
        new("food", "Alimentação"), new("housing", "Moradia"), new("transport", "Transporte"),
        new("health", "Saúde"), new("education", "Educação"), new("leisure", "Lazer"),
        new("subscriptions", "Assinaturas"), new("salary", "Salário"), new("transfer", "Transferência"),
        new("investments", "Investimentos"), new("other", "Outros"),
    ];

    /// <summary>Categorias das movimentações confirmadas a partir de notificações.</summary>
    public static IReadOnlyList<LabeledOption> PersonalCategories { get; } =
    [
        new("unidentified", "Não identificada"), new("food", "Alimentação"), new("housing", "Moradia"),
        new("transport", "Transporte"), new("health", "Saúde"), new("leisure", "Lazer"),
        new("education", "Educação"), new("shopping", "Compras"), new("services", "Serviços"),
        new("income", "Remuneração"), new("other", "Outras"),
    ];

    public static IReadOnlyList<LabeledOption> Reviews { get; } =
    [
        new("pending", "Pendente"), new("confirmed", "Confirmada"), new("discarded", "Descartada"),
        new("needs_reconciliation", "Requer conciliação"),
    ];

    public static IReadOnlyList<LabeledOption> Directions { get; } = [new("inflow", "Entrada"), new("outflow", "Saída")];

    private static readonly Dictionary<string, string> Others = new(StringComparer.Ordinal)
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
    public static string Category(string? code)
        => string.IsNullOrWhiteSpace(code)
            ? Uncategorized
            : Label(OpenFinanceCategories, code) ?? Label(PersonalCategories, code) ?? code;

    public static string Review(string? code) => Label(Reviews, code) ?? code ?? "";

    /// <summary>Motivo, confirmação, procedência da data ou estado desconhecido.</summary>
    public static string Describe(string? code)
        => code is not null && Others.TryGetValue(code, out var label) ? label : code ?? "";

    /// <summary>Posição do código na lista, para pré-selecionar um campo; 0 quando não está nela.</summary>
    public static int IndexOf(IReadOnlyList<LabeledOption> options, string? code)
    {
        for (var i = 0; i < options.Count; i++)
            if (string.Equals(options[i].Code, code, StringComparison.Ordinal)) return i;
        return 0;
    }

    private static string? Label(IReadOnlyList<LabeledOption> options, string? code)
        => options.FirstOrDefault(x => string.Equals(x.Code, code, StringComparison.Ordinal))?.Label;
}
