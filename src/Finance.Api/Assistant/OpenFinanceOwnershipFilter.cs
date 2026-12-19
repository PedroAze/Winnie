using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.OpenFinance;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

/// <summary>
/// Before any route that points to a connection, account or transaction, confirms at the
/// provider that the item still belongs to the current person. It also re-checks old rows:
/// a link saved locally does not prove ownership.
/// </summary>
public sealed class OpenFinanceOwnershipFilter : IEndpointFilter
{
    // Route parameter names used by the Open Finance routes.
    private const string ConnectionRouteKey = "connectionId";
    private const string AccountRouteKey = "accountId";
    private const string TransactionRouteKey = "transactionId";

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext invocation, EndpointFilterDelegate next)
    {
        var context = invocation.HttpContext;
        var ct = context.RequestAborted;
        var (pointsToRecord, itemId) = await FindProviderItemAsync(context, ct);
        if (pointsToRecord && itemId is null)
            return AssistantProblems.Error(context, 404, "not_found", "Registro não encontrado.");
        try
        {
            if (itemId is not null && !await BelongsToCurrentPersonAsync(context, itemId, ct))
                return AssistantProblems.Error(context, 403, "connection_not_authorized", "A conexão não está vinculada à sua pessoa.");
            return await next(invocation);
        }
        catch (Exception ex) when (ex is OpenFinanceProviderException or HttpRequestException
            || ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            return AssistantProblems.Error(context, 503, OpenFinanceEndpoints.ProviderUnavailableCode, "Não foi possível validar ou sincronizar a conexão agora.");
        }
    }

    private static async Task<(bool PointsToRecord, string? ItemId)> FindProviderItemAsync(HttpContext context, CancellationToken ct)
    {
        var db = context.RequestServices.GetRequiredService<AssistantDbContext>();
        var route = context.Request.RouteValues;
        if (route.TryGetValue(ConnectionRouteKey, out var connection))
        {
            var id = Guid.Parse(connection!.ToString()!);
            return (true, await db.OpenFinanceConnections.Where(x => x.Id == id).Select(x => x.ProviderItemId).SingleOrDefaultAsync(ct));
        }
        if (route.TryGetValue(AccountRouteKey, out var account))
        {
            var id = Guid.Parse(account!.ToString()!);
            return (true, await (from a in db.OpenFinanceAccounts
                                 join c in db.OpenFinanceConnections on a.ConnectionId equals c.Id
                                 where a.Id == id
                                 select c.ProviderItemId).SingleOrDefaultAsync(ct));
        }
        if (route.TryGetValue(TransactionRouteKey, out var transaction))
        {
            var id = Guid.Parse(transaction!.ToString()!);
            return (true, await (from t in db.OpenFinanceTransactions
                                 join a in db.OpenFinanceAccounts on t.AccountId equals a.Id
                                 join c in db.OpenFinanceConnections on a.ConnectionId equals c.Id
                                 where t.Id == id
                                 select c.ProviderItemId).SingleOrDefaultAsync(ct));
        }
        return (false, null);
    }

    private static async Task<bool> BelongsToCurrentPersonAsync(HttpContext context, string itemId, CancellationToken ct)
    {
        var item = await context.RequestServices.GetRequiredService<IOpenFinanceProvider>().GetConnectionAsync(itemId, ct);
        var ownership = context.RequestServices.GetRequiredService<OpenFinanceOwnership>();
        return item.Id == itemId && ownership.BelongsToCurrentPerson(item);
    }
}
