using System.Net;
using Finance.App.Ui.Pages;
using Finance.Mobile.Core.Presentation;

namespace Finance.App.Ui.Tests;

public class DashboardTests : BunitContext
{
    private static readonly Guid CardId = Guid.NewGuid();
    private readonly FakeApi api;
    private readonly Dictionary<string, Func<Task<HttpResponseMessage>>> answers = [];

    public DashboardTests()
    {
        api = FakeApi.AddTo(this);
        api.SignIn();
        api.Respond = request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            var answer = answers.Where(x => path.EndsWith(x.Key)).Select(x => x.Value).FirstOrDefault();
            return answer?.Invoke() ?? FakeApi.Status(HttpStatusCode.NotFound);
        };
        answers["local-connections"] = () => FakeApi.Json(new[] { new { id = "c1", institution = "Banco A" } });
        answers["connections/c1/accounts"] = () => FakeApi.Json(new
        {
            accounts = new object[]
            {
                Account(Guid.NewGuid(), "Conta corrente", "BANK", 1234.5m, "00012345"),
                Account(CardId, "Cartão", "CREDIT", -300m, "9876"),
            },
        });
        answers["monthly-summary"] = () => FakeApi.Json(new
        {
            currency = "BRL",
            summary = new[] { new { month = "2026-11", inflows = 500m, outflows = 200m } },
        });
    }

    private static object Account(Guid id, string name, string type, decimal balance, string number) => new
    {
        id = id.ToString(),
        name,
        type,
        number,
        balance,
        currency = "BRL",
        marketingName = (string?)null,
        updatedAt = new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.Zero),
    };

    private string Status(IRenderedComponent<Home> page) => page.Find("p.status").TextContent;

    [Fact]
    public void WhileLoadingItSaysSoAndShowsNoData()
    {
        var pending = new TaskCompletionSource<HttpResponseMessage>();
        answers["local-connections"] = () => pending.Task;

        var page = Render<Home>();

        Assert.Equal("Carregando dados...", Status(page));
        Assert.Empty(page.FindAll("section.card"));
        Assert.True(page.Find("button.primary-button").HasAttribute("disabled"));
    }

    [Fact]
    public void WithDataItShowsTotalsAccountsCardsAndTheMonthlyFlow()
    {
        var page = Render<Home>();

        page.WaitForAssertion(() => Assert.Contains("Tudo atualizado", page.Markup));
        Assert.Contains("1.234,50 BRL", page.Find("p.total").TextContent);
        Assert.Contains("Banco A · Conta corrente", page.Markup);
        Assert.Contains("•••• 2345", page.Markup);
        Assert.Contains("Banco A · Cartão", page.Markup);
        Assert.Contains("nov.", page.Markup);
        Assert.Contains("300,00 BRL", page.Markup);
        Assert.Equal(DashboardLoader.LocalDataLoaded, Status(page));
        Assert.DoesNotContain("PENDÊNCIAS", page.Markup);
    }

    [Fact]
    public void AFailedRefreshKeepsTheDataAndMarksItStale()
    {
        var page = Render<Home>();
        page.WaitForAssertion(() => Assert.Contains("Tudo atualizado", page.Markup));
        answers["saved-connections"] = () => throw new HttpRequestException("offline");

        page.Find("button.primary-button").Click();

        page.WaitForAssertion(() => Assert.Contains("Dados desatualizados", page.Markup));
        Assert.EndsWith("Os dados anteriores continuam disponíveis.", Status(page));
        Assert.Equal("alert", page.Find("p.status").GetAttribute("role"));
        Assert.Contains("Banco A · Conta corrente", page.Markup);
    }

    [Fact]
    public void AFailureWithNothingLoadedDoesNotPromisePreviousData()
    {
        answers["local-connections"] = () => FakeApi.Status(HttpStatusCode.InternalServerError);

        var page = Render<Home>();

        page.WaitForAssertion(() => Assert.Equal("alert", page.Find("p.status").GetAttribute("role")));
        Assert.DoesNotContain("dados anteriores", Status(page));
        Assert.Empty(page.FindAll("section.card"));
    }

    [Fact]
    public void HiddenValuesShowNoAmountAnywhereUntilShownAgain()
    {
        api.Display.HideValues = true;

        var page = Render<Home>();

        page.WaitForAssertion(() => Assert.Contains("Tudo atualizado", page.Markup));
        Assert.All(page.FindAll(".money"), x => Assert.DoesNotContain("BRL", x.TextContent));
        Assert.DoesNotContain("1.234,50", page.Markup);

        page.Find("button.toggle").Click();

        Assert.Contains("1.234,50 BRL", page.Markup);
        Assert.False(api.Display.HideValues);
    }

    [Fact]
    public void ChoosingACardShowsItsFlowWithCardLabels()
    {
        var page = Render<Home>();
        page.WaitForAssertion(() => Assert.Contains("Entradas", page.Markup));
        var cardOption = page.FindAll("#flow-source option").Single(x => x.TextContent == "Banco A · Cartão");

        page.Find("#flow-source").Change(cardOption.GetAttribute("value"));

        page.WaitForAssertion(() => Assert.Contains("Compras e cobranças", page.Markup));
        Assert.Contains("Fonte: Banco A · Cartão.", page.Markup);
        Assert.EndsWith($"accountId={CardId}", api.Paths.Last());
    }

    [Fact]
    public void APartialLoadSaysSo()
    {
        answers["local-connections"] = () => FakeApi.Json(new[]
        {
            new { id = "c1", institution = "Banco A" },
            new { id = "c2", institution = "Banco B" },
        });
        answers["connections/c2/accounts"] = () => FakeApi.Status(HttpStatusCode.BadGateway);

        var page = Render<Home>();

        page.WaitForAssertion(() => Assert.Contains("Atualização parcial", page.Markup));
    }

    [Fact]
    public void WithoutAccountsItAsksToConnectABank()
    {
        answers["connections/c1/accounts"] = () => FakeApi.Json(new { accounts = Array.Empty<object>() });

        var page = Render<Home>();

        page.WaitForAssertion(() => Assert.Contains("Conecte um banco para começar", page.Markup));
        Assert.Equal(2, page.FindAll("p.muted").Count(x => x.TextContent == "Nenhum item sincronizado."));
    }

    [Fact]
    public void ASavedBankConnectionReloadsAndSaysSo()
    {
        api.Connector.Connected = true;
        var page = Render<Home>();
        page.WaitForAssertion(() => Assert.NotEmpty(page.FindAll("section.card")));
        var before = api.Paths.Count(x => x.EndsWith("local-connections"));

        page.Find("button.connect").Click();

        page.WaitForAssertion(() => Assert.Equal(BankConnectionService.Saved, Status(page)));
        Assert.Equal(1, api.Connector.Opened);
        Assert.Equal(before + 1, api.Paths.Count(x => x.EndsWith("local-connections")));
        Assert.DoesNotContain(api.Paths, x => x.Contains("sync"));
    }

    [Fact]
    public void ClosingTheWidgetWithoutConnectingChangesNothing()
    {
        var page = Render<Home>();
        page.WaitForAssertion(() => Assert.NotEmpty(page.FindAll("section.card")));
        var calls = api.Paths.Count;

        page.Find("button.connect").Click();

        Assert.Equal(1, api.Connector.Opened);
        Assert.Equal(calls, api.Paths.Count);
        Assert.NotEqual(BankConnectionService.Saved, page.FindAll("p.status").SingleOrDefault()?.TextContent);
    }

    [Fact]
    public void AFailedReloadAfterConnectingShowsTheFailureNotSuccess()
    {
        api.Connector.Connected = true;
        var page = Render<Home>();
        page.WaitForAssertion(() => Assert.NotEmpty(page.FindAll("section.card")));
        answers["local-connections"] = () => throw new HttpRequestException("offline");

        page.Find("button.connect").Click();

        page.WaitForAssertion(() => Assert.Equal("alert", page.Find("p.status").GetAttribute("role")));
        Assert.NotEqual(BankConnectionService.Saved, Status(page));
    }
}
