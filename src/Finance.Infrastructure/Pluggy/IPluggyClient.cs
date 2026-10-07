namespace Finance.Infrastructure.Pluggy;

public interface IPluggyClient
{
    Task<PluggyConnectTokenResponse> CreateConnectTokenAsync(
        string? clientUserId,
        CancellationToken cancellationToken);

    Task<PluggyItemsResponse> ListItemsAsync(CancellationToken cancellationToken);

    Task<PluggyItem> GetItemAsync(string itemId, CancellationToken cancellationToken);

    Task<PluggyAccountsResponse> ListAccountsAsync(
        string itemId,
        CancellationToken cancellationToken);

    Task<PluggyTransactionsResponse> ListTransactionsAsync(
        string accountId,
        string? cursor,
        CancellationToken cancellationToken);
}
