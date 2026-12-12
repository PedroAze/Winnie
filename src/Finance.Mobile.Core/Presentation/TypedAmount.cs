using System.Globalization;
using System.Text.RegularExpressions;

namespace Finance.Mobile.Core.Presentation;

public static class TypedAmount
{
    public static bool TryParse(string? text, out string amount)
    {
        amount = "";
        var input = text?.Trim().Replace(',', '.');
        if (input is null || !Regex.IsMatch(input, @"\A[0-9]+(?:\.[0-9]{1,2})?\z")) return false;
        var parts = input.Split('.');
        var whole = parts[0].TrimStart('0');
        if (whole.Length == 0) whole = "0";
        var normalized = whole + "." + (parts.Length == 1 ? "00" : parts[1].PadRight(2, '0'));
        if (!decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number)
            || number <= 0) return false;
        // TryParse pode arredondar valores grandes. Comparar o texto canônico protege os centavos.
        if (number.ToString("F2", CultureInfo.InvariantCulture) != normalized) return false;
        amount = normalized;
        return true;
    }
}
