using System.Globalization;
using System.Text.RegularExpressions;
using Finance.Api.Errors;

namespace Finance.Api.Serialization;

internal static class ValorMonetarioTexto
{
    public static void ValidarFormato(string texto)
    {
        if (!Regex.IsMatch(texto, @"\A-?[0-9]+(?:\.[0-9]+)?\z",
            RegexOptions.CultureInvariant | RegexOptions.NonBacktracking))
            throw ProblemasHttp.Entrada("valor_invalido", "Informe o valor como texto decimal, com ponto e sem separador de milhar.");
    }

    public static decimal ConverterExatamente(string texto)
    {
        // TryParse pode arredondar silenciosamente; comparar o valor textual impede isso.
        if (!decimal.TryParse(texto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var valor) ||
            Normalizar(texto) != Normalizar(valor.ToString("0.############################", CultureInfo.InvariantCulture)))
            throw ProblemasHttp.Entrada("valor_invalido", "O valor informado não pode ser representado exatamente.");

        return valor;
    }

    private static string Normalizar(string texto)
    {
        var negativo = texto.StartsWith('-');
        var partes = (negativo ? texto[1..] : texto).Split('.');
        var inteiro = partes[0].TrimStart('0');
        if (inteiro.Length == 0)
            inteiro = "0";
        var fracao = partes.Length == 2 ? partes[1].TrimEnd('0') : "";
        var sinal = negativo && (inteiro != "0" || fracao.Length != 0) ? "-" : "";
        return sinal + inteiro + (fracao.Length == 0 ? "" : "." + fracao);
    }
}
