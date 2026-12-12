using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Finance.Domain.Assistente;

/// <summary>
/// Recognizes, from a bank description, the person moving money into or out of their own
/// investments (savings box, RDB, CDB...). That is money changing places, not spending or income.
/// </summary>
/// <remarks>
/// The word list was measured on real data (spec 019). Only whole words count, so "APLIC" does
/// not match "APLICATIVO". "RENDIMENTO" is left out because interest is real income, and
/// "INVESTIMENTO" because it shows up in payments to companies with no matching redemption.
/// </remarks>
public static partial class InvestmentDescription
{
    private static readonly HashSet<string> InvestmentWords =
    [
        "APLIC", "APLICACAO", "APLICACOES", "RESGATE", "RESGATES",
        "RDB", "CDB", "LCI", "LCA", "POUPANCA", "CAIXINHA", "CAIXINHAS", "COFRINHO", "COFRINHOS",
    ];

    public static bool DescribesInvestmentMovement(string? description)
        => !string.IsNullOrWhiteSpace(description)
            && WordsOf(description).Any(InvestmentWords.Contains);

    private static IEnumerable<string> WordsOf(string description)
        => WordPattern()
            .Matches(WithoutAccents(description).ToUpperInvariant())
            .Select(match => match.Value);

    private static string WithoutAccents(string text)
    {
        var decomposed = text.Normalize(NormalizationForm.FormD);
        var result = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                result.Append(character);
        return result.ToString();
    }

    [GeneratedRegex(@"[\p{L}\p{N}]+")]
    private static partial Regex WordPattern();
}
