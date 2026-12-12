using System.Globalization;
using Finance.Api.Errors;
using Finance.Infrastructure.Contracts;

namespace Finance.Api.Serialization;

internal static class AccountListQueryReader
{
    public static AccountQuery Read(IQueryCollection query)
    {
        foreach (var item in query)
            if (item.Key is not ("busca" or "pagina" or "verificarId") || item.Value.Count != 1)
                throw Invalid();
        var search = query["busca"].ToString().Trim();
        if (search.Length > 4000 || search.Contains('\0')) throw Invalid();

        var page = 1;
        if (query.ContainsKey("pagina"))
        {
            var text = query["pagina"].ToString();
            if (text.Length == 0 || text.Any(c => c is < '0' or > '9') ||
                !int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out page) ||
                page is < 1 or > AccountQuery.MaxPage)
                throw Invalid();
        }
        Guid? verifyId = null;
        if (query.ContainsKey("verificarId"))
        {
            var text = query["verificarId"].ToString();
            if (text.Length != 36 || !Guid.TryParseExact(text, "D", out var id) || id == Guid.Empty)
                throw Invalid();
            verifyId = id;
        }
        return new AccountQuery(search, page, verifyId);
    }
    internal static InvalidRequestException Invalid() =>
        LabProblems.InvalidInput("parametro_listagem_invalido",
            "Use busca de até 4000 unidades UTF-16 sem caractere nulo, pagina de 1 a 107374183 e verificarId válido. Não repita parâmetros.");
}
