using Finance.Api.Errors;
using Finance.Infrastructure.Contracts;
namespace Finance.Api.Serialization;
internal static class StatementQueryReader
{
    public static StatementContinuation? Read(IQueryCollection query)
    {
        if (query.Count == 0) return null;
        if (query.Count != 2 || query.Keys.Any(k => k is not ("posicao" or "antes")) ||
            !query.TryGetValue("posicao", out var p) || p.Count != 1 ||
            !query.TryGetValue("antes", out var a) || a.Count != 1 ||
            !Guid.TryParseExact(p[0], "D", out var position) || position == Guid.Empty ||
            !Guid.TryParseExact(a[0], "D", out var before) || before == Guid.Empty)
            throw LabProblems.InvalidInput("parametro_extrato_invalido", "Informe posicao e antes válidos, juntos e sem parâmetros adicionais.");
        return new(position, before);
    }
}
