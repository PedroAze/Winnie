using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Finance.Domain.Assistente;

/// <summary>
/// Reconhece pela descrição a aplicação e o resgate de investimentos da própria pessoa
/// (caixinha, RDB, CDB, poupança...). É dinheiro trocando de lugar, não gasto nem renda.
/// A lista foi medida nos dados reais (spec 019): só palavras inteiras, para "APLIC" não
/// pegar "APLICATIVO". Ficaram de fora "RENDIMENTO" (juros são renda de verdade) e
/// "INVESTIMENTO" (aparece em pagamentos a empresas, sem resgate correspondente).
/// </summary>
public static partial class MovimentacaoInvestimento
{
    private static readonly HashSet<string> Palavras =
    [
        "APLIC", "APLICACAO", "APLICACOES", "RESGATE", "RESGATES",
        "RDB", "CDB", "LCI", "LCA", "POUPANCA", "CAIXINHA", "CAIXINHAS", "COFRINHO", "COFRINHOS",
    ];

    public static bool Reconhece(string? descricao)
        => !string.IsNullOrWhiteSpace(descricao)
            && PalavraRegex().Matches(SemAcentos(descricao).ToUpperInvariant()).Any(x => Palavras.Contains(x.Value));

    private static string SemAcentos(string texto)
    {
        var decomposto = texto.Normalize(NormalizationForm.FormD);
        var resultado = new StringBuilder(decomposto.Length);
        foreach (var c in decomposto)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                resultado.Append(c);
        return resultado.ToString();
    }

    [GeneratedRegex(@"[\p{L}\p{N}]+")]
    private static partial Regex PalavraRegex();
}
