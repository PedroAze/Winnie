using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Finance.Mobile.Core.Capture;

/// <summary>
/// Recognizes bank notifications that carry an access or verification code.
/// </summary>
/// <remarks>
/// Access codes are not financial records, and capturing one would send a secret to the API.
/// This is the only place that stops them, so a notification that matches is never stored.
/// </remarks>
public static partial class AccessCodeFilter
{
    // Kept without accents on purpose: the notification goes through Fold first, so the
    // comparison never depends on how this file or the bank encodes "ó" and "ç".
    private static readonly string[] Phrases = ["codigo de acesso", "codigo de verificacao"];

    public static bool IsAccessCode(string title, string text)
    {
        var folded = Fold(title + " " + text);
        return Phrases.Any(phrase => folded.Contains(phrase, StringComparison.Ordinal));
    }

    /// <summary>Lowercase, no accents, and any run of whitespace (including NBSP and line breaks) as one space.</summary>
    private static string Fold(string value)
    {
        var withoutAccents = new StringBuilder(value.Length);
        foreach (var character in value.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                withoutAccents.Append(character);
        return Whitespace().Replace(withoutAccents.ToString().ToLowerInvariant(), " ");
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
