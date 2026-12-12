using System.Globalization;
using System.Text.RegularExpressions;
using Finance.Api.Errors;

namespace Finance.Api.Serialization;

internal static class MoneyText
{
    public static void ValidateFormat(string text)
    {
        if (!Regex.IsMatch(text, @"\A-?[0-9]+(?:\.[0-9]+)?\z",
            RegexOptions.CultureInvariant | RegexOptions.NonBacktracking))
            throw LabProblems.InvalidInput("valor_invalido", "Informe o valor como texto decimal, com ponto e sem separador de milhar.");
    }

    public static decimal ParseExactly(string text)
    {
        // TryParse can round silently; comparing the text form prevents that.
        if (!decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var amount) ||
            Normalize(text) != Normalize(amount.ToString("0.############################", CultureInfo.InvariantCulture)))
            throw LabProblems.InvalidInput("valor_invalido", "O valor informado não pode ser representado exatamente.");

        return amount;
    }

    private static string Normalize(string text)
    {
        var negative = text.StartsWith('-');
        var parts = (negative ? text[1..] : text).Split('.');
        var whole = parts[0].TrimStart('0');
        if (whole.Length == 0)
            whole = "0";
        var fraction = parts.Length == 2 ? parts[1].TrimEnd('0') : "";
        var sign = negative && (whole != "0" || fraction.Length != 0) ? "-" : "";
        return sign + whole + (fraction.Length == 0 ? "" : "." + fraction);
    }
}
