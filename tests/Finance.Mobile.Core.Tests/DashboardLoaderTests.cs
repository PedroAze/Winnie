using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class DashboardLoaderTests
{
    private static readonly DateTimeOffset Older = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Newer = new(2026, 12, 10, 8, 30, 0, TimeSpan.Zero);

    private static object Account(string name, string type, decimal balance, DateTimeOffset updatedAt,
        string number = "1234", string? marketingName = null, string? id = null) => new
    {
        id = id ?? Guid.NewGuid().ToString(),
        name,
        type,
        number,
        balance,
        currency = "BRL",
        marketingName,
        updatedAt,
    };

    private static object Accounts(params object[] accounts) => new { accounts };

    private static object Connections(params (string Id, string? Institution)[] connections) =>
        connections.Select(x => new { id = x.Id, institution = x.Institution }).ToArray();

    [Fact]
    public async Task WithoutSyncReadsOnlyLocalDataAndSplitsAccountsFromCards()
    {
        var api = new RoutedApi()
            .Answer("local-connections", Connections(("c1", "Banco A")))
            .Answer("connections/c1/accounts", Accounts(
                Account("Conta corrente", "BANK", 150m, Older),
                Account("Cartão", "CREDIT", -80m, Newer)));

        var data = await new DashboardLoader(api.Client).LoadAsync(synchronize: false);

        Assert.DoesNotContain(api.Calls, x => x.Contains("sync") || x.Contains("saved-connections"));
        Assert.Equal(SyncState.Available, data.Snapshot.State);
        Assert.Equal(DashboardLoader.LocalDataLoaded, data.Snapshot.Warning);
        Assert.Equal("Conta corrente", Assert.Single(data.Snapshot.Accounts).Name);
        Assert.Equal("Cartão", Assert.Single(data.Snapshot.Cards).Name);
        Assert.Equal(new MoneySummary("BRL", 150m), Assert.Single(data.Snapshot.Totals));
        Assert.Equal(Newer, data.Snapshot.UpdatedAt);
        Assert.Equal(2, data.FlowSources.Count);
    }

    [Fact]
    public async Task WithSyncImportsFirstAndReportsTheNewTransactions()
    {
        var api = new RoutedApi()
            .Answer("saved-connections", Connections(("c1", "Banco A")))
            .Answer("accounts/sync", new { total = 1 })
            .Answer("connections/c1/accounts", Accounts(Account("Conta", "BANK", 10m, Older, id: "a1")))
            .Answer("accounts/a1/transactions/sync", new { imported = 3, nextPage = (string?)null });

        var data = await new DashboardLoader(api.Client).LoadAsync(synchronize: true);

        Assert.Contains(api.Calls, x => x.EndsWith("transactions/sync"));
        Assert.DoesNotContain(api.Calls, x => x.Contains("local-connections"));
        Assert.Equal(SyncState.Available, data.Snapshot.State);
        Assert.Equal("Sincronização concluída. 3 nova(s) transação(ões).", data.Snapshot.Warning);
    }

    [Fact]
    public async Task AConnectionThatFailsMakesThePanelPartialAndTheOthersStillLoad()
    {
        var api = new RoutedApi()
            .Answer("saved-connections", Connections(("c1", "Banco A"), ("c2", "Banco B")))
            .Answer("accounts/sync", new { total = 0 })
            .Answer("connections/c1/accounts", Accounts())
            .Answer("connections/c2/accounts", Accounts(Account("Conta", "BANK", 10m, Older, id: "a2")))
            .Answer("transactions/sync", new { imported = 0, nextPage = (string?)null });
        // The sync pass reads c1's accounts fine; the dashboard's own read of them fails.
        var reads = 0;
        api.Respond("connections/c1/accounts", () => ++reads == 1
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = System.Net.Http.Json.JsonContent.Create(Accounts()) }
            : new HttpResponseMessage(HttpStatusCode.BadGateway));

        var data = await new DashboardLoader(api.Client).LoadAsync(synchronize: true);

        Assert.Equal(SyncState.Partial, data.Snapshot.State);
        Assert.Equal("1 operação(ões) não puderam ser atualizadas.", data.Snapshot.Warning);
        Assert.Equal("Banco B", Assert.Single(data.Snapshot.Accounts).Institution);
    }

    [Fact]
    public async Task WithoutSyncAFailedConnectionStillSaysLocalDataWasLoaded()
    {
        // Known limitation kept from the old screen: the warning does not mention the failure,
        // only the state (Partial) does.
        var api = new RoutedApi()
            .Answer("local-connections", Connections(("c1", "Banco A"), ("c2", "Banco B")))
            .Fail("connections/c1/accounts", HttpStatusCode.InternalServerError)
            .Answer("connections/c2/accounts", Accounts(Account("Conta", "BANK", 10m, Older)));

        var data = await new DashboardLoader(api.Client).LoadAsync(synchronize: false);

        Assert.Equal(SyncState.Partial, data.Snapshot.State);
        Assert.Equal(DashboardLoader.LocalDataLoaded, data.Snapshot.Warning);
    }

    [Fact]
    public async Task TheSameAccountFromTwoConnectionsIsShownOnceButBothCanFeedTheFlow()
    {
        var api = new RoutedApi()
            .Answer("local-connections", Connections(("c1", "Banco A"), ("c2", "banco a")))
            .Answer("connections/c1/accounts", Accounts(Account("Conta", "BANK", 10m, Older)))
            .Answer("connections/c2/accounts", Accounts(Account("CONTA", "BANK", 10m, Newer)));

        var data = await new DashboardLoader(api.Client).LoadAsync(synchronize: false);

        Assert.Single(data.Snapshot.Accounts);
        Assert.Equal(new MoneySummary("BRL", 10m), Assert.Single(data.Snapshot.Totals));
        Assert.Equal(2, data.FlowSources.Count);
    }

    [Fact]
    public async Task AProviderNameIsReplacedByTheMarketingNameThenByTheAccountName()
    {
        var api = new RoutedApi()
            .Answer("local-connections", Connections(("c1", "Pluggy Bank"), ("c2", null)))
            .Answer("connections/c1/accounts", Accounts(Account("Conta", "BANK", 1m, Older, marketingName: " Banco Real ")))
            .Answer("connections/c2/accounts", Accounts(Account("Poupança", "BANK", 1m, Older, number: "9999")));

        var data = await new DashboardLoader(api.Client).LoadAsync(synchronize: false);

        Assert.Equal(["Banco Real", "Poupança"], data.Snapshot.Accounts.Select(x => x.Institution));
        Assert.Equal("Banco Real", data.FlowSources[0].Institution);
    }

    [Fact]
    public async Task NoAccountsMeansEmptyAndConnectionsWithoutIdAreSkipped()
    {
        var api = new RoutedApi().Answer("local-connections", Connections(("", "Banco A"), ("c1", "Banco B")))
            .Answer("connections/c1/accounts", Accounts());

        var data = await new DashboardLoader(api.Client).LoadAsync(synchronize: false);

        Assert.Equal(SyncState.Empty, data.Snapshot.State);
        Assert.Null(data.Snapshot.UpdatedAt);
        Assert.Empty(data.FlowSources);
        Assert.Single(api.Calls, x => x.Contains("/accounts"));
    }

    [Fact]
    public async Task AnAccountWithoutAValidIdIsShownButCannotFeedTheFlow()
    {
        var api = new RoutedApi()
            .Answer("local-connections", Connections(("c1", "Banco A")))
            .Answer("connections/c1/accounts", Accounts(Account("Conta", "BANK", 1m, Older, id: "nao-e-guid")));

        var data = await new DashboardLoader(api.Client).LoadAsync(synchronize: false);

        Assert.Single(data.Snapshot.Accounts);
        Assert.Empty(data.FlowSources);
    }

    [Fact]
    public async Task FailingToListTheConnectionsIsLeftToTheScreen()
    {
        var api = new RoutedApi().Fail("local-connections", HttpStatusCode.ServiceUnavailable);

        await Assert.ThrowsAsync<ApiFailure>(() => new DashboardLoader(api.Client).LoadAsync(synchronize: false));
    }
}
