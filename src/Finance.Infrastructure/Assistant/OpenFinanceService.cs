using Finance.Infrastructure.Pluggy;

namespace Finance.Infrastructure.Assistant;

public sealed class OpenFinanceService(IPluggyClient pluggy, ICurrentPerson person, OpenFinanceOwnership ownership)
{
    public async Task<OpenFinanceConnectionsResult> ListConnectionsAsync(
        CancellationToken cancellationToken)
    {
        if (person.Id == Guid.Empty)
            throw new InvalidOperationException("An authenticated person is required.");

        var items = await pluggy.ListItemsAsync(cancellationToken);
        var owned = items.Results.Where(ownership.BelongsToCurrentPerson).ToArray();
        return new(
            owned.Length,
            owned.Select(item => new PluggyItemSummary(
                item.Id,
                item.Connector?.Name,
                item.Status,
                item.LastUpdatedAt,
                "MeuPluggy")).ToArray());
    }
}

public sealed record OpenFinanceConnectionsResult(
    int Total,
    IReadOnlyList<PluggyItemSummary> Connections);

public sealed record PluggyItemSummary(
    string Id,
    string? Institution,
    string? Status,
    DateTimeOffset? LastUpdatedAt,
    string Origin);
