using System.Globalization;
using System.Text.RegularExpressions;

namespace Finance.Mobile.Core.Apresentacao;

public static class ValorDigitado
{
    public static bool TentarConverter(string? texto, out string valor)
    {
        valor = "";
        var entrada = texto?.Trim().Replace(',', '.');
        if (entrada is null || !Regex.IsMatch(entrada, @"\A[0-9]+(?:\.[0-9]{1,2})?\z")) return false;
        var partes = entrada.Split('.');
        var inteiro = partes[0].TrimStart('0');
        if (inteiro.Length == 0) inteiro = "0";
        var normalizado = inteiro + "." + (partes.Length == 1 ? "00" : partes[1].PadRight(2, '0'));
        if (!decimal.TryParse(normalizado, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var numero)
            || numero <= 0) return false;
        // TryParse pode arredondar valores grandes. Comparar o texto canônico protege os centavos.
        if (numero.ToString("F2", CultureInfo.InvariantCulture) != normalizado) return false;
        valor = normalizado;
        return true;
    }
}
