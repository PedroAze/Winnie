using System.Globalization;
using Finance.Api.Errors;
using Finance.Api.Serialization;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;

namespace Finance.Api.Assistant;

public static class ReviewEndpoints
{
    private const int PageSize = 20;
    private const string ReloadAndCheckMessage = "Recarregue o registro e confira os dados antes de tentar novamente.";

    // API contract with the Android app (refactor PR 4b).
    public sealed record EntradaMovimento(string Valor, string Moeda, string Tipo, string Data,
        string Categoria = PersonalTransaction.UnidentifiedCategory, string? Fonte = null, string? Descricao = null)
    {
        public PersonalTransactionData ToDomain()
        {
            ArgumentNullException.ThrowIfNull(Valor);
            ValorMonetarioTexto.ValidarFormato(Valor);
            var amount = ValorMonetarioTexto.ConverterExatamente(Valor);
            if (!DateOnly.TryParseExact(Data, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                throw new ArgumentException("Invalid date.", nameof(Data));
            return new(amount, Moeda, Tipo, date, Categoria, Fonte, Descricao);
        }
    }

    public static void MapReview(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistente").RequireAuthorization();
        group.MapGet("/pendencias", (HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, () => ListPendingAsync(context, service, ct)));
        group.MapGet("/pendencias/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () => WithVersion(context, await service.GetPendingAsync(id, ct), x => x.Versao)));
        group.MapGet("/movimentacoes/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () => WithVersion(context, await service.GetTransactionAsync(id, ct), x => x.Versao)));
        group.MapPost("/pendencias/{id:guid}/confirmacao", (Guid id, EntradaMovimento request, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () => WithVersion(context,
                await service.ConfirmAsync(id, request.ToDomain(), context.Request.Headers.IfMatch, ct), x => x.Versao)));
        group.MapPut("/movimentacoes/{id:guid}", (Guid id, EntradaMovimento request, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () => WithVersion(context,
                await service.CorrectAsync(id, request.ToDomain(), context.Request.Headers.IfMatch, ct), x => x.Versao)));
        group.MapDelete("/pendencias/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () =>
            {
                await service.DiscardAsync(id, context.Request.Headers.IfMatch, ct);
                return Results.NoContent();
            }));
        group.MapDelete("/movimentacoes/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () =>
            {
                await service.DeleteAsync(id, context.Request.Headers.IfMatch, ct);
                return Results.NoContent();
            }));
    }

    // Only "pagina" is accepted, once: an unknown filter is an error, never silently ignored.
    private static async Task<IResult> ListPendingAsync(HttpContext context, ReviewService service, CancellationToken ct)
    {
        var query = context.Request.Query;
        if (query.Keys.Any(x => x != "pagina") || (query.TryGetValue("pagina", out var values) && values.Count != 1))
            return AssistantProblems.Error(context, 400, "entrada_invalida", "Consulta invalida.");
        var page = 1;
        if (query.TryGetValue("pagina", out values)
            && (!int.TryParse(values, NumberStyles.None, CultureInfo.InvariantCulture, out page) || page < 1 || page > int.MaxValue / PageSize))
            return AssistantProblems.Error(context, 400, "entrada_invalida", "Pagina invalida.");
        var result = await service.ListPendingAsync(page, ct);
        return Results.Ok(new { itens = result.Items, proximaPagina = result.NextPage });
    }

    // The version goes out as an ETag; the next write must send it back in If-Match.
    private static IResult WithVersion<T>(HttpContext context, T dto, Func<T, string> version)
    {
        context.Response.Headers.ETag = "\"" + version(dto) + "\"";
        return Results.Ok(dto);
    }

    private static async Task<IResult> HandleReviewErrors(HttpContext context, Func<Task<IResult>> action)
    {
        try
        {
            return await action();
        }
        catch (ReviewException ex)
        {
            var (status, code) = ex.Failure switch
            {
                ReviewFailure.NotFound => (404, "recurso_nao_encontrado"),
                ReviewFailure.Expired => (410, "pendencia_expirada"),
                ReviewFailure.MissingVersion => (428, "versao_obrigatoria"),
                ReviewFailure.Stale => (412, "versao_desatualizada"),
                _ => (400, "entrada_invalida"),
            };
            return AssistantProblems.Error(context, status, code, ReloadAndCheckMessage);
        }
        catch (RequisicaoInvalidaException)
        {
            return AssistantProblems.Error(context, 422, "valor_invalido", "Informe valor decimal exato como texto.");
        }
        catch (ArgumentException ex)
        {
            var field = RequestField(ex.ParamName);
            return AssistantProblems.Error(context, 422, field == "valor" ? "valor_invalido" : "entrada_invalida", "Campo invalido: " + field + ".");
        }
    }

    // The exception names a domain property (English) or a request property; the response
    // names the JSON field the app sent.
    private static string RequestField(string? propertyName) => propertyName switch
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
        _ => "dados",
    };
}
