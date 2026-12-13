using System.Net;
using System.Text.Json;
using Finance.App.Ui.History;
using Finance.App.Ui.Pages;
using Finance.Mobile.Core.Presentation;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.App.Ui.Tests;

public class HistoryTests : BunitContext
{
    private readonly FakeApi api;
    private readonly Dictionary<string, Func<HttpRequestMessage, Task<HttpResponseMessage>>> answers = [];
    private readonly List<string> bodies = [];

    public HistoryTests()
    {
        api = FakeApi.AddTo(this);
        api.SignIn();
        api.Respond = async request =>
        {
            bodies.Add(request.Content is null ? "" : await request.Content.ReadAsStringAsync());
            var path = request.RequestUri!.AbsolutePath;
            var answer = answers.Where(x => path.EndsWith(x.Key)).Select(x => x.Value).FirstOrDefault();
            return await (answer?.Invoke(request) ?? FakeApi.Status(HttpStatusCode.NotFound));
        };
        answers["filter-options"] = _ => FakeApi.Json(new
        {
            institutions = new[] { new { id = "i1", name = "Banco A" } },
            accounts = new[] { new { id = "a1", name = "Conta corrente" } },
            categories = new[] { "food" },
        });
        answers["history/transactions"] = _ => FakeApi.Json(Page(hasNext: true, Transaction("t1", "MERCADO X", -42.1m), Transaction("t2", "SALARIO", 1000m, HistoryItem.BetweenAccounts)));
    }

    private static object Transaction(string id, string description, decimal signedAmount, string? internalType = null) => new
    {
        id,
        date = new DateTimeOffset(2026, 12, 10, 15, 0, 0, TimeSpan.Zero),
        description,
        personalDescription = (string?)null,
        signedAmount,
        currency = "BRL",
        category = "food",
        review = "pending",
        needsReconciliation = false,
        internalMovementType = internalType,
        account = new { name = "Conta corrente" },
        institution = new { name = "Banco A" },
    };

    private static object Page(bool hasNext, params object[] transactions) => new
    {
        total = transactions.Length,
        page = 1,
        hasPreviousPage = false,
        hasNextPage = hasNext,
        appliedFilters = new { startDate = "2026-11-13", endDate = "2026-12-13" },
        transactions,
    };

    private HistoryState State => Services.GetRequiredService<HistoryState>();

    private string CurrentPath => new Uri(Services.GetRequiredService<NavigationManager>().Uri).AbsolutePath;

    private IRenderedComponent<HistoryScreen> RenderLoaded()
    {
        var screen = Render<HistoryScreen>();
        screen.WaitForAssertion(() => Assert.NotEmpty(screen.FindAll("button.transaction")));
        return screen;
    }

    private string LastQuery => api.Paths.Last(x => x.Contains("history/transactions"));

    [Fact]
    public void ListsTheTransactionsWithTheSummary()
    {
        var screen = RenderLoaded();

        Assert.Contains("2 resultado(s) · página 1", screen.Find("p.summary").TextContent);
        Assert.Contains("10/12/2026 · MERCADO X", screen.Markup);
        Assert.Contains("-42,10 BRL", screen.Markup);
        Assert.Contains("↔ Entre suas contas (fora dos totais)", screen.Markup);
        Assert.Equal("Alimentação", screen.Find("#category option[value='food']").TextContent);
    }

    [Fact]
    public void AppliedFiltersGoToTheQueryAndStartAtPageOne()
    {
        var screen = RenderLoaded();
        screen.Find("#search").Change("mercado");
        screen.Find("#institution").Change("i1");
        screen.Find("#direction").Change(nameof(HistoryDirection.Outflows));

        screen.Find("form").Submit();

        screen.WaitForAssertion(() => Assert.Equal(
            "/api/assistant/open-finance/history/transactions?page=1&search=mercado&institutionId=i1&direction=outflow", LastQuery));
    }

    [Fact]
    public void ClearingTheFiltersAsksForTheDefaults()
    {
        State.Filter = new HistoryFilter(Search: "mercado");
        var screen = RenderLoaded();

        screen.Find("button.clear").Click();

        screen.WaitForAssertion(() => Assert.EndsWith("transactions?page=1", LastQuery));
        Assert.Equal("", screen.Find("#search").GetAttribute("value") ?? "");
    }

    [Fact]
    public void NextPageAsksForPageTwo()
    {
        var screen = RenderLoaded();

        screen.Find("button.next").Click();

        screen.WaitForAssertion(() => Assert.EndsWith("transactions?page=2", LastQuery));
    }

    [Fact]
    public void OpeningATransactionAndComingBackKeepsTheFilter()
    {
        State.Filter = new HistoryFilter(Search: "mercado");
        var screen = RenderLoaded();

        screen.FindAll("button.transaction")[0].Click();

        Assert.Equal(Routes.TransactionDetail, CurrentPath);
        Assert.Equal("t1", State.Selected!.Id);
        RenderLoaded();
        Assert.EndsWith("transactions?page=1&search=mercado", LastQuery);
    }

    [Fact]
    public void TheCategoryAnalysisOpensFromTheHistory()
    {
        var screen = RenderLoaded();

        screen.Find("button.analysis").Click();

        Assert.Equal(Routes.CategoryAnalysis, CurrentPath);
    }

    [Fact]
    public void TheSuggestionCountStaysAfterTheListReloads()
    {
        answers["categories/suggest"] = _ => FakeApi.Json(new { classified = 3, withoutSuggestion = 0 });
        var screen = RenderLoaded();

        screen.Find("button.suggest").Click();

        screen.WaitForAssertion(() => Assert.StartsWith("3 sugestão(ões) criada(s).", screen.Find("p.status").TextContent));
        Assert.Equal(2, api.Paths.Count(x => x.EndsWith("filter-options")));
    }

    [Fact]
    public void WithTheApiOutOfReachItSaysSoInItsOwnWords()
    {
        answers["filter-options"] = _ => throw new HttpRequestException("offline");

        var screen = Render<HistoryScreen>();

        screen.WaitForAssertion(() => Assert.Equal(HistoryService.OptionsOffline, screen.Find("p.status").TextContent));
        Assert.Equal("alert", screen.Find("p.status").GetAttribute("role"));
    }

    [Fact]
    public void AnEmptyResultSuggestsChangingTheFilters()
    {
        answers["history/transactions"] = _ => FakeApi.Json(Page(hasNext: false));

        var screen = Render<HistoryScreen>();

        screen.WaitForAssertion(() => Assert.Contains(HistoryService.EmptyPage, screen.Markup));
        Assert.Empty(screen.FindAll("button.next"));
    }

    [Fact]
    public void HiddenValuesHideTheAmounts()
    {
        api.Display.HideValues = true;

        var screen = RenderLoaded();

        Assert.DoesNotContain("42,10", screen.Markup);
    }

    private IRenderedComponent<TransactionDetailScreen> RenderDetail(string? internalType = null)
    {
        State.Selected = new HistoryItem("t1", new DateTimeOffset(2026, 12, 10, 15, 0, 0, TimeSpan.Zero), "PIX ENVIADO", null,
            -42.1m, "BRL", "Conta corrente", "Banco A", "food", "pending", false, internalType);
        return Render<TransactionDetailScreen>();
    }

    [Fact]
    public void BackGoesBackInTheWebViewHistoryLikeThePhoneKey()
    {
        var back = JSInterop.SetupVoid("history.back");
        var screen = RenderDetail();

        screen.Find("button.back").Click();

        back.VerifyInvoke("history.back");
    }

    [Fact]
    public void TheDetailWithoutATransactionSaysItIsInvalid()
    {
        var screen = Render<TransactionDetailScreen>();

        Assert.Contains("Movimentação inválida.", screen.Markup);
        Assert.Empty(screen.FindAll("form"));
    }

    [Fact]
    public void TheDetailStartsFromTheTransactionChoices()
    {
        var screen = RenderDetail();

        Assert.Contains("PIX ENVIADO", screen.Markup);
        Assert.Equal("food", screen.Find("#category").GetAttribute("value"));
        Assert.Equal("pending", screen.Find("#review").GetAttribute("value"));
        Assert.Empty(screen.FindAll("button.undo"));
    }

    [Fact]
    public void SavingSendsTheReview()
    {
        answers["t1/review"] = _ => FakeApi.Json(new { });
        var screen = RenderDetail();
        screen.Find("#category").Change("");
        screen.Find("#personal-description").Input("  Aluguel ");
        screen.Find("#reconciliation").Change("yes");

        screen.Find("form").Submit();

        screen.WaitForAssertion(() => Assert.Equal(TransactionReviewService.Saved, screen.Find("p.status").TextContent));
        using var body = JsonDocument.Parse(bodies.Last());
        Assert.Equal(JsonValueKind.Null, body.RootElement.GetProperty("category").ValueKind);
        Assert.Equal("Aluguel", body.RootElement.GetProperty("personalDescription").GetString());
        Assert.Equal("pending", body.RootElement.GetProperty("review").GetString());
        Assert.True(body.RootElement.GetProperty("needsReconciliation").GetBoolean());
    }

    [Fact]
    public void AFailedSaveShowsTheErrorAndKeepsTheForm()
    {
        answers["t1/review"] = _ => throw new HttpRequestException("offline");
        var screen = RenderDetail();

        screen.Find("form").Submit();

        screen.WaitForAssertion(() => Assert.Equal("alert", screen.Find("p.status").GetAttribute("role")));
        Assert.Single(screen.FindAll("form"));
    }

    [Fact]
    public void UndoingAnInternalMovementPutsItBackInTheTotals()
    {
        answers["t1/internal-movement"] = _ => FakeApi.Json(new { pairs = 0, undone = 1 });
        var screen = RenderDetail(HistoryItem.Investment);

        screen.Find("button.undo").Click();

        screen.WaitForAssertion(() => Assert.Equal(TransactionReviewService.BackInTotals, screen.Find("p.status").TextContent));
        Assert.Empty(screen.FindAll("button.undo"));
        Assert.EndsWith("/t1/internal-movement", api.Paths.Last());
    }
}
