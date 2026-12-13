using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class CategoryRulesTests
{
    [Fact]
    public async Task RulesComeWithTheCategoryLabel()
    {
        var api = new RoutedApi().Answer("category-rules", new
        {
            rules = new object[]
            {
                new { id = "r1", merchant = "padaria central", category = "food" },
                new { id = "r2", merchant = "loja x", category = "categoria-antiga" },
            },
        });

        var rules = await new CategoryRulesService(api.Client).LoadAsync();

        Assert.Equal("padaria central → Alimentação", rules[0].Description);
        Assert.Equal("loja x → categoria-antiga", rules[1].Description);
        Assert.Equal("r2", rules[1].Id);
    }

    [Fact]
    public async Task RemovingDeletesThatRule()
    {
        var api = new RoutedApi().Respond("category-rules/r1", () => new HttpResponseMessage(HttpStatusCode.NoContent));

        await new CategoryRulesService(api.Client).RemoveAsync("r1");

        Assert.Equal(HttpMethod.Delete, api.Methods.Single());
        Assert.EndsWith("/category-rules/r1", api.Calls.Single());
    }

    [Fact]
    public async Task ARuleAlreadyGoneIsReportedByTheApi()
    {
        var api = new RoutedApi().Fail("category-rules/r1", HttpStatusCode.NotFound);

        await Assert.ThrowsAsync<ApiFailure>(() => new CategoryRulesService(api.Client).RemoveAsync("r1"));
    }

    [Fact]
    public async Task ReapplyingSaysHowManyWereApplied()
    {
        var api = new RoutedApi().Answer("category-rules/reapply", new { applied = 7 });

        var message = await new CategoryRulesService(api.Client).ReapplyAsync();

        Assert.Equal("7 categoria(s) aplicada(s).", message);
        Assert.Equal(HttpMethod.Post, api.Methods.Single());
    }
}
