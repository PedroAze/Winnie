using Finance.Api.Contracts;
using Finance.Api.Errors;
using Finance.Api.Serialization;
using Finance.Infrastructure.Exceptions;
using Finance.Infrastructure.Services;
namespace Finance.Api.Endpoints;
internal static class StatementEndpoints
{
    public static void MapStatements(this WebApplication app)
    {
        app.MapGet("/api/accounts/{id}/statement", async (string id, HttpContext ctx, StatementsSqlServer statements) =>
        {
            try
            {
                var guid = RequestReader.ReadId(id);
                var continuation = StatementQueryReader.Read(ctx.Request.Query);
                var result = await statements.FindAsync(guid, continuation, ctx.RequestAborted);
                return result is null ? LabProblems.NotFound() : Results.Ok(StatementResponse.From(result));
            }
            catch (InvalidRequestException error) { return error.ToResult(); }
            catch (InvalidStatementContinuationException)
            {
                return LabProblems.Create(400, "invalid_statement_continuation", "Continuação inválida",
                    "As referências de continuação não formam uma posição válida para esta conta.");
            }
        });
    }
}
