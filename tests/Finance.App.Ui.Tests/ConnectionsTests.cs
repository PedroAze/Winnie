using System.Net;
using Finance.App.Ui.Connections;
using Finance.App.Ui.Pages;
using Finance.Mobile.Core.Presentation;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.App.Ui.Tests;

public class ConnectionsTests : BunitContext
{
    private readonly FakeApi api;
    private readonly List<object> connections =
    [
        new { id = "c1", institution = "Banco Teste", status = "UPDATED" },
        new { id = "c2", institution = "Pluggy", status = "LOGIN_ERROR" },
    ];
    private readonly List<object> accounts =
    [
        new { id = "a1", name = "Conta corrente", marketingName = "Banco Dois", balance = 1234.5m, currency = "BRL" },
    ];
    private bool hasNextPage = true;

    public ConnectionsTests()
    {
        api = FakeApi.AddTo(this);
        api.SignIn();
        api.Respond = request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (request.Method == HttpMethod.Delete) return FakeApi.Status(HttpStatusCode.NoContent);
            if (path.EndsWith("saved-connections")) return FakeApi.Json(connections.ToArray());
            if (path.EndsWith("accounts/sync")) return FakeApi.Json(new { });
            if (path.EndsWith("/accounts")) return FakeApi.Json(new { accounts = accounts.ToArray() });
            if (path.EndsWith("transactions/sync")) return FakeApi.Json(new { imported = 3 });
            if (path.EndsWith("/transactions"))
            {
                var page = int.Parse(request.RequestUri.Query.Split('=')[1]);
                return FakeApi.Json(new
                {
                    total = 21,
                    hasPreviousPage = page > 1,
                    hasNextPage = hasNextPage && page == 1,
                    transactions = new[]
                    {
                        new { date = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero), description = "Mercado", amount = -50.25m, currency = "BRL", review = "pending" },
                    },
                });
            }
            return FakeApi.Status(HttpStatusCode.NotFound);
        };
    }

    private ConnectionsState State => Services.GetRequiredService<ConnectionsState>();

    private string CurrentPath => new Uri(Services.GetRequiredService<NavigationManager>().Uri).AbsolutePath;

    private static string? Status<T>(IRenderedComponent<T> screen) where T : IComponent =>
        screen.FindAll("p.status").SingleOrDefault()?.TextContent;

    private IRenderedComponent<ConnectedAccountsScreen> RenderAccounts()
    {
        State.Connection = new ConnectionSummary("c1", "Banco Teste", "UPDATED");
        var screen = Render<ConnectedAccountsScreen>();
        screen.WaitForAssertion(() => Assert.NotEmpty(screen.FindAll("button.account")));
        return screen;
    }

    private IRenderedComponent<ImportedTransactionsScreen> RenderTransactions()
    {
        State.Account = new ConnectedAccount("a1", "Conta corrente", 10m, "BRL");
        var screen = Render<ImportedTransactionsScreen>();
        screen.WaitForAssertion(() => Assert.NotEmpty(screen.FindAll(".imported li")));
        return screen;
    }

    [Fact]
    public void ListsTheConnectionsWithReadableStatusAndAGenericNameReplaced()
    {
        var screen = Render<ConnectionsScreen>();

        screen.WaitForAssertion(() => Assert.Equal(2, screen.FindAll("button.connection").Count));
        Assert.Equal(["Banco Teste", "Banco Dois"], screen.FindAll("button.connection .name").Select(x => x.TextContent));
        Assert.Equal(["Conectada e atualizada", "Precisa de atenção"], screen.FindAll("button.connection .detail").Select(x => x.TextContent));
        Assert.Equal("2 conexão(ões) cadastrada(s).", Status(screen));
    }

    [Fact]
    public void WithoutConnectionsItPointsToConnectingABank()
    {
        connections.Clear();

        var screen = Render<ConnectionsScreen>();

        screen.WaitForAssertion(() => Assert.Contains(ConnectionsService.NoConnections, screen.Markup));
        Assert.Equal("Nenhuma conexão encontrada.", Status(screen));
    }

    [Fact]
    public void ALoadFailureShowsAsAnError()
    {
        api.Respond = _ => throw new HttpRequestException("offline");

        var screen = Render<ConnectionsScreen>();

        screen.WaitForAssertion(() => Assert.Equal(FailureMessage.Offline, Status(screen)));
        Assert.Equal("alert", screen.Find("p.status").GetAttribute("role"));
    }

    [Fact]
    public void TappingAConnectionOpensItsAccounts()
    {
        var screen = Render<ConnectionsScreen>();
        screen.WaitForAssertion(() => Assert.NotEmpty(screen.FindAll("button.connection")));

        screen.FindAll("button.connection")[1].Click();

        Assert.Equal("c2", State.Connection?.Id);
        Assert.Equal(Routes.ConnectionAccounts, CurrentPath);
    }

    [Fact]
    public void TheRemovalNoticeShowsOnceAfterTheListLoads()
    {
        State.Notice = ConnectionsService.Removed;

        var screen = Render<ConnectionsScreen>();

        screen.WaitForAssertion(() => Assert.Equal(ConnectionsService.Removed, Status(screen)));
        Assert.Null(State.Notice);
    }

    [Fact]
    public void ListsTheAccountsAndRespectsHiddenValues()
    {
        var screen = RenderAccounts();

        Assert.Equal("Banco Teste", screen.Find("h1").TextContent);
        Assert.Equal("1 conta(s) encontrada(s).", Status(screen));
        Assert.Equal("Conta corrente", screen.Find("button.account .name").TextContent);
        Assert.Contains("1.234,50", screen.Find("button.account .detail").TextContent);

        api.Display.HideValues = true;
        var hidden = RenderAccounts();
        Assert.DoesNotContain("1.234,50", hidden.Find("button.account .detail").TextContent);
    }

    [Fact]
    public void WithoutAccountsItSuggestsSyncing()
    {
        accounts.Clear();
        State.Connection = new ConnectionSummary("c1", "Banco Teste", "UPDATED");

        var screen = Render<ConnectedAccountsScreen>();

        screen.WaitForAssertion(() => Assert.Contains(ConnectionsService.NoAccounts, screen.Markup));
    }

    [Fact]
    public void SyncingPostsAndReloadsTheAccounts()
    {
        var screen = RenderAccounts();

        screen.Find("button.primary-button").Click();

        screen.WaitForAssertion(() => Assert.Contains(api.Paths, x => x.EndsWith("connections/c1/accounts/sync")));
        screen.WaitForAssertion(() => Assert.Equal("1 conta(s) encontrada(s).", Status(screen)));
    }

    [Fact]
    public void RemovingAsksFirstWithTheWarningAndCancelSendsNothing()
    {
        var screen = RenderAccounts();

        screen.Find("button.remove").Click();
        Assert.Contains(ConnectionsService.RemovalWarning("Banco Teste"), screen.Markup);
        screen.Find("button.cancel").Click();

        Assert.Empty(screen.FindAll(".confirmation"));
        Assert.DoesNotContain(api.Paths, x => x.EndsWith("connections/c1"));
    }

    [Fact]
    public void ConfirmingRemovesAndGoesBackToTheListWithANotice()
    {
        var back = JSInterop.SetupVoid("history.back");
        var screen = RenderAccounts();

        screen.Find("button.remove").Click();
        screen.Find("button.confirm").Click();

        screen.WaitForAssertion(() => back.VerifyInvoke("history.back"));
        Assert.Contains(api.Paths, x => x.EndsWith("connections/c1"));
        Assert.Equal(ConnectionsService.Removed, State.Notice);
        Assert.Null(State.Connection);
    }

    [Fact]
    public void AFailedRemovalSaysSoAndStays()
    {
        var back = JSInterop.SetupVoid("history.back");
        var respond = api.Respond;
        api.Respond = request => request.Method == HttpMethod.Delete ? FakeApi.Status(HttpStatusCode.NotFound) : respond(request);
        var screen = RenderAccounts();

        screen.Find("button.remove").Click();
        screen.Find("button.confirm").Click();

        screen.WaitForAssertion(() => Assert.Equal("alert", screen.Find("p.status").GetAttribute("role")));
        Assert.Empty(back.Invocations);
        Assert.Null(State.Notice);
    }

    [Fact]
    public void OpenedWithoutAConnectionItSaysSoAndCallsNothing()
    {
        var screen = Render<ConnectedAccountsScreen>();

        Assert.Contains("Conexão inválida.", screen.Markup);
        Assert.Empty(api.Paths);
    }

    [Fact]
    public void TappingAnAccountOpensItsTransactions()
    {
        var screen = RenderAccounts();

        screen.Find("button.account").Click();

        Assert.Equal("a1", State.Account?.Id);
        Assert.Equal(Routes.ImportedTransactions, CurrentPath);
    }

    [Fact]
    public void ListsTheTransactionsWithReviewAndPages()
    {
        var screen = RenderTransactions();

        Assert.Equal("21 transação(ões) importada(s) · página 1", Status(screen));
        Assert.Contains("01/12/2026 · Mercado", screen.Find(".imported .name").TextContent);
        Assert.Contains("Revisão: Pendente", screen.Find(".imported .detail").TextContent);
        Assert.Empty(screen.FindAll("button.previous"));

        screen.Find("button.next").Click();

        screen.WaitForAssertion(() => Assert.Equal("21 transação(ões) importada(s) · página 2", Status(screen)));
        Assert.Contains(api.Paths, x => x.EndsWith("accounts/a1/transactions?page=2"));
        Assert.NotEmpty(screen.FindAll("button.previous"));
        Assert.Empty(screen.FindAll("button.next"));
    }

    [Fact]
    public void SyncingTransactionsShowsTheResultAboveTheFirstPage()
    {
        hasNextPage = false;
        var screen = RenderTransactions();

        screen.Find("button.primary-button").Click();

        screen.WaitForAssertion(() => Assert.Equal(
            "Sincronização concluída. Novas: 3.\n21 transação(ões) importada(s) · página 1", Status(screen)));
    }

    [Fact]
    public void TheDashboardOpensTheConnections()
    {
        api.Respond = _ => FakeApi.Status(HttpStatusCode.NotFound);
        var home = Render<Home>();

        home.Find("button.connections").Click();

        Assert.Equal(Routes.Connections, CurrentPath);
    }
}
