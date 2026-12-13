using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>A category the person chose for a merchant, applied to its new transactions.</summary>
public sealed record CategoryRule(string Id, string Merchant, string Category)
{
    public string Description => $"{Merchant} → {AssistantLabels.Category(Category)}";
}

/// <summary>Lists, removes and reapplies the person's merchant category rules.</summary>
/// <remarks>Failures are thrown: the screen says what could not be done.</remarks>
public sealed class CategoryRulesService(AssistantClient api)
{
    public const string NoRules = "Nenhuma regra ainda. Ao escolher a categoria de uma movimentação, o assistente cria uma regra para o estabelecimento.";
    public const string Removed = "Regra removida. Novas movimentações desse estabelecimento não serão mais classificadas por ela.";

    /// <summary>The rules ordered by merchant, as the API sends them.</summary>
    public async Task<IReadOnlyList<CategoryRule>> LoadAsync()
    {
        var data = (await api.Send(HttpMethod.Get, "open-finance/history/category-rules")).Data;
        return data.GetProperty("rules").EnumerateArray().Select(rule => new CategoryRule(
            rule.GetProperty("id").GetString()!,
            rule.GetProperty("merchant").GetString() ?? "",
            rule.GetProperty("category").GetString() ?? "")).ToArray();
    }

    public Task RemoveAsync(string ruleId) =>
        api.Send(HttpMethod.Delete, $"open-finance/history/category-rules/{ruleId}");

    /// <summary>Applies the rules to older uncategorized transactions; returns the message for the person.</summary>
    public async Task<string> ReapplyAsync()
    {
        var data = (await api.Send(HttpMethod.Post, "open-finance/history/category-rules/reapply")).Data;
        return $"{data.GetProperty("applied").GetInt32()} categoria(s) aplicada(s).";
    }
}
