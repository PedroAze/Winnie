using System.Globalization;
using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>Money in and out of one month, in one currency.</summary>
public sealed record MonthlyFlow(string Month, decimal Inflows, decimal Outflows, string Currency)
{
    public decimal Net => Inflows - Outflows;

    /// <summary>Short month name in Portuguese ("jul."), from the API's "yyyy-MM".</summary>
    public string MonthLabel =>
        DateTime.TryParseExact(Month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date.ToString("MMM", CultureInfo.GetCultureInfo("pt-BR"))
            : Month;
}

/// <summary>An account or card that can be picked as the source of the monthly flow.</summary>
public sealed record FlowSource(Guid Id, string Institution, string Name, string Type)
{
    public bool IsBankAccount => string.Equals(Type, "BANK", StringComparison.OrdinalIgnoreCase);
    public bool IsCard => string.Equals(Type, "CREDIT", StringComparison.OrdinalIgnoreCase);
    public string DisplayName => $"{Institution} · {Name}";
}

/// <summary>
/// Which data the monthly flow shows: all bank accounts, all cards, or one source.
/// </summary>
/// <remarks>
/// Bank accounts and cards are never mixed: a card purchase is not money that left the account yet.
/// </remarks>
public sealed record FlowSelection(bool Cards, Guid? SourceId)
{
    public static FlowSelection AllBankAccounts { get; } = new(false, null);
    public static FlowSelection AllCards { get; } = new(true, null);

    public static FlowSelection For(FlowSource source) => new(source.IsCard, source.Id);

    /// <summary>Value of the API's "source" query parameter.</summary>
    public string ApiSource => Cards ? "cards" : "accounts";
}

/// <summary>One line of the "change the chart source" picker.</summary>
public sealed record FlowOption(string Label, FlowSelection Selection);

/// <summary>Loads the monthly flow and writes the texts that depend on the chosen source.</summary>
public sealed class MonthlyFlowService(AssistantClient api)
{
    /// <summary>
    /// The flow for the selection. A failure gives an empty list: the chart is secondary, and the
    /// rest of the dashboard should still show.
    /// </summary>
    public async Task<IReadOnlyList<MonthlyFlow>> LoadAsync(FlowSelection selection)
    {
        try
        {
            var route = "open-finance/history/monthly-summary?source=" + selection.ApiSource;
            if (selection.SourceId.HasValue)
                route += "&accountId=" + selection.SourceId.Value;
            var data = (await api.Send(HttpMethod.Get, route)).Data;
            var currency = data.GetProperty("currency").GetString() ?? "BRL";
            return data.GetProperty("summary").EnumerateArray().Select(item => new MonthlyFlow(
                item.GetProperty("month").GetString() ?? "",
                item.GetProperty("inflows").GetDecimal(),
                item.GetProperty("outflows").GetDecimal(),
                currency)).ToArray();
        }
        catch (Exception exception) when (exception is ApiFailure or HttpRequestException or TaskCanceledException)
        {
            return [];
        }
    }

    /// <summary>The selection, or all bank accounts when its source no longer exists (even a card).</summary>
    public static FlowSelection KeepIfAvailable(FlowSelection selection, IReadOnlyList<FlowSource> sources) =>
        selection.SourceId.HasValue && sources.All(x => x.Id != selection.SourceId)
            ? FlowSelection.AllBankAccounts
            : selection;

    public static bool IsCardSummary(FlowSelection selection, IReadOnlyList<FlowSource> sources) =>
        Find(selection, sources)?.IsCard ?? (!selection.SourceId.HasValue && selection.Cards);

    public static string Describe(FlowSelection selection, IReadOnlyList<FlowSource> sources, int months)
    {
        if (months == 0) return "Ainda não há movimentações importadas para o gráfico.";
        var source = Find(selection, sources);
        if (source is not null) return $"Fonte: {source.DisplayName}. Transferências internas não entram no total.";
        return IsCardSummary(selection, sources)
            ? "Gastos no cartão. Compras e cobranças ficam separadas do fluxo da conta."
            : "Fluxo de caixa das contas bancárias. Cartões de crédito não entram aqui.";
    }

    public static string InflowLabel(bool cardSummary) => cardSummary ? "Créditos e estornos" : "Entradas";

    public static string OutflowLabel(bool cardSummary) => cardSummary ? "Compras e cobranças" : "Saídas";

    /// <summary>Picker lines: the two totals first, then bank accounts, then cards, by name.</summary>
    public static IReadOnlyList<FlowOption> Options(IReadOnlyList<FlowSource> sources) =>
    [
        new("Fluxo de caixa (todas as contas bancárias)", FlowSelection.AllBankAccounts),
        new("Gastos no cartão (todos os cartões)", FlowSelection.AllCards),
        .. sources
            .OrderByDescending(x => x.IsBankAccount)
            .ThenBy(x => x.DisplayName)
            .Select(x => new FlowOption(x.DisplayName, FlowSelection.For(x)))
    ];

    private static FlowSource? Find(FlowSelection selection, IReadOnlyList<FlowSource> sources) =>
        selection.SourceId.HasValue ? sources.FirstOrDefault(x => x.Id == selection.SourceId) : null;
}
