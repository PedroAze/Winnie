namespace Finance.Mobile.Core.Presentation;

/// <summary>A code the API stores and returns, with the text the person sees on screen.</summary>
public sealed record LabeledOption(string Code, string Label);

/// <summary>
/// The API speaks in stable English codes ("health", "outflow"); the screen shows Portuguese.
/// The codes live only here, so a screen never sends a label in place of a code.
/// </summary>
public static class AssistantLabels
{
    public const string Uncategorized = "Sem categoria";

    /// <summary>Open Finance transaction categories, in the order they appear on screen.</summary>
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
        // Reasons and confirmation sources of captured notifications.
        ["unsupported_format"] = "Formato ainda não reconhecido; confira os dados.",
        ["possibly_related_update"] = "Pode ser atualização de uma notificação anterior.",
        ["review_window_expired"] = "Prazo de revisão expirado.",
        ["automatic"] = "automática",
        ["person"] = "você",
        ["notification"] = "da notificação",
        ["estimated_from_receipt"] = "estimada pelo recebimento",
        ["unknown"] = "desconhecido",
    };

    /// <summary>Label of any category; an unknown code is shown as it came.</summary>
    public static string Category(string? code)
        => string.IsNullOrWhiteSpace(code)
            ? Uncategorized
            : Label(OpenFinanceCategories, code) ?? Label(PersonalCategories, code) ?? code;

    public static string Review(string? code) => Label(Reviews, code) ?? code ?? "";

    /// <summary>Reason, confirmation, date source or unknown state.</summary>
    public static string Describe(string? code)
        => code is not null && Others.TryGetValue(code, out var label) ? label : code ?? "";

    /// <summary>Position of the code in the list, to preselect a field; 0 when it is not there.</summary>
    public static int IndexOf(IReadOnlyList<LabeledOption> options, string? code)
    {
        for (var i = 0; i < options.Count; i++)
            if (string.Equals(options[i].Code, code, StringComparison.Ordinal)) return i;
        return 0;
    }

    private static string? Label(IReadOnlyList<LabeledOption> options, string? code)
        => options.FirstOrDefault(x => string.Equals(x.Code, code, StringComparison.Ordinal))?.Label;
}
