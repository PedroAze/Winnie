using System.Globalization;
using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>Bank account spending and card spending are analysed apart, never added together.</summary>
public enum SpendingSource { Accounts, Cards }

/// <summary>An account or card that can narrow the analysis.</summary>
public sealed record AnalysisAccount(string Id, string Name, string Type)
{
    public bool BelongsTo(SpendingSource source) => string.Equals(
        Type, source == SpendingSource.Cards ? "CREDIT" : "BANK", StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// What the analysis covers. No dates means the API default (described as "últimos 30 dias",
/// as the old screen did).
/// </summary>
public sealed record CategoryAnalysisFilter(
    SpendingSource Source = SpendingSource.Accounts,
    DateOnly? StartDate = null,
    DateOnly? EndDate = null,
    string? AccountId = null)
{
    public const string InvalidPeriod = "A data inicial deve ser anterior ou igual à data final.";

    public static CategoryAnalysisFilter Last30Days(SpendingSource source, DateOnly today) =>
        new(source, today.AddDays(-29), today);

    public static CategoryAnalysisFilter ThisMonth(SpendingSource source, DateOnly today) =>
        new(source, new DateOnly(today.Year, today.Month, 1), today);

    public bool HasValidPeriod => !(StartDate.HasValue && EndDate.HasValue && StartDate > EndDate);

    public string PeriodText => StartDate.HasValue || EndDate.HasValue
        ? $"{Date(StartDate) ?? "início"} a {Date(EndDate) ?? "hoje"}"
        : "últimos 30 dias";

    public string Route
    {
        get
        {
            var query = new List<string> { "source=" + (Source == SpendingSource.Cards ? "cards" : "accounts") };
            if (StartDate.HasValue) query.Add("startDate=" + StartDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (EndDate.HasValue) query.Add("endDate=" + EndDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (!string.IsNullOrWhiteSpace(AccountId)) query.Add("accountId=" + Uri.EscapeDataString(AccountId));
            return "open-finance/history/category-summary?" + string.Join("&", query);
        }
    }

    private static string? Date(DateOnly? date) => date?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}

/// <summary>Spending of one category in the period.</summary>
public sealed record CategorySpending(string Label, decimal Amount, decimal Percentage, string Currency)
{
    public string PercentageText => Percentage.ToString("N2", CultureInfo.GetCultureInfo("pt-BR")) + "%";
}

public sealed class CategoryAnalysisService(AssistantClient api)
{
    public const string NoSpending = "Nenhuma despesa encontrada neste recorte.";

    /// <summary>Accounts and cards with transactions, to narrow the analysis.</summary>
    public async Task<IReadOnlyList<AnalysisAccount>> LoadAccountsAsync()
    {
        var data = (await api.Send(HttpMethod.Get, "open-finance/history/filter-options")).Data;
        return data.GetProperty("accounts").EnumerateArray().Select(item => new AnalysisAccount(
            item.GetProperty("id").GetString()!,
            item.GetProperty("name").GetString() ?? "Conta",
            item.GetProperty("type").GetString() ?? "BANK")).ToArray();
    }

    /// <summary>Spending by category, largest first as the API orders it.</summary>
    /// <exception cref="ArgumentException">The start date is after the end date.</exception>
    public async Task<IReadOnlyList<CategorySpending>> LoadAsync(CategoryAnalysisFilter filter)
    {
        if (!filter.HasValidPeriod) throw new ArgumentException(CategoryAnalysisFilter.InvalidPeriod, nameof(filter));
        var data = (await api.Send(HttpMethod.Get, filter.Route)).Data;
        var currency = data.GetProperty("currency").GetString() ?? "BRL";
        return data.GetProperty("categories").EnumerateArray().Select(item => new CategorySpending(
            AssistantLabels.Category(item.GetProperty("category").GetString()),
            item.GetProperty("amount").GetDecimal(),
            item.GetProperty("percentage").GetDecimal(),
            currency)).ToArray();
    }

    public static string Heading(SpendingSource source) => source == SpendingSource.Cards
        ? "Gastos dos cartões no período selecionado."
        : "Despesas das contas no período selecionado.";

    public static string AccountLabel(SpendingSource source) => source == SpendingSource.Cards ? "Cartão" : "Conta";
}
