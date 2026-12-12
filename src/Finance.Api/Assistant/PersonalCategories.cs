using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Finance.Api.Assistant;

/// <summary>
/// The closed list of categories a person can give a transaction, and the normalizations
/// used to compare categories and merchants. The codes are stored and travel in the API;
/// the app shows them with Portuguese labels.
/// </summary>
internal static class PersonalCategories
{
    public const string Food = "food";
    public const string Housing = "housing";
    public const string Transport = "transport";
    public const string Health = "health";
    public const string Education = "education";
    public const string Leisure = "leisure";
    public const string Subscriptions = "subscriptions";
    public const string Salary = "salary";
    public const string Transfer = "transfer";
    public const string Investments = "investments";
    public const string Other = "other";

    private static readonly string[] All =
    [
        Food, Housing, Transport, Health, Education, Leisure,
        Subscriptions, Salary, Transfer, Investments, Other,
    ];

    private static readonly Regex Word = new(@"[\p{L}\p{N}]+", RegexOptions.Compiled);

    /// <summary>The stored code ("Health" → "health"), or null when the category does not exist.</summary>
    public static string? Canonical(string? category)
    {
        if (string.IsNullOrWhiteSpace(category)) return null;
        var key = ComparisonKey(category);
        return All.FirstOrDefault(x => ComparisonKey(x) == key);
    }

    /// <summary>Lowercase and without accents: "Saúde" and "saude" get the same key.</summary>
    public static string ComparisonKey(string text)
    {
        var withoutAccents = new string(text.Trim().Normalize(NormalizationForm.FormD)
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            .ToArray());
        return withoutAccents.ToLowerInvariant();
    }

    /// <summary>"99*POP 1234" → ["99", "pop", "1234"]: runs of letters or digits, lowercase, without accents.</summary>
    public static string[] Words(string text)
        => Word.Matches(ComparisonKey(text)).Select(m => m.Value).ToArray();

    /// <summary>
    /// Only the letters of the description, uppercase, so "PADARIA X 123" and
    /// "Padaria X 456" fall under the same learned category rule.
    /// </summary>
    public static string MerchantKey(string description)
        => new string(description.ToUpperInvariant().Where(char.IsLetter).ToArray());

    /// <summary>
    /// The key used to learn and apply category rules, or null when the description does not
    /// identify a merchant. A rule with such a key would merge different places: "99 1234"
    /// (almost no letters) or "MERCADO PAGO" (only the intermediary).
    /// </summary>
    public static string? RuleKey(string description)
    {
        var key = MerchantKey(description);
        return key.Length < 3 || PaymentIntermediaries.HidesTheSeller(description) ? null : key;
    }
}
