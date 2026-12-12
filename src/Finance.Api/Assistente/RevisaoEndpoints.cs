using System.Globalization;
using Finance.Api.Errors;
using Finance.Api.Serialization;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;

namespace Finance.Api.Assistente;

public static class RevisaoEndpoints
{
    public sealed record EntradaMovimento(string Valor, string Moeda, string Tipo, string Data,
        string Categoria = "nao_identificada", string? Fonte = null, string? Descricao = null)
    {
        public PersonalTransactionData Converter()
        {
            ArgumentNullException.ThrowIfNull(Valor);
            ValorMonetarioTexto.ValidarFormato(Valor);
            var valor = ValorMonetarioTexto.ConverterExatamente(Valor);
            if (!DateOnly.TryParseExact(Data, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
                throw new ArgumentException("Data invalida.", nameof(Data));
            return new(valor, Moeda, Tipo, data, Categoria, Fonte, Descricao);
        }
    }
    public static void MapearRevisao(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistente").RequireAuthorization();
        group.MapGet("/pendencias", async (HttpContext context, ReviewService service, CancellationToken ct) => await Executar(context, async () =>
        {
            var query = context.Request.Query;
            if (query.Keys.Any(x => x != "pagina") || (query.TryGetValue("pagina", out var p) && p.Count != 1))
                return ProblemasAssistente.Erro(context, 400, "entrada_invalida", "Consulta invalida.");
            var pagina = 1;
            if (query.TryGetValue("pagina", out p) && (!int.TryParse(p, NumberStyles.None, CultureInfo.InvariantCulture, out pagina) || pagina < 1 || pagina > int.MaxValue / 20))
                return ProblemasAssistente.Erro(context, 400, "entrada_invalida", "Pagina invalida.");
            var resultado = await service.ListPendingAsync(pagina, ct);
            return Results.Ok(new { itens = resultado.Items, proximaPagina = resultado.NextPage });
        }));
        group.MapGet("/pendencias/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct) => Executar(context, async () =>
        { var dto = await service.GetPendingAsync(id, ct); context.Response.Headers.ETag = Etag(dto.Versao); return Results.Ok(dto); }));
        group.MapGet("/movimentacoes/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct) => Executar(context, async () =>
        { var dto = await service.GetTransactionAsync(id, ct); context.Response.Headers.ETag = Etag(dto.Versao); return Results.Ok(dto); }));
        group.MapPost("/pendencias/{id:guid}/confirmacao", (Guid id, EntradaMovimento entrada, HttpContext context, ReviewService service, CancellationToken ct) => Executar(context, async () =>
        { var dto = await service.ConfirmAsync(id, entrada.Converter(), context.Request.Headers.IfMatch, ct); context.Response.Headers.ETag = Etag(dto.Versao); return Results.Ok(dto); }));
        group.MapPut("/movimentacoes/{id:guid}", (Guid id, EntradaMovimento entrada, HttpContext context, ReviewService service, CancellationToken ct) => Executar(context, async () =>
        { var dto = await service.CorrectAsync(id, entrada.Converter(), context.Request.Headers.IfMatch, ct); context.Response.Headers.ETag = Etag(dto.Versao); return Results.Ok(dto); }));
        group.MapDelete("/pendencias/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct) => Executar(context, async () =>
        { await service.DiscardAsync(id, context.Request.Headers.IfMatch, ct); return Results.NoContent(); }));
        group.MapDelete("/movimentacoes/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct) => Executar(context, async () =>
        { await service.DeleteAsync(id, context.Request.Headers.IfMatch, ct); return Results.NoContent(); }));
    }
    private static string Etag(string versao) => "\"" + versao + "\"";
    private static async Task<IResult> Executar(HttpContext context, Func<Task<IResult>> action)
    {
        try { return await action(); }
        catch (ReviewException ex)
        {
            var (status, codigo) = ex.Failure switch
            {
                ReviewFailure.NotFound => (404, "recurso_nao_encontrado"),
                ReviewFailure.Expired => (410, "pendencia_expirada"),
                ReviewFailure.MissingVersion => (428, "versao_obrigatoria"),
                ReviewFailure.Stale => (412, "versao_desatualizada"),
                _ => (400, "entrada_invalida")
            };
            return ProblemasAssistente.Erro(context, status, codigo, "Recarregue o registro e confira os dados antes de tentar novamente.");
        }
        catch (RequisicaoInvalidaException) { return ProblemasAssistente.Erro(context, 422, "valor_invalido", "Informe valor decimal exato como texto."); }
        catch (ArgumentException ex) { return ProblemasAssistente.Erro(context, 422, CampoDaRequisicao(ex.ParamName) == "valor" ? "valor_invalido" : "entrada_invalida", "Campo invalido: " + CampoDaRequisicao(ex.ParamName) + "."); }
    }

    // A exceção aponta a propriedade do domínio (em inglês) ou da requisição; a resposta aponta
    // o campo do JSON que a pessoa enviou.
    private static string CampoDaRequisicao(string? propriedade) => propriedade switch
    {
        nameof(EntradaMovimento.Valor) => "valor",
        nameof(EntradaMovimento.Data) => "data",
        nameof(PersonalTransactionData.Amount) => "valor",
        nameof(PersonalTransactionData.Currency) => "moeda",
        nameof(PersonalTransactionData.Type) => "tipo",
        nameof(PersonalTransactionData.Date) => "data",
        nameof(PersonalTransactionData.Category) => "categoria",
        nameof(PersonalTransactionData.Source) => "fonte",
        nameof(PersonalTransactionData.Description) => "descricao",
        _ => "dados"
    };
}
