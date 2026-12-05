namespace Finance.Domain.Assistente;

public static class Cnpj
{
    public static string? ExtrairValido(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return null;
        var digitos = new string(texto.Where(char.IsDigit).ToArray());
        if (digitos.Length != 14 || new string(digitos[0], 14) == digitos) return null;
        return Digito(digitos[..12], new[] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 }) == digitos[12]
            && Digito(digitos[..13], new[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 }) == digitos[13] ? digitos : null;
    }

    private static char Digito(string baseCnpj, int[] pesos)
    {
        var soma = baseCnpj.Select((c, i) => (c - '0') * pesos[i]).Sum();
        var resto = soma % 11;
        return (char)('0' + (resto < 2 ? 0 : 11 - resto));
    }
}
