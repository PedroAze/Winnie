using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class ConnectionsTests
{
    private static object Account(string id = "a1", string? name = "Conta", string? marketingName = null) => new
    {
        id,
        name,
        marketingName,
        balance = 10.5m,
        currency = "BRL",
    };

    [Fact]
    public async Task ConnectionsComeWithReadableStatus()
    {
        var api = new RoutedApi().Answer("saved-connections", new object[]
        {
            new { id = "c1", institution = "Banco A", status = "UPDATED" },
            new { id = "c2", institution = "Banco B", status = "LOGIN_ERROR" },
        });

        var list = await new ConnectionsService(api.Client).LoadConnectionsAsync();

        Assert.Equal(["Conectada e atualizada", "Precisa de atenção"], list.Connections.Select(x => x.StatusText));
        Assert.Equal("2 conexão(ões) cadastrada(s).", list.Summary);
        Assert.DoesNotContain(api.Calls, x => x.Contains("/accounts"));
    }

    [Theory]
    [InlineData(" Banco Real ", "Conta", "Banco Real")]
    [InlineData(null, "Poupança Fácil", "Poupança Fácil")]
    [InlineData("Pluggy", null, DashboardLoader.UnnamedInstitution)]
    public async Task AGenericInstitutionIsNamedFromItsFirstAccount(string? marketingName, string? accountName, string expected)
    {
        var api = new RoutedApi()
            .Answer("saved-connections", new object[] { new { id = "c1", institution = "Pluggy", status = "UPDATED" } })
            .Answer("connections/c1/accounts", new { accounts = new[] { Account(name: accountName, marketingName: marketingName) } });

        var list = await new ConnectionsService(api.Client).LoadConnectionsAsync();

        Assert.Equal(expected, list.Connections.Single().Institution);
        Assert.False(list.PartiallyIdentified);
    }

    [Fact]
    public async Task FailingToNameAnInstitutionStillListsIt()
    {
        var api = new RoutedApi()
            .Answer("saved-connections", new object[] { new { id = "c1", institution = (string?)null, status = "UPDATED" } })
            .Fail("connections/c1/accounts", HttpStatusCode.BadGateway);

        var list = await new ConnectionsService(api.Client).LoadConnectionsAsync();

        Assert.Equal(DashboardLoader.UnnamedInstitution, list.Connections.Single().Institution);
        Assert.True(list.PartiallyIdentified);
        Assert.Equal(ConnectionsService.PartiallyIdentifiedText, list.Summary);
    }

    [Fact]
    public async Task NoConnectionsSaysSo()
    {
        var api = new RoutedApi().Answer("saved-connections", Array.Empty<object>());

        var list = await new ConnectionsService(api.Client).LoadConnectionsAsync();

        Assert.Equal("Nenhuma conexão encontrada.", list.Summary);
    }

    [Fact]
    public async Task AccountsWithoutIdAreSkipped()
    {
        var api = new RoutedApi().Answer("connections/c1/accounts", new { accounts = new[] { Account("a1"), Account(""), Account("a2", name: null) } });

        var accounts = await new ConnectionsService(api.Client).LoadAccountsAsync("c1");

        Assert.Equal(["a1", "a2"], accounts.Select(x => x.Id));
        Assert.Equal(new ConnectedAccount("a2", "Conta", 10.5m, "BRL"), accounts[1]);
    }

    [Fact]
    public async Task TransactionsKeepTheBankSignAndReviewLabel()
    {
        var api = new RoutedApi().Answer("accounts/a1/transactions", new
        {
            total = 31,
            hasPreviousPage = true,
            hasNextPage = false,
            transactions = new[]
            {
                new { date = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero), description = (string?)null, amount = 80m, currency = "BRL", review = (string?)"reviewed" },
            },
        });

        var page = await new ConnectionsService(api.Client).LoadTransactionsAsync("a1", 2);

        Assert.EndsWith("transactions?page=2", api.Calls.Single());
        Assert.Equal("31 transação(ões) importada(s) · página 2", page.Summary);
        Assert.Equal("Sem descrição", page.Items[0].Description);
        Assert.Equal(80m, page.Items[0].Amount);
        Assert.Equal(AssistantLabels.Review("reviewed"), page.Items[0].ReviewText);
    }

    [Fact]
    public async Task ActionsUseTheRightMethods()
    {
        var api = new RoutedApi()
            .Answer("c1/accounts/sync", new { total = 2 })
            .Respond("connections/c1", () => new HttpResponseMessage(HttpStatusCode.NoContent))
            .Answer("a1/transactions/sync", new { imported = 4, nextPage = (string?)null });
        var service = new ConnectionsService(api.Client);

        await service.SyncAccountsAsync("c1");
        await service.RemoveConnectionAsync("c1");
        var message = await service.SyncTransactionsAsync("a1");

        Assert.Equal([HttpMethod.Post, HttpMethod.Delete, HttpMethod.Post], api.Methods);
        Assert.Equal("Sincronização concluída. Novas: 4.", message);
    }

    [Fact]
    public async Task ListingFailuresAreLeftToTheScreen()
    {
        var api = new RoutedApi().Fail("saved-connections", HttpStatusCode.ServiceUnavailable);

        await Assert.ThrowsAsync<ApiFailure>(() => new ConnectionsService(api.Client).LoadConnectionsAsync());
    }

    [Fact]
    public void TheRemovalWarningSaysTheBankConsentStays()
    {
        Assert.Contains("A autorização no banco não será revogada", ConnectionsService.RemovalWarning("Banco A"));
    }
}
