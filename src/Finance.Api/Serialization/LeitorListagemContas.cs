using System.Globalization;
using Finance.Api.Errors;
using Finance.Infrastructure.Contracts;

namespace Finance.Api.Serialization;

internal static class LeitorListagemContas
{
    public static ConsultaContas Ler(IQueryCollection query)
    {
        foreach (var item in query)
            if (item.Key is not ("busca" or "pagina" or "verificarId") || item.Value.Count != 1)
                throw Invalida();
        var busca = query["busca"].ToString().Trim();
        if (busca.Length > 4000 || busca.Contains('\0')) throw Invalida();

        var pagina = 1;
        if (query.ContainsKey("pagina"))
        {
            var texto = query["pagina"].ToString();
            if (texto.Length == 0 || texto.Any(c => c is < '0' or > '9') ||
                !int.TryParse(texto, NumberStyles.None, CultureInfo.InvariantCulture, out pagina) ||
                pagina is < 1 or > ConsultaContas.PaginaMaxima)
                throw Invalida();
        }
        Guid? verificarId = null;
        if (query.ContainsKey("verificarId"))
        {
            var texto = query["verificarId"].ToString();
            if (texto.Length != 36 || !Guid.TryParseExact(texto, "D", out var id) || id == Guid.Empty)
                throw Invalida();
            verificarId = id;
        }
        return new ConsultaContas(busca, pagina, verificarId);
    }
    internal static RequisicaoInvalidaException Invalida() =>
        ProblemasHttp.Entrada("parametro_listagem_invalido",
            "Use busca de até 4000 unidades UTF-16 sem caractere nulo, pagina de 1 a 107374183 e verificarId válido. Não repita parâmetros.");
}
