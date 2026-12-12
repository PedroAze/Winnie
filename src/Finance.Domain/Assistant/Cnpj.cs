namespace Finance.Domain.Assistant;

/// <summary>CNPJ, the Brazilian company registry number: 12 base digits followed by 2 check digits.</summary>
public static class Cnpj
{
    private static readonly int[] FirstCheckDigitWeights = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] SecondCheckDigitWeights = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    /// <summary>The 14 digits found in the text when they form a valid CNPJ; otherwise null.</summary>
    public static string? ExtractValid(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var digits = new string(text.Where(char.IsDigit).ToArray());
        if (digits.Length != 14 || AllDigitsEqual(digits)) return null;
        var checkDigitsMatch = CheckDigit(digits[..12], FirstCheckDigitWeights) == digits[12]
            && CheckDigit(digits[..13], SecondCheckDigitWeights) == digits[13];
        return checkDigitsMatch ? digits : null;
    }

    // "00000000000000" and similar pass the check digit math but are not real CNPJs.
    private static bool AllDigitsEqual(string digits) => digits.All(d => d == digits[0]);

    private static char CheckDigit(string digits, int[] weights)
    {
        var remainder = digits.Select((digit, i) => (digit - '0') * weights[i]).Sum() % 11;
        return (char)('0' + (remainder < 2 ? 0 : 11 - remainder));
    }
}
