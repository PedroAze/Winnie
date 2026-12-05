using System.Globalization;
using System.Text;

namespace Finance.Api.Assistente;

/// <summary>
/// Lista fechada de categorias que a pessoa pode atribuir a uma movimentação,
/// e as normalizações usadas para comparar categorias e estabelecimentos.
/// </summary>
internal static class CategoriasPessoais
{
    private static readonly string[] Iniciais =
    [
        "Alimentação", "Moradia", "Transporte", "Saúde", "Educação", "Lazer",
        "Assinaturas", "Salário", "Transferência", "Investimentos", "Outros"
    ];

    /// <summary>
    /// Devolve a grafia oficial da categoria ("saude" → "Saúde") ou null se ela não existe.
    /// </summary>
    public static string? Canonica(string? categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria)) return null;
        var chave = ChaveDeComparacao(categoria);
        return Iniciais.FirstOrDefault(x => ChaveDeComparacao(x) == chave);
    }

    /// <summary>Minúsculas e sem acentos: "Saúde" e "saude" viram a mesma chave.</summary>
    public static string ChaveDeComparacao(string valor)
    {
        var semAcentos = new string(valor.Trim().Normalize(NormalizationForm.FormD)
            .Where(caractere => CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
            .ToArray());
        return semAcentos.ToLowerInvariant();
    }

    /// <summary>
    /// Só as letras da descrição, em maiúsculas. Assim "PADARIA X 123" e
    /// "Padaria X 456" caem na mesma regra de categoria aprendida.
    /// </summary>
    public static string ChaveEstabelecimento(string descricao)
        => new string(descricao.ToUpperInvariant().Where(char.IsLetter).ToArray());
}
