using Finance.Infrastructure.Pluggy;

namespace Finance.Api.Tests.Pluggy;

internal sealed class PluggyFake : IPluggyClient
{
    public List<PluggyItem> Items { get; } = [];
    public List<PluggyAccount> Accounts { get; } = [];
    public Func<string, string?, PluggyTransactionsResponse> Transactions { get; set; }
        = (_, _) => new(0, [], null);
    public bool Unavailable { get; set; }
    /// <summary>What <see cref="GetItemAsync"/> throws while <see cref="Unavailable"/>.</summary>
    public PluggyDependencyException Failure { get; set; } = new("Unavailable");
    public Task<PluggyItem> GetItemAsync(string itemId, CancellationToken cancellationToken)
        => Unavailable ? throw Failure
            : Task.FromResult(Items.Single(x => x.Id == itemId));
    public Task<PluggyItemsResponse> ListItemsAsync(CancellationToken cancellationToken)
        => Task.FromResult(new PluggyItemsResponse(Items.Count, Items));
    public Task<PluggyAccountsResponse> ListAccountsAsync(string itemId, CancellationToken cancellationToken)
    {
        var accounts = Accounts.Where(x => x.ItemId == itemId).ToList();
        return Task.FromResult(new PluggyAccountsResponse(accounts.Count, accounts));
    }
    public Task<PluggyTransactionsResponse> ListTransactionsAsync(string accountId, string? cursor, CancellationToken cancellationToken)
        => Task.FromResult(Transactions(accountId, cursor));
    public Task<PluggyConnectTokenResponse> CreateConnectTokenAsync(string? clientUserId, CancellationToken cancellationToken)
        => Task.FromResult(new PluggyConnectTokenResponse("fake"));
}
