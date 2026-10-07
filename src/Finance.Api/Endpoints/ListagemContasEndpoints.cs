using Finance.Api.Contracts;
using Finance.Api.Errors;
using Finance.Api.Serialization;
using Finance.Infrastructure.Services;

namespace Finance.Api.Endpoints;

internal static class ListagemContasEndpoints
{
    public static void MapearListagemContas(this WebApplication app) =>
        app.MapGet("/api/contas", async (HttpContext ctx, ListagemContasSqlServer listagem) =>
        {
            ctx.Response.Headers.CacheControl = "no-store";
            try
            {
                var consulta = LeitorListagemContas.Ler(ctx.Request.Query);
                var pagina = await listagem.ConsultarAsync(consulta, ctx.RequestAborted);
                return Results.Ok(ListagemContasResponse.De(pagina));
            }
            catch (RequisicaoInvalidaException e) { return e.Resultado(); }
        });
}
