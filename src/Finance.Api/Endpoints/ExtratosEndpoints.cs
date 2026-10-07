using Finance.Api.Contracts;
using Finance.Api.Errors;
using Finance.Api.Serialization;
using Finance.Infrastructure.Exceptions;
using Finance.Infrastructure.Services;
namespace Finance.Api.Endpoints;
internal static class ExtratosEndpoints
{
    public static void MapearExtratos(this WebApplication app)
    {
        app.MapGet("/api/contas/{id}/extrato", async (string id, HttpContext ctx, ExtratosSqlServer extratos) =>
        {
            try
            {
                var guid = LeitorRequisicao.LerId(id);
                var continuacao = LeitorExtrato.Ler(ctx.Request.Query);
                var result = await extratos.ConsultarAsync(guid, continuacao, ctx.RequestAborted);
                return result is null ? ProblemasHttp.NaoEncontrada() : Results.Ok(ExtratoResponse.De(result));
            }
            catch (RequisicaoInvalidaException erro) { return erro.Resultado(); }
            catch (ContinuacaoExtratoInvalidaException)
            {
                return ProblemasHttp.Criar(400, "continuacao_extrato_invalida", "Continuação inválida",
                    "As referências de continuação não formam uma posição válida para esta conta.");
            }
        });
    }
}
