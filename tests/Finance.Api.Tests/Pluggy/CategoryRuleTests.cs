using System.Net;
using System.Net.Http.Json;
using Finance.Api.Tests.Assistant;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Pluggy;

public sealed class CategoryRuleTests
{
    [Fact]
    public async Task CategoryChosenInReviewBecomesARuleOnlyForWhoTaughtIt()
    {
        using var fixture = new AssistantFixture();
        var fake = new PluggyFake();
        using var api = new AssistantApiScenario(fixture, services =>
        {
            services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
        });
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        using var bia = await api.PreparePerson(fixture.PersonB, fixture, "Bia");
        await using var db = fixture.Context();
        var anaAccount = await TestOpenFinanceAccounts.CreateAsync(db, fake, fixture.PersonA.Email, "item-ana", "account-ana");
        var biaAccount = await TestOpenFinanceAccounts.CreateAsync(db, fake, fixture.PersonB.Email, "item-bia", "account-bia");

        // Same merchant on both accounts; the classifier does not recognize "LOJA DO ZE".
        var suffix = "0001";
        fake.Transactions = (account, _) => new(1,
            [new($"{account}-{suffix}", account, DateTimeOffset.UtcNow, $"LOJA DO ZE {suffix}", -50m, "BRL", "POSTED", "DEBIT")],
            null);
        await TestOpenFinanceAccounts.SyncAsync(ana, anaAccount);
        await TestOpenFinanceAccounts.SyncAsync(bia, biaAccount);

        var anasFirst = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.ProviderTransactionId == "account-ana-0001");
        Assert.Null(anasFirst.PersonalCategory);

        var review = await ana.PatchAsJsonAsync(
            $"/api/assistant/open-finance/transactions/{anasFirst.Id}/review",
            new { review = "confirmed", category = "leisure" });
        Assert.Equal(HttpStatusCode.OK, review.StatusCode);

        // New purchase at the same place, with a different number in the description.
        suffix = "0002";
        await TestOpenFinanceAccounts.SyncAsync(ana, anaAccount);
        await TestOpenFinanceAccounts.SyncAsync(bia, biaAccount);

        var categories = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking()
            .ToDictionaryAsync(x => x.ProviderTransactionId, x => x.PersonalCategory);
        Assert.Equal("leisure", categories["account-ana-0001"]);
        Assert.Equal("leisure", categories["account-ana-0002"]);
        Assert.Null(categories["account-bia-0001"]);
        Assert.Null(categories["account-bia-0002"]);
    }

    // With only the intermediary in the description, a rule would lump all its sellers together:
    // categorizing one Mercado Pago purchase would categorize every other one.
    [Theory]
    [InlineData("MERCADO PAGO", false)]
    [InlineData("PIX ENVIADO MERCADO PAGO", false)]
    [InlineData("MERCADOPAGO*PADARIAZE", true)]
    public async Task LearnsARuleOnlyWhenTheDescriptionShowsTheSeller(string merchant, bool learns)
    {
        using var fixture = new AssistantFixture();
        var fake = new PluggyFake();
        using var api = new AssistantApiScenario(fixture, services =>
        {
            services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
        });
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        await using var db = fixture.Context();
        var account = await TestOpenFinanceAccounts.CreateAsync(db, fake, fixture.PersonA.Email, "item-ana", "account-ana");

        var suffix = "0001";
        fake.Transactions = (account, _) => new(1,
            [new($"{account}-{suffix}", account, DateTimeOffset.UtcNow, $"{merchant} {suffix}", -50m, "BRL", "POSTED", "DEBIT")],
            null);
        await TestOpenFinanceAccounts.SyncAsync(ana, account);
        var first = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.ProviderTransactionId == "account-ana-0001");

        var review = await ana.PatchAsJsonAsync(
            $"/api/assistant/open-finance/transactions/{first.Id}/review",
            new { review = "confirmed", category = "leisure" });
        Assert.Equal(HttpStatusCode.OK, review.StatusCode);

        suffix = "0002";
        await TestOpenFinanceAccounts.SyncAsync(ana, account);

        var segunda = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.ProviderTransactionId == "account-ana-0002");
        Assert.Equal(learns ? "leisure" : null, segunda.PersonalCategory);
        Assert.Equal(learns ? 1 : 0, await db.MerchantCategoryRules.IgnoreQueryFilters().CountAsync());
    }

    [Fact]
    public async Task DeletingAMissingRuleAnswersWithStandardProblemDetails()
    {
        using var fixture = new AssistantFixture();
        using var api = new AssistantApiScenario(fixture);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");

        var response = await ana.DeleteAsync($"/api/assistant/open-finance/history/category-rules/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal("not_found", problem.GetProperty("code").GetString());
    }
}
