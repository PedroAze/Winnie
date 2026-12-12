using System.Globalization;
using System.Text.Json;
using Finance.Api.Errors;
using Finance.Api.Serialization;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;

namespace Finance.Api.Assistant;

public static class ReviewEndpoints
{
    private const int PageSize = 20;
    private const string ReloadAndCheckMessage = "Recarregue o registro e confira os dados antes de tentar novamente.";

    private const string PageQueryKey = "page";

    // API contract with the Android app: the property names are the JSON fields. They match the
    // domain names on purpose, so a domain validation error can name the field the app sent.
    public sealed record TransactionInput(string Amount, string Currency, string Type, string Date,
        string Category = PersonalTransaction.UnidentifiedCategory, string? Source = null, string? Description = null)
    {
        public PersonalTransactionData ToDomain()
        {
            ArgumentNullException.ThrowIfNull(Amount);
            ValorMonetarioTexto.ValidarFormato(Amount);
            var amount = ValorMonetarioTexto.ConverterExatamente(Amount);
            if (!DateOnly.TryParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                throw new ArgumentException("Invalid date.", nameof(Date));
            return new(amount, Currency, Type, date, Category, Source, Description);
        }
    }

    public static void MapReview(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistant").RequireAuthorization();
        group.MapGet("/pending-reviews", (HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, () => ListPendingAsync(context, service, ct)));
        group.MapGet("/pending-reviews/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () => WithVersion(context, await service.GetPendingAsync(id, ct), x => x.Version)));
        group.MapGet("/transactions/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () => WithVersion(context, await service.GetTransactionAsync(id, ct), x => x.Version)));
        group.MapPost("/pending-reviews/{id:guid}/confirmation", (Guid id, TransactionInput request, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () => WithVersion(context,
                await service.ConfirmAsync(id, request.ToDomain(), context.Request.Headers.IfMatch, ct), x => x.Version)));
        group.MapPut("/transactions/{id:guid}", (Guid id, TransactionInput request, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () => WithVersion(context,
                await service.CorrectAsync(id, request.ToDomain(), context.Request.Headers.IfMatch, ct), x => x.Version)));
        group.MapDelete("/pending-reviews/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () =>
            {
                await service.DiscardAsync(id, context.Request.Headers.IfMatch, ct);
                return Results.NoContent();
            }));
        group.MapDelete("/transactions/{id:guid}", (Guid id, HttpContext context, ReviewService service, CancellationToken ct)
            => HandleReviewErrors(context, async () =>
            {
                await service.DeleteAsync(id, context.Request.Headers.IfMatch, ct);
                return Results.NoContent();
            }));
    }

    // Only "page" is accepted, once: an unknown filter is an error, never silently ignored.
    private static async Task<IResult> ListPendingAsync(HttpContext context, ReviewService service, CancellationToken ct)
    {
        var query = context.Request.Query;
        if (query.Keys.Any(x => x != PageQueryKey) || (query.TryGetValue(PageQueryKey, out var values) && values.Count != 1))
            return AssistantProblems.Error(context, 400, "invalid_input", "Consulta invalida.");
        var page = 1;
        if (query.TryGetValue(PageQueryKey, out values)
            && (!int.TryParse(values, NumberStyles.None, CultureInfo.InvariantCulture, out page) || page < 1 || page > int.MaxValue / PageSize))
            return AssistantProblems.Error(context, 400, "invalid_input", "Pagina invalida.");
        var result = await service.ListPendingAsync(page, ct);
        return Results.Ok(new { items = result.Items, nextPage = result.NextPage });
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
                ReviewFailure.NotFound => (404, "resource_not_found"),
                ReviewFailure.Expired => (410, "review_expired"),
                ReviewFailure.MissingVersion => (428, "version_required"),
                ReviewFailure.Stale => (412, "stale_version"),
                _ => (400, "invalid_input"),
            };
            return AssistantProblems.Error(context, status, code, ReloadAndCheckMessage);
        }
        catch (RequisicaoInvalidaException)
        {
            return AssistantProblems.Error(context, 422, "invalid_amount", "Informe valor decimal exato como texto.");
        }
        catch (ArgumentException ex)
        {
            var field = RequestField(ex.ParamName);
            return AssistantProblems.Error(context, 422, field == AmountField ? "invalid_amount" : "invalid_input", "Campo invalido: " + field + ".");
        }
    }

    private const string AmountField = "amount";

    // The exception names a property of TransactionInput or of the domain data; both use the
    // same names, so the JSON field is the camelCase name. Anything else is reported as "body".
    private static readonly HashSet<string> RequestFields = typeof(TransactionInput).GetProperties()
        .Select(x => x.Name).ToHashSet(StringComparer.Ordinal);

    private static string RequestField(string? propertyName)
        => propertyName is not null && RequestFields.Contains(propertyName)
            ? JsonNamingPolicy.CamelCase.ConvertName(propertyName)
            : "body";
}
