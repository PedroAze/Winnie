using Finance.Api.Contracts;
using Finance.Api.Errors;
using Finance.Api.Serialization;
using Finance.Infrastructure.Services;

namespace Finance.Api.Endpoints;

internal static class AccountListEndpoints
{
    public static void MapAccountList(this WebApplication app) =>
        app.MapGet("/api/accounts", async (HttpContext ctx, AccountListingSqlServer listing) =>
        {
            ctx.Response.Headers.CacheControl = "no-store";
            try
            {
                var accountQuery = AccountListQueryReader.Read(ctx.Request.Query);
                var page = await listing.FindAsync(accountQuery, ctx.RequestAborted);
                return Results.Ok(AccountListResponse.From(page));
            }
            catch (InvalidRequestException e) { return e.ToResult(); }
        });
}
