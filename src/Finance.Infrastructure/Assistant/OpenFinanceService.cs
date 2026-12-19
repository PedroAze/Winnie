using Finance.Infrastructure.OpenFinance;

namespace Finance.Infrastructure.Assistant;

public sealed class OpenFinanceService(IOpenFinanceProvider provider, ICurrentPerson person, OpenFinanceOwnership ownership)
{
    public async Task<OpenFinanceConnectionsResult> ListConnectionsAsync(
        CancellationToken cancellationToken)
    {
        if (person.Id == Guid.Empty)
            throw new InvalidOperationException("An authenticated person is required.");

        var connections = await provider.ListConnectionsAsync(cancellationToken);
        var owned = connections.Where(ownership.BelongsToCurrentPerson).ToArray();
        return new(
            owned.Length,
            owned.Select(connection => new ProviderConnectionSummary(
                connection.Id,
                connection.Institution,
                connection.Status,
                connection.UpdatedAt,
                provider.ConnectionOrigin)).ToArray());
    }
}

public sealed record OpenFinanceConnectionsResult(
    int Total,
    IReadOnlyList<ProviderConnectionSummary> Connections);

public sealed record ProviderConnectionSummary(
    string Id,
    string? Institution,
    string? Status,
    DateTimeOffset? LastUpdatedAt,
    string Origin);
