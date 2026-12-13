using System.Net;
using Finance.App.Ui.Pages;
using Finance.Mobile.Core.Presentation;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.App.Ui.Tests;

public class CategoryRulesTests : BunitContext
{
    private readonly FakeApi api;
    private readonly List<object> rules =
    [
        new { id = "r1", merchant = "padaria central", category = "food" },
        new { id = "r2", merchant = "posto y", category = "transport" },
    ];
    private Func<HttpRequestMessage, Task<HttpResponseMessage>>? delete;

    public CategoryRulesTests()
    {
        api = FakeApi.AddTo(this);
        api.SignIn();
        api.Respond = request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path.EndsWith("category-rules/reapply")) return FakeApi.Json(new { applied = 5 });
            if (request.Method == HttpMethod.Delete)
            {
                if (delete is not null) return delete(request);
                rules.RemoveAt(0);
                return FakeApi.Status(HttpStatusCode.NoContent);
            }
            if (path.EndsWith("category-rules")) return FakeApi.Json(new { rules = rules.ToArray() });
            return FakeApi.Status(HttpStatusCode.NotFound);
        };
    }

    private IRenderedComponent<CategoryRulesScreen> RenderLoaded()
    {
        var screen = Render<CategoryRulesScreen>();
        screen.WaitForAssertion(() => Assert.NotEmpty(screen.FindAll(".rules li")));
        return screen;
    }

    private static string? Status(IRenderedComponent<CategoryRulesScreen> screen) =>
        screen.FindAll("p.status").SingleOrDefault()?.TextContent;

    [Fact]
    public void ListsTheRulesWithCategoryLabels()
    {
        var screen = RenderLoaded();

        Assert.Equal(["padaria central → Alimentação", "posto y → Transporte"],
            screen.FindAll(".description").Select(x => x.TextContent));
        Assert.Null(Status(screen));
    }

    [Fact]
    public void RemovingAsksFirstAndCancelLeavesTheRule()
    {
        var screen = RenderLoaded();

        screen.FindAll("button.remove")[0].Click();
        Assert.Contains("Remover esta regra?", screen.Markup);
        screen.Find("button.cancel").Click();

        Assert.DoesNotContain("Remover esta regra?", screen.Markup);
        Assert.DoesNotContain(api.Paths, x => x.Contains("category-rules/"));
        Assert.Equal(2, screen.FindAll(".rules li").Count);
    }

    [Fact]
    public void ConfirmingRemovesAndReloads()
    {
        var screen = RenderLoaded();

        screen.FindAll("button.remove")[0].Click();
        screen.Find("button.confirm").Click();

        screen.WaitForAssertion(() => Assert.Equal(CategoryRulesService.Removed, Status(screen)));
        Assert.Single(screen.FindAll(".rules li"));
        Assert.Contains(api.Paths, x => x.EndsWith("category-rules/r1"));
    }

    [Fact]
    public void AFailedRemovalSaysSoAndKeepsTheList()
    {
        delete = _ => FakeApi.Status(HttpStatusCode.NotFound);
        var screen = RenderLoaded();

        screen.FindAll("button.remove")[0].Click();
        screen.Find("button.confirm").Click();

        screen.WaitForAssertion(() => Assert.Equal("alert", screen.Find("p.status").GetAttribute("role")));
        Assert.Equal(2, screen.FindAll(".rules li").Count);
    }

    [Fact]
    public void ReapplyingReportsHowManyWereApplied()
    {
        var screen = RenderLoaded();

        screen.Find("button.primary-button").Click();

        screen.WaitForAssertion(() => Assert.Equal("5 categoria(s) aplicada(s).", Status(screen)));
    }

    [Fact]
    public void WithoutRulesItExplainsWhereTheyComeFrom()
    {
        rules.Clear();

        var screen = Render<CategoryRulesScreen>();

        screen.WaitForAssertion(() => Assert.Contains(CategoryRulesService.NoRules, screen.Markup));
    }

    [Fact]
    public void ALoadFailureShowsAndBlocksReapplying()
    {
        api.Respond = _ => throw new HttpRequestException("offline");

        var screen = Render<CategoryRulesScreen>();

        screen.WaitForAssertion(() => Assert.Equal("alert", screen.Find("p.status").GetAttribute("role")));
        Assert.True(screen.Find("button.primary-button").HasAttribute("disabled"));
    }

    [Fact]
    public void TheDashboardOpensTheRules()
    {
        api.Respond = _ => FakeApi.Status(HttpStatusCode.NotFound);
        var home = Render<Home>();

        home.Find("button.rules").Click();

        Assert.Equal(Routes.CategoryRules, new Uri(Services.GetRequiredService<NavigationManager>().Uri).AbsolutePath);
    }
}
