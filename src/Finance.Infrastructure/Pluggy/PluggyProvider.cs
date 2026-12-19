using Finance.Infrastructure.OpenFinance;
using Microsoft.Extensions.Options;

namespace Finance.Infrastructure.Pluggy;

/// <summary>
/// Pluggy as Winnie's Open Finance provider (spec 022): translates <see cref="IPluggyClient"/>
/// answers into the port's types and Pluggy's errors into <see cref="OpenFinanceProviderException"/>.
/// </summary>
public sealed class PluggyProvider(IPluggyClient pluggy, IOptions<PluggyOptions> options) : IOpenFinanceProvider
{
    public string ConnectionOrigin => "MeuPluggy";

    public Task<string> CreateConnectTokenAsync(Guid personId, CancellationToken cancellationToken) =>
        Translate(async () => (await pluggy.CreateConnectTokenAsync(personId.ToString(), cancellationToken)).AccessToken);

    public Task<IReadOnlyList<ProviderConnection>> ListConnectionsAsync(CancellationToken cancellationToken) =>
        Translate<IReadOnlyList<ProviderConnection>>(async () =>
            (await pluggy.ListItemsAsync(cancellationToken)).Results.Select(ToConnection).ToArray());

    public Task<ProviderConnection> GetConnectionAsync(string connectionId, CancellationToken cancellationToken) =>
        Translate(async () => ToConnection(await pluggy.GetItemAsync(connectionId, cancellationToken)));

    // Pluggy's /accounts is not paged: its "total" is the number of results.
    public Task<IReadOnlyList<ProviderAccount>> ListAccountsAsync(string connectionId, CancellationToken cancellationToken) =>
        Translate<IReadOnlyList<ProviderAccount>>(async () =>
            (await pluggy.ListAccountsAsync(connectionId, cancellationToken)).Results.Select(x => new ProviderAccount(
                x.Id, x.ItemId, x.Type, x.Subtype, x.Number, x.Name, x.MarketingName, x.Balance, x.CurrencyCode)).ToArray());

    public Task<ProviderTransactionPage> ListTransactionsAsync(string accountId, string? cursor, CancellationToken cancellationToken) =>
        Translate(async () =>
        {
            var page = await pluggy.ListTransactionsAsync(accountId, cursor, cancellationToken);
            return new ProviderTransactionPage(
                page.Results.Select(x => new ProviderTransaction(
                    x.Id, x.AccountId, x.Date, x.Description, x.Amount, x.CurrencyCode, x.Status, x.Type)).ToArray(),
                page.NextCursor);
        });

    /// <summary>
    /// Pluggy keeps the person in <c>clientUserId</c>. Items created outside Winnie have none, and
    /// only the administrator can assign their owner (<see cref="PluggyOptions.LegacyItemOwners"/>).
    /// An explicit link always wins, even an invalid one: the legacy list never overrides it.
    /// </summary>
    private ProviderConnection ToConnection(PluggyItem item)
    {
        var owner = !string.IsNullOrWhiteSpace(item.ClientUserId) ? item.ClientUserId
            : options.Value.LegacyItemOwners.TryGetValue(item.Id, out var legacyOwner) ? legacyOwner.ToString()
            : null;
        return new ProviderConnection(item.Id, item.Connector?.Name, item.Status, item.LastUpdatedAt, owner);
    }

    private static async Task<T> Translate<T>(Func<Task<T>> call)
    {
        try
        {
            return await call();
        }
        catch (PluggyDependencyException exception)
        {
            throw new OpenFinanceProviderException(exception.Message, exception.ProviderStatusCode, exception.Operation, exception);
        }
    }
}
