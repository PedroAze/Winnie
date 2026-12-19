using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.OpenFinance;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static partial class OpenFinanceEndpoints
{
    private const int MaxItemIdLength = 200;
    // Stored when neither the provider nor the app report a status.
    private const string AuthorizedStatus = "authorized";

    private static void MapConnections(RouteGroupBuilder group)
    {
        group.MapPost("/connect-token", CreateConnectTokenAsync);
        group.MapGet("/connections", ListProviderConnectionsAsync);
        group.MapPost("/connections", RegisterConnectionAsync);
        group.MapGet("/saved-connections", ListSavedConnectionsAsync);
        group.MapGet("/local-connections", ListLocalConnectionsAsync);
        group.MapDelete("/connections/{connectionId:guid}", DeleteConnectionAsync);
    }

    private static async Task<IResult> CreateConnectTokenAsync(
        IOpenFinanceProvider provider, ICurrentPerson person, HttpContext context, CancellationToken ct)
    {
        if (person.Id == Guid.Empty) return NotAuthenticated(context);
        try
        {
            var token = await provider.CreateConnectTokenAsync(person.Id, ct);
            return Results.Ok(new { accessToken = token });
        }
        catch (OpenFinanceProviderException exception)
        {
            return ProviderUnavailable(context, exception, "create connect token", null,
                "Não foi possível iniciar a conexão do Open Finance agora.");
        }
    }

    private static async Task<IResult> ListProviderConnectionsAsync(
        OpenFinanceService service, HttpContext context, CancellationToken ct)
    {
        try
        {
            var result = await service.ListConnectionsAsync(ct);
            return Results.Ok(new
            {
                total = result.Total,
                connections = result.Connections.Select(item => new
                {
                    id = item.Id,
                    institution = item.Institution,
                    status = item.Status,
                    updatedAt = item.LastUpdatedAt,
                    origin = item.Origin,
                }),
            });
        }
        catch (OpenFinanceProviderException exception)
        {
            return ProviderUnavailable(context, exception, "list connections", null,
                "Não foi possível consultar as conexões do Open Finance agora.");
        }
    }

    /// <summary>
    /// Saves the connection created by the provider's widget, but only after confirming at the
    /// provider that the item belongs to the authenticated person.
    /// </summary>
    private static async Task<IResult> RegisterConnectionAsync(
        ConnectionRegistrationRequest request, AssistantDbContext db, ICurrentPerson person,
        IOpenFinanceProvider provider, OpenFinanceOwnership ownership, HttpContext context, CancellationToken ct)
    {
        if (person.Id == Guid.Empty) return NotAuthenticated(context);
        if (string.IsNullOrWhiteSpace(request.ItemId) || request.ItemId.Trim().Length > MaxItemIdLength)
            return InvalidData(context, "O identificador da conexão é inválido.");

        var itemId = request.ItemId.Trim();
        ProviderConnection item;
        try
        {
            item = await provider.GetConnectionAsync(itemId, ct);
        }
        catch (OpenFinanceProviderException exception)
        {
            return ProviderUnavailable(context, exception, "get item", itemId, "Não foi possível validar a conexão agora.");
        }
        if (item.Id != itemId || !ownership.BelongsToCurrentPerson(item))
            return AssistantProblems.Error(context, 403, "connection_not_authorized", "A conexão não está vinculada à sua pessoa.");

        var institution = item.Institution ?? request.Institution;
        var status = item.Status ?? request.Status ?? AuthorizedStatus;
        var connection = await db.OpenFinanceConnections.SingleOrDefaultAsync(x => x.ProviderItemId == itemId, ct);
        if (connection is null)
        {
            connection = new OpenFinanceConnection(Guid.NewGuid(), person.Id, itemId, institution, status, DateTimeOffset.UtcNow);
            db.OpenFinanceConnections.Add(connection);
        }
        connection.Update(institution, status, item.UpdatedAt);

        await db.SaveChangesAsync(ct);
        return Results.Ok(new
        {
            id = connection.Id,
            itemId = connection.ProviderItemId,
            institution = connection.Institution,
            status = connection.Status,
        });
    }

    /// <summary>
    /// Lists the saved connections, re-checking each one at the provider and refreshing the
    /// institution name and status on the way.
    /// </summary>
    private static async Task<IResult> ListSavedConnectionsAsync(
        AssistantDbContext db, IOpenFinanceProvider provider, OpenFinanceOwnership ownership,
        HttpContext context, CancellationToken ct)
    {
        var saved = await db.OpenFinanceConnections.ToListAsync(ct);
        var owned = new List<OpenFinanceConnection>();
        foreach (var connection in saved)
        {
            ProviderConnection item;
            try
            {
                item = await provider.GetConnectionAsync(connection.ProviderItemId, ct);
            }
            catch (OpenFinanceProviderException exception)
            {
                return ProviderUnavailable(context, exception, "get saved item", connection.ProviderItemId,
                    "Não foi possível validar as conexões salvas agora.");
            }
            if (item.Id != connection.ProviderItemId || !ownership.BelongsToCurrentPerson(item)) continue;

            owned.Add(connection);
            var institution = await IdentifyInstitutionAsync(provider, connection, item, context, ct);
            connection.Update(institution, item.Status ?? connection.Status, item.UpdatedAt);
        }

        await db.SaveChangesAsync(ct);
        return Results.Ok(owned
            .OrderBy(x => x.Institution)
            .Select(x => new
            {
                id = x.Id,
                itemId = x.ProviderItemId,
                institution = x.Institution,
                status = x.Status,
                createdAt = x.CreatedAt,
                updatedAt = x.ProviderUpdatedAt,
            }));
    }

    /// <summary>
    /// Uses the connector name; when it is a placeholder, tries the first account name.
    /// Failing to list accounts does not break the listing — it only keeps the current name.
    /// </summary>
    private static async Task<string?> IdentifyInstitutionAsync(
        IOpenFinanceProvider provider, OpenFinanceConnection connection, ProviderConnection item, HttpContext context, CancellationToken ct)
    {
        var institution = item.Institution ?? connection.Institution;
        if (!IsProviderPlaceholderName(institution)) return institution;
        try
        {
            var accounts = await provider.ListAccountsAsync(connection.ProviderItemId, ct);
            var accountName = accounts
                .Select(x => x.MarketingName ?? x.Name)
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
            return accountName ?? institution;
        }
        catch (OpenFinanceProviderException exception)
        {
            LogProviderFailure(context, exception, "identify the institution", connection.ProviderItemId);
            return institution;
        }
    }

    private static async Task<IResult> ListLocalConnectionsAsync(
        AssistantDbContext db, ICurrentPerson person, CancellationToken ct)
    {
        var connections = await db.OpenFinanceConnections
            .Where(x => x.PersonId == person.Id)
            .OrderBy(x => x.Institution)
            .Select(x => new
            {
                id = x.Id,
                institution = x.Institution,
                status = x.Status,
                createdAt = x.CreatedAt,
                updatedAt = x.ProviderUpdatedAt,
            })
            .ToListAsync(ct);
        return Results.Ok(connections);
    }

    /// <summary>Removes the connection with its accounts and imported transactions, in a single database transaction.</summary>
    private static async Task<IResult> DeleteConnectionAsync(
        Guid connectionId, AssistantDbContext db, ICurrentPerson person, HttpContext context, CancellationToken ct)
    {
        var exists = await db.OpenFinanceConnections.AnyAsync(x => x.Id == connectionId && x.PersonId == person.Id, ct);
        if (!exists) return NotFound(context, "A conexão não foi encontrada.");

        await using var dbTransaction = await db.Database.BeginTransactionAsync(ct);
        var accounts = db.OpenFinanceAccounts.Where(x => x.ConnectionId == connectionId && x.PersonId == person.Id);
        var accountIds = accounts.Select(x => x.Id);
        var transactions = db.OpenFinanceTransactions.Where(x => x.PersonId == person.Id && accountIds.Contains(x.AccountId));
        var transactionIds = transactions.Select(x => x.Id);
        // The other side of a transfer may live in another connection: unpair it first, or it would
        // keep pointing at a deleted row and break every later reconciliation.
        await db.OpenFinanceTransactions
            .Where(x => x.PersonId == person.Id && x.CounterpartId != null && transactionIds.Contains(x.CounterpartId.Value))
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.CounterpartId, (Guid?)null), ct);
        await transactions.ExecuteDeleteAsync(ct);
        await accounts.ExecuteDeleteAsync(ct);
        await db.OpenFinanceConnections
            .Where(x => x.Id == connectionId && x.PersonId == person.Id)
            .ExecuteDeleteAsync(ct);
        await dbTransaction.CommitAsync(ct);
        return Results.NoContent();
    }
}
