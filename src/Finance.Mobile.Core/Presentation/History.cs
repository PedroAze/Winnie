using System.Globalization;
using System.Text.Json;
using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>An institution or account offered as a history filter.</summary>
public sealed record NamedOption(string Id, string Name);

/// <summary>Only what already has transactions, so a filter never leads to an empty list.</summary>
public sealed record HistoryFilterOptions(
    IReadOnlyList<NamedOption> Institutions,
    IReadOnlyList<NamedOption> Accounts,
    IReadOnlyList<string> Categories);

public enum HistoryDirection { All, Inflows, Outflows }

/// <summary>
/// The history search. Empty values are left out of the query, so the API applies its defaults
/// (the last 30 days, every account).
/// </summary>
public sealed record HistoryFilter(
    string? Search = null,
    DateOnly? StartDate = null,
    DateOnly? EndDate = null,
    string? InstitutionId = null,
    string? AccountId = null,
    HistoryDirection Direction = HistoryDirection.All,
    string? Review = null,
    string? Category = null,
    int Page = 1)
{
    public static HistoryFilter None { get; } = new();

    public string Route
    {
        get
        {
            var query = new List<string> { $"page={Page}" };
            Add("search", Search);
            Add("startDate", StartDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            Add("endDate", EndDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            Add("institutionId", InstitutionId);
            Add("accountId", AccountId);
            Add("direction", Direction switch
            {
                HistoryDirection.Inflows => "inflow",
                HistoryDirection.Outflows => "outflow",
                _ => null,
            });
            Add("review", Review);
            Add("category", Category);
            return "open-finance/history/transactions?" + string.Join("&", query);

            void Add(string name, string? value)
            {
                if (!string.IsNullOrWhiteSpace(value)) query.Add(name + "=" + Uri.EscapeDataString(value.Trim()));
            }
        }
    }
}

/// <summary>One imported transaction, as the history lists it.</summary>
/// <param name="SignedAmount">From the person's point of view: a card purchase is negative.</param>
/// <param name="InternalMovementType">"investment", "between_accounts" or null.</param>
public sealed record HistoryItem(
    string Id,
    DateTimeOffset Date,
    string? Description,
    string? PersonalDescription,
    decimal SignedAmount,
    string Currency,
    string Account,
    string Institution,
    string? Category,
    string? Review,
    bool NeedsReconciliation,
    string? InternalMovementType)
{
    public const string Investment = "investment";
    public const string BetweenAccounts = "between_accounts";

    /// <summary>The person's own description wins over the bank's.</summary>
    public string Title => PersonalDescription ?? Description ?? "Sem descrição";

    /// <summary>The detail shows what the bank sent, so the person sees the original.</summary>
    public string OriginalDescription => Description ?? Title;

    public string? InternalMark => InternalMovementType switch
    {
        Investment => "↔ Investimento (fora dos totais)",
        BetweenAccounts => "↔ Entre suas contas (fora dos totais)",
        _ => null,
    };
}

public sealed record HistoryPage(
    int Total,
    int Page,
    string StartDate,
    string EndDate,
    bool HasPreviousPage,
    bool HasNextPage,
    IReadOnlyList<HistoryItem> Items)
{
    public string Summary => $"{Total} resultado(s) · página {Page}\nPeríodo: {StartDate} a {EndDate}";
}

/// <summary>Reads the imported history and runs the history's bulk actions.</summary>
/// <remarks>Failures are thrown: each screen says in its own words what could not be done.</remarks>
public sealed class HistoryService(AssistantClient api)
{
    public const string OptionsOffline = "Não foi possível carregar o histórico agora.";
    public const string PageOffline = "Não foi possível consultar o histórico agora.";
    public const string SuggestOffline = "Não foi possível sugerir categorias agora.";
    public const string EnrichOffline = "Não foi possível identificar estabelecimentos agora.";
    public const string EmptyPage = "Nenhuma movimentação neste recorte. Ajuste ou limpe os filtros.";
    public const string NoCategories = "Você ainda não possui movimentações classificadas.";

    public async Task<HistoryFilterOptions> LoadOptionsAsync()
    {
        var data = (await api.Send(HttpMethod.Get, "open-finance/history/filter-options")).Data;
        return new HistoryFilterOptions(
            Named(data.GetProperty("institutions"), "Instituição"),
            Named(data.GetProperty("accounts"), "Conta"),
            data.GetProperty("categories").EnumerateArray().Select(x => x.GetString()!).ToArray());
    }

    public async Task<HistoryPage> LoadPageAsync(HistoryFilter filter)
    {
        var data = (await api.Send(HttpMethod.Get, filter.Route)).Data;
        var applied = data.GetProperty("appliedFilters");
        return new HistoryPage(
            data.GetProperty("total").GetInt32(),
            data.GetProperty("page").GetInt32(),
            applied.GetProperty("startDate").GetString() ?? "",
            applied.GetProperty("endDate").GetString() ?? "",
            data.GetProperty("hasPreviousPage").GetBoolean(),
            data.GetProperty("hasNextPage").GetBoolean(),
            data.GetProperty("transactions").EnumerateArray().Select(Item).ToArray());
    }

    /// <summary>Classifies uncategorized transactions; returns the message for the person.</summary>
    public async Task<string> SuggestCategoriesAsync()
    {
        var data = (await api.Send(HttpMethod.Post, "open-finance/history/categories/suggest")).Data;
        return $"{data.GetProperty("classified").GetInt32()} sugestão(ões) criada(s). Você pode revisar cada uma no detalhe.";
    }

    /// <summary>Looks up businesses by CNPJ in the descriptions; returns the message for the person.</summary>
    public async Task<string> EnrichMerchantsAsync()
    {
        var data = (await api.Send(HttpMethod.Post, "open-finance/history/merchants/enrich")).Data;
        return $"{data.GetProperty("enriched").GetInt32()} estabelecimento(s) identificado(s) em {data.GetProperty("analyzed").GetInt32()} descrição(ões).";
    }

    private static NamedOption[] Named(JsonElement items, string fallback) =>
        items.EnumerateArray()
            .Select(x => new NamedOption(x.GetProperty("id").GetString()!, x.GetProperty("name").GetString() ?? fallback))
            .ToArray();

    private static HistoryItem Item(JsonElement t) => new(
        t.GetProperty("id").GetString()!,
        t.GetProperty("date").GetDateTimeOffset(),
        t.GetProperty("description").GetString(),
        t.GetProperty("personalDescription").GetString(),
        t.GetProperty("signedAmount").GetDecimal(),
        t.GetProperty("currency").GetString() ?? "BRL",
        t.GetProperty("account").GetProperty("name").GetString() ?? "Conta",
        t.GetProperty("institution").GetProperty("name").GetString() ?? "Instituição",
        t.GetProperty("category").GetString(),
        t.GetProperty("review").GetString(),
        t.GetProperty("needsReconciliation").GetBoolean(),
        t.GetProperty("internalMovementType").GetString());
}

/// <summary>What the person decides about one transaction. The imported data is never changed.</summary>
public sealed record TransactionReview(string Review, string? Category, string? PersonalDescription, bool NeedsReconciliation);

public sealed class TransactionReviewService(AssistantClient api)
{
    public const string Saved = "Revisão salva. Os dados importados foram preservados.";
    public const string BackInTotals = "Pronto: a movimentação voltou aos totais.";

    /// <summary>Saves the review; a blank personal description is saved as none.</summary>
    public async Task<string> SaveAsync(string transactionId, TransactionReview review)
    {
        var description = string.IsNullOrWhiteSpace(review.PersonalDescription) ? null : review.PersonalDescription.Trim();
        await api.Send(HttpMethod.Patch, $"open-finance/transactions/{transactionId}/review", new
        {
            review = review.Review,
            category = review.Category,
            personalDescription = description,
            needsReconciliation = review.NeedsReconciliation,
        });
        return Saved;
    }

    /// <summary>
    /// Undoes for good: the pair (both ends) or the investment goes back into the totals and is not
    /// matched again.
    /// </summary>
    public async Task<string> UndoInternalMovementAsync(string transactionId)
    {
        await api.Send(HttpMethod.Delete, $"open-finance/transactions/{transactionId}/internal-movement");
        return BackInTotals;
    }

    /// <summary>Why an internal movement is out of the totals, and the button that undoes it.</summary>
    public static (string Explanation, string UndoLabel)? InternalMovement(string? type) => type switch
    {
        HistoryItem.BetweenAccounts => (
            "↔ Movimentação entre suas contas (transferência ou pagamento de fatura). Ela não entra nos totais para não contar o mesmo dinheiro duas vezes.",
            "Não é entre minhas contas"),
        HistoryItem.Investment => (
            "↔ Aplicação ou resgate de investimento. É o seu dinheiro trocando de lugar, então não entra nos totais como gasto nem como renda.",
            "Não é investimento"),
        _ => null,
    };
}
