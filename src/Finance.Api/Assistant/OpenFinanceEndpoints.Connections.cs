using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static partial class OpenFinanceEndpoints
{
    private const int MaxItemIdLength = 200;

    private static void MapConnections(RouteGroupBuilder group)
    {
        group.MapPost("/connect-token", CreateConnectTokenAsync);
        group.MapGet("/conexoes", ListProviderConnectionsAsync);
        group.MapPost("/conexoes", RegisterConnectionAsync);
        group.MapGet("/conexoes-salvas", ListSavedConnectionsAsync);
        group.MapGet("/conexoes-locais", ListLocalConnectionsAsync);
        group.MapDelete("/conexoes/{conexaoId:guid}", DeleteConnectionAsync);
    }

    private static async Task<IResult> CreateConnectTokenAsync(
        IPluggyClient pluggy, ICurrentPerson person, HttpContext context, CancellationToken ct)
    {
        if (person.Id == Guid.Empty) return NotAuthenticated(context);
        try
        {
            var token = await pluggy.CreateConnectTokenAsync(person.Id.ToString(), ct);
            return Results.Ok(new { accessToken = token.AccessToken });
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyUnavailable(context, exception, "create connect token", null,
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
                conexoes = result.Connections.Select(item => new
                {
                    id = item.Id,
                    instituicao = item.Institution,
                    estado = item.Status,
                    ultimaAtualizacao = item.LastUpdatedAt,
                    origem = item.Origin,
                }),
            });
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyUnavailable(context, exception, "list connections", null,
                "Não foi possível consultar as conexões do Open Finance agora.");
        }
    }

    /// <summary>
    /// Saves the connection created by the Pluggy widget, but only after confirming at the
    /// provider that the item belongs to the authenticated person.
    /// </summary>
    private static async Task<IResult> RegisterConnectionAsync(
        RegistrarConexaoRequest request, AssistantDbContext db, ICurrentPerson person,
        IPluggyClient pluggy, OpenFinanceOwnership ownership, HttpContext context, CancellationToken ct)
    {
        if (person.Id == Guid.Empty) return NotAuthenticated(context);
        if (string.IsNullOrWhiteSpace(request.ItemId) || request.ItemId.Trim().Length > MaxItemIdLength)
            return InvalidData(context, "O identificador da conexão é inválido.");

        var itemId = request.ItemId.Trim();
        PluggyItem item;
        try
        {
            item = await pluggy.GetItemAsync(itemId, ct);
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyUnavailable(context, exception, "get item", itemId, "Não foi possível validar a conexão agora.");
        }
        if (item.Id != itemId || !ownership.BelongsToCurrentPerson(item))
            return AssistantProblems.Error(context, 403, "conexao_nao_autorizada", "A conexão não está vinculada à sua pessoa.");

        var institution = item.Connector?.Name ?? request.Instituicao;
        var status = item.Status ?? request.Estado ?? "autorizada";
        var connection = await db.OpenFinanceConnections.SingleOrDefaultAsync(x => x.ProviderItemId == itemId, ct);
        if (connection is null)
        {
            connection = new OpenFinanceConnection(Guid.NewGuid(), person.Id, itemId, institution, status, DateTimeOffset.UtcNow);
            db.OpenFinanceConnections.Add(connection);
        }
        connection.Update(institution, status, item.LastUpdatedAt);

        await db.SaveChangesAsync(ct);
        return Results.Ok(new
        {
            id = connection.Id,
            itemId = connection.ProviderItemId,
            instituicao = connection.Institution,
            estado = connection.Status,
        });
    }

    /// <summary>
    /// Lists the saved connections, re-checking each one at the provider and refreshing the
    /// institution name and status on the way.
    /// </summary>
    private static async Task<IResult> ListSavedConnectionsAsync(
        AssistantDbContext db, IPluggyClient pluggy, OpenFinanceOwnership ownership,
        HttpContext context, CancellationToken ct)
    {
        var saved = await db.OpenFinanceConnections.ToListAsync(ct);
        var owned = new List<OpenFinanceConnection>();
        foreach (var connection in saved)
        {
            PluggyItem item;
            try
            {
                item = await pluggy.GetItemAsync(connection.ProviderItemId, ct);
            }
            catch (PluggyDependencyException exception)
            {
                return PluggyUnavailable(context, exception, "get saved item", connection.ProviderItemId,
                    "Não foi possível validar as conexões salvas agora.");
            }
            if (item.Id != connection.ProviderItemId || !ownership.BelongsToCurrentPerson(item)) continue;

            owned.Add(connection);
            var institution = await IdentifyInstitutionAsync(pluggy, connection, item, context, ct);
            connection.Update(institution, item.Status ?? connection.Status, item.LastUpdatedAt);
        }

        await db.SaveChangesAsync(ct);
        return Results.Ok(owned
            .OrderBy(x => x.Institution)
            .Select(x => new
            {
                id = x.Id,
                itemId = x.ProviderItemId,
                instituicao = x.Institution,
                estado = x.Status,
                criadaEm = x.CreatedAt,
                ultimaAtualizacao = x.ProviderUpdatedAt,
            }));
    }

    /// <summary>
    /// Uses the connector name; when it is a placeholder, tries the first account name.
    /// Failing to list accounts does not break the listing — it only keeps the current name.
    /// </summary>
    private static async Task<string?> IdentifyInstitutionAsync(
        IPluggyClient pluggy, OpenFinanceConnection connection, PluggyItem item, HttpContext context, CancellationToken ct)
    {
        var institution = item.Connector?.Name ?? connection.Institution;
        if (!IsProviderPlaceholderName(institution)) return institution;
        try
        {
            var accounts = await pluggy.ListAccountsAsync(connection.ProviderItemId, ct);
            var accountName = accounts.Results
                .Select(x => x.MarketingName ?? x.Name)
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
            return accountName ?? institution;
        }
        catch (PluggyDependencyException exception)
        {
            LogPluggyFailure(context, exception, "identify the institution", connection.ProviderItemId);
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
                instituicao = x.Institution,
                estado = x.Status,
                criadaEm = x.CreatedAt,
                ultimaAtualizacao = x.ProviderUpdatedAt,
            })
            .ToListAsync(ct);
        return Results.Ok(connections);
    }

    /// <summary>Removes the connection with its accounts and imported transactions, in a single database transaction.</summary>
    private static async Task<IResult> DeleteConnectionAsync(
        Guid conexaoId, AssistantDbContext db, ICurrentPerson person, HttpContext context, CancellationToken ct)
    {
        var exists = await db.OpenFinanceConnections.AnyAsync(x => x.Id == conexaoId && x.PersonId == person.Id, ct);
        if (!exists) return NotFound(context, "A conexão não foi encontrada.");

        await using var dbTransaction = await db.Database.BeginTransactionAsync(ct);
        var accounts = db.OpenFinanceAccounts.Where(x => x.ConnectionId == conexaoId && x.PersonId == person.Id);
        var accountIds = accounts.Select(x => x.Id);
        await db.OpenFinanceTransactions
            .Where(x => x.PersonId == person.Id && accountIds.Contains(x.AccountId))
            .ExecuteDeleteAsync(ct);
        await accounts.ExecuteDeleteAsync(ct);
        await db.OpenFinanceConnections
            .Where(x => x.Id == conexaoId && x.PersonId == person.Id)
            .ExecuteDeleteAsync(ct);
        await dbTransaction.CommitAsync(ct);
        return Results.NoContent();
    }
}
