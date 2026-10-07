using System.Globalization;
using Finance.Api.Serialization;
using Finance.Infrastructure.Contracts;
using Microsoft.AspNetCore.WebUtilities;

namespace Finance.Api.Contracts;

internal sealed record VerificacaoContaResponse(string Id, bool CorrespondeBusca);
internal sealed record ListagemContasResponse(string Busca, int Pagina, IReadOnlyList<ContaResponse> Contas,
    string? ProximaPagina, VerificacaoContaResponse? Verificacao)
{
    public static ListagemContasResponse De(PaginaContasArmazenada pagina)
    {
        string? proxima = null;
        if (pagina.TemProxima)
        {
            if (pagina.Pagina >= ConsultaContas.PaginaMaxima) throw LeitorListagemContas.Invalida();
            var query = new Dictionary<string,string?> {
                ["busca"] = pagina.Busca,
                ["pagina"] = (pagina.Pagina + 1).ToString(CultureInfo.InvariantCulture)
            };
            if (pagina.Verificacao is not null) query["verificarId"] = pagina.Verificacao.Id.ToString("D");
            proxima = QueryHelpers.AddQueryString("/api/contas", query);
        }
        return new(pagina.Busca, pagina.Pagina,
            pagina.Contas.Select(x => ContaResponse.De(x.Id, x.Conta)).ToArray(), proxima,
            pagina.Verificacao is { } v ? new(v.Id.ToString("D"), v.CorrespondeBusca) : null);
    }
}
