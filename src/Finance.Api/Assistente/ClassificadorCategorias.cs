using System.Text.RegularExpressions;

namespace Finance.Api.Assistente;

/// <summary>
/// Sugestões locais, explicáveis e conservadoras. Elas não alteram uma
/// classificação que a pessoa já tenha escolhido no aplicativo.
/// </summary>
/// <remarks>
/// Os termos são comparados por <b>palavra inteira</b>, depois de tirar acentos e
/// maiúsculas: "tim" casa com "TIM S/A", mas não com "estimativa". Um "*" no fim
/// marca um radical: "supermerc*" casa com "supermercado". Termos com mais de uma
/// palavra ("uber eats") exigem as palavras em sequência. A ordem das regras importa:
/// a primeira que casar vence, por isso Alimentação ("uber eats") vem antes de
/// Transporte ("uber").
/// </remarks>
internal static class ClassificadorCategorias
{
    private sealed record Regra(string Categoria, string[] Termos, bool SomenteEntradas = false);

    private static readonly Regra[] Regras =
    [
        new("Alimentação", ["ifood", "uber eats", "rappi", "mercado", "supermerc*", "restaurante*", "lanch*", "padaria", "acougue"]),
        new("Transporte", ["uber", "99", "metro", "onibus", "posto", "combust*", "shell", "ipiranga"]),
        new("Assinaturas", ["netflix", "spotify", "youtube", "prime video", "disney*", "hbo", "steam", "playstation"]),
        new("Moradia", ["aluguel", "condominio", "energia", "enel", "cemig", "sabesp", "copasa", "internet", "vivo", "claro", "tim"]),
        new("Saúde", ["farmacia*", "drogaria*", "hospital", "clinica*", "consulta", "odonto*"]),
        new("Educação", ["escola", "faculdade", "curso*", "udemy", "alura", "livraria"]),
        new("Lazer", ["cinema", "teatro", "show", "bar", "viagem", "hotel", "airbnb"]),
        new("Salário", ["salario", "pagamento", "provento*"], SomenteEntradas: true),
        new("Investimentos", ["invest*", "tesouro", "cdb", "renda fixa", "corretora"]),
    ];

    public static string? Sugerir(string descricao, decimal valor, string? tipo)
    {
        if (string.Equals(tipo, "TRANSFER", StringComparison.OrdinalIgnoreCase))
            return "Transferência";

        var palavras = Palavras(descricao);
        return Regras
            .Where(regra => !regra.SomenteEntradas || valor > 0m)
            .FirstOrDefault(regra => regra.Termos.Any(termo => ContemTermo(palavras, termo)))
            ?.Categoria;
    }

    private static readonly Regex Palavra = new(@"[\p{L}\p{N}]+", RegexOptions.Compiled);

    /// <summary>"99*POP 1234" → ["99", "pop", "1234"]: sequências de letras ou dígitos, sem acento e minúsculas.</summary>
    private static string[] Palavras(string texto)
        => Palavra.Matches(CategoriasPessoais.ChaveDeComparacao(texto)).Select(m => m.Value).ToArray();

    /// <summary>Verifica se as palavras do termo aparecem em sequência na descrição.</summary>
    private static bool ContemTermo(string[] palavras, string termo)
    {
        var partes = termo.Split(' ');
        for (var inicio = 0; inicio + partes.Length <= palavras.Length; inicio++)
        {
            var casouTodas = true;
            for (var i = 0; i < partes.Length && casouTodas; i++)
                casouTodas = CasaPalavra(palavras[inicio + i], partes[i]);
            if (casouTodas) return true;
        }
        return false;
    }

    private static bool CasaPalavra(string palavra, string parte)
        => parte.EndsWith('*')
            ? palavra.StartsWith(parte[..^1], StringComparison.Ordinal)
            : palavra == parte;
}
