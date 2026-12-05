using System.Globalization;
using System.Text;

namespace Finance.Api.Assistente;

/// <summary>
/// Sugestoes locais, explicaveis e conservadoras. Elas nao alteram uma
/// classificacao que a pessoa ja tenha escolhido no aplicativo.
/// </summary>
internal static class ClassificadorCategorias
{
    public static string? Sugerir(string descricao, decimal valor, string? tipo)
    {
        if (string.Equals(tipo, "TRANSFER", StringComparison.OrdinalIgnoreCase))
            return "Transferência";

        var texto = Normalizar(descricao);
        if (Corresponde(texto, "ifood", "uber eats", "rappi", "mercado", "supermerc", "restaurante", "lanch", "padaria", "acougue"))
            return "Alimentação";
        if (Corresponde(texto, "uber", "99", "metro", "metrô", "onibus", "ônibus", "posto", "combust", "shell", "ipiranga"))
            return "Transporte";
        if (Corresponde(texto, "netflix", "spotify", "youtube", "prime video", "disney", "hbo", "steam", "playstation"))
            return "Assinaturas";
        if (Corresponde(texto, "aluguel", "condominio", "condomínio", "energia", "enel", "cemig", "sabesp", "copasa", "internet", "vivo", "claro", "tim"))
            return "Moradia";
        if (Corresponde(texto, "farmacia", "farmácia", "drogaria", "hospital", "clinica", "clínica", "consulta", "odonto"))
            return "Saúde";
        if (Corresponde(texto, "escola", "faculdade", "curso", "udemy", "alura", "livraria"))
            return "Educação";
        if (Corresponde(texto, "cinema", "teatro", "show", "bar ", "viagem", "hotel", "airbnb"))
            return "Lazer";
        if (valor > 0m && Corresponde(texto, "salario", "salário", "pagamento", "provento"))
            return "Salário";
        if (Corresponde(texto, "invest", "tesouro", "cdb", "renda fixa", "corretora"))
            return "Investimentos";

        return null;
    }

    private static bool Corresponde(string texto, params string[] termos)
        => termos.Any(termo => texto.Contains(Normalizar(termo), StringComparison.Ordinal));

    private static string Normalizar(string valor)
        => new string(valor.Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .ToArray()).ToLowerInvariant();
}
