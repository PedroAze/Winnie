using Finance.Api.Errors;
using Finance.Infrastructure.Contracts;
namespace Finance.Api.Serialization;
internal static class LeitorExtrato
{
    public static ContinuacaoExtrato? Ler(IQueryCollection query)
    {
        if (query.Count == 0) return null;
        if (query.Count != 2 || query.Keys.Any(k => k is not ("posicao" or "antes")) ||
            !query.TryGetValue("posicao", out var p) || p.Count != 1 ||
            !query.TryGetValue("antes", out var a) || a.Count != 1 ||
            !Guid.TryParseExact(p[0], "D", out var posicao) || posicao == Guid.Empty ||
            !Guid.TryParseExact(a[0], "D", out var antes) || antes == Guid.Empty)
            throw ProblemasHttp.Entrada("parametro_extrato_invalido", "Informe posicao e antes válidos, juntos e sem parâmetros adicionais.");
        return new(posicao, antes);
    }
}
