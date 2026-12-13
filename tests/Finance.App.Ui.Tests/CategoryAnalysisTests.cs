using System.Globalization;
using System.Net;
using Finance.App.Ui.Pages;
using Finance.Mobile.Core.Presentation;

namespace Finance.App.Ui.Tests;

public class CategoryAnalysisTests : BunitContext
{
    private readonly FakeApi api;
    private readonly Dictionary<string, Func<Task<HttpResponseMessage>>> answers = [];

    public CategoryAnalysisTests()
    {
        api = FakeApi.AddTo(this);
        api.SignIn();
        api.Respond = request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            var answer = answers.Where(x => path.EndsWith(x.Key)).Select(x => x.Value).FirstOrDefault();
            return answer?.Invoke() ?? FakeApi.Status(HttpStatusCode.NotFound);
        };
        answers["filter-options"] = () => FakeApi.Json(new
        {
            institutions = Array.Empty<object>(),
            accounts = new object[]
            {
                new { id = "a1", name = "Conta corrente", type = "BANK" },
                new { id = "c1", name = "Cartão Gold", type = "CREDIT" },
            },
            categories = Array.Empty<string>(),
        });
        answers["category-summary"] = () => FakeApi.Json(new
        {
            currency = "BRL",
            categories = new object[]
            {
                new { category = "food", amount = 750m, percentage = 75m },
                new { category = (string?)null, amount = 250m, percentage = 25m },
            },
        });
    }

    private string LastQuery => api.Paths.Last(x => x.Contains("category-summary"));

    private string Status(IRenderedComponent<CategoryAnalysisScreen> screen) => screen.Find("p.status").TextContent;

    private IRenderedComponent<CategoryAnalysisScreen> RenderLoaded()
    {
        var screen = Render<CategoryAnalysisScreen>();
        screen.WaitForAssertion(() => Assert.Contains("no período selecionado", Status(screen)));
        return screen;
    }

    private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Fact]
    public void StartsWithBankAccountSpendingByCategory()
    {
        var screen = RenderLoaded();

        Assert.Equal("Despesas das contas no período selecionado.", Status(screen));
        Assert.EndsWith("category-summary?source=accounts", LastQuery);
        Assert.Contains("Alimentação", screen.Markup);
        Assert.Contains("750,00 BRL", screen.Markup);
        Assert.Contains("75,00%", screen.Markup);
        Assert.Contains(AssistantLabels.Uncategorized, screen.Markup);
        Assert.Equal("true", screen.Find("button.accounts").GetAttribute("aria-pressed"));
        Assert.Contains("últimos 30 dias", screen.Find("p.period").TextContent);
    }

    [Fact]
    public void CardsReloadAtOnceAndOfferOnlyCards()
    {
        var screen = RenderLoaded();

        screen.Find("button.cards").Click();

        screen.WaitForAssertion(() => Assert.Equal("Gastos dos cartões no período selecionado.", Status(screen)));
        Assert.EndsWith("source=cards", LastQuery);
        Assert.Equal("Cartão", screen.Find("label[for=account]").TextContent);
        Assert.Equal(["", "c1"], screen.FindAll("#account option").Select(x => x.GetAttribute("value")));
    }

    [Fact]
    public void ThisMonthAsksFromTheFirstDayToToday()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var screen = RenderLoaded();

        screen.Find("button.this-month").Click();

        screen.WaitForAssertion(() => Assert.EndsWith(
            $"source=accounts&startDate={Iso(new DateOnly(today.Year, today.Month, 1))}&endDate={Iso(today)}", LastQuery));
    }

    [Fact]
    public void AnInvertedPeriodIsRefusedWithoutAskingTheApi()
    {
        var screen = RenderLoaded();
        var calls = api.Paths.Count;
        screen.Find("#end").Change("2026-11-01");

        screen.Find("#start").Change("2026-11-30");

        screen.WaitForAssertion(() => Assert.Equal(CategoryAnalysisFilter.InvalidPeriod, Status(screen)));
        Assert.Equal("alert", screen.Find("p.status").GetAttribute("role"));
        Assert.Equal(calls + 1, api.Paths.Count);
        Assert.DoesNotContain("Alimentação", screen.Markup);
    }

    [Fact]
    public void TheAccountIsAppliedWithTheButton()
    {
        var screen = RenderLoaded();
        screen.Find("#account").Change("a1");

        screen.Find("button.primary-button").Click();

        screen.WaitForAssertion(() => Assert.EndsWith("source=accounts&accountId=a1", LastQuery));
    }

    [Fact]
    public void NoSpendingSaysSo()
    {
        answers["category-summary"] = () => FakeApi.Json(new { currency = "BRL", categories = Array.Empty<object>() });

        var screen = RenderLoaded();

        Assert.Contains(CategoryAnalysisService.NoSpending, screen.Markup);
    }

    [Fact]
    public void HiddenValuesHideTheAmountsButKeepTheShares()
    {
        api.Display.HideValues = true;

        var screen = RenderLoaded();

        Assert.DoesNotContain("750,00", screen.Markup);
        Assert.Contains("75,00%", screen.Markup);
    }

    [Fact]
    public void WithoutTheAccountListItShowsTheFailure()
    {
        answers["filter-options"] = () => throw new HttpRequestException("offline");

        var screen = Render<CategoryAnalysisScreen>();

        screen.WaitForAssertion(() => Assert.Equal("alert", screen.Find("p.status").GetAttribute("role")));
        Assert.DoesNotContain(api.Paths, x => x.Contains("category-summary"));
    }
}
