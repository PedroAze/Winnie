using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.Domain.Assistant;
using Finance.Api.Tests.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Tests.Assistant;

public sealed class TransactionHistoryTests
{
    [Fact]
    public async Task HistoryPagesAndFiltersWithoutExposingAnotherPersonsData()
    {
        using var fixture = new AssistantFixture();
        using var api = new AssistantApiScenario(fixture);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        using var bia = await api.PreparePerson(fixture.PersonB, fixture, "Bia");
        await using var db = fixture.Context();
        var personA = (await db.Users.SingleAsync(x => x.Email == fixture.PersonA.Email)).Id;
        var personB = (await db.Users.SingleAsync(x => x.Email == fixture.PersonB.Email)).Id;
        var accountA = AddAccount(db, personA, "Banco A", "Conta A");
        var accountB = AddAccount(db, personB, "Banco B", "Conta B");
        var start = new DateTimeOffset(2026, 10, 1, 12, 0, 0, TimeSpan.Zero);
        for (var i = 0; i < 30; i++)
            db.OpenFinanceTransactions.Add(new OpenFinanceTransaction(Guid.NewGuid(), personA, accountA.Id, "a-" + i,
                start.AddMinutes(i), i % 2 == 0 ? "Mercado" : "Salário", i % 2 == 0 ? -10m : 100m,
                "BRL", "POSTED", "CARD", start));
        db.OpenFinanceTransactions.Add(new OpenFinanceTransaction(Guid.NewGuid(), personB, accountB.Id, "b-1",
            start, "Segredo da Bia", -100m, "BRL", "POSTED", "CARD", start));
        await db.SaveChangesAsync();

        var first = await ana.GetAsync("/api/assistant/open-finance/history/transactions?startDate=2026-10-01&endDate=2026-10-31");
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        using var json = JsonDocument.Parse(await first.Content.ReadAsStringAsync());
        Assert.Equal(30, json.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(25, json.RootElement.GetProperty("transactions").GetArrayLength());
        Assert.True(json.RootElement.GetProperty("hasNextPage").GetBoolean());
        Assert.DoesNotContain("Segredo da Bia", await first.Content.ReadAsStringAsync());

        var segunda = await ana.GetFromJsonAsync<JsonElement>("/api/assistant/open-finance/history/transactions?page=2&startDate=2026-10-01&endDate=2026-10-31&direction=outflow&search=mercado");
        Assert.Equal(15, segunda.GetProperty("total").GetInt32());
        Assert.All(segunda.GetProperty("transactions").EnumerateArray(), x => Assert.True(x.GetProperty("amount").GetDecimal() < 0m));
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistant/open-finance/history/transactions?accountId={accountA.Id}")).StatusCode);
    }

    [Fact]
    public async Task HistoryRejectsInvalidRangeAndPage()
    {
        using var fixture = new AssistantFixture();
        using var api = new AssistantApiScenario(fixture);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await ana.GetAsync("/api/assistant/open-finance/history/transactions?page=0")).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await ana.GetAsync("/api/assistant/open-finance/history/transactions?startDate=2026-10-10&endDate=2026-10-01")).StatusCode);
    }

    [Fact]
    public async Task CategorySummarySplitsSourceExcludesTransfersAndIsolatesPerson()
    {
        using var fixture = new AssistantFixture();
        using var api = new AssistantApiScenario(fixture);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        using var bia = await api.PreparePerson(fixture.PersonB, fixture, "Bia");
        await using var db = fixture.Context();
        var personA = (await db.Users.SingleAsync(x => x.Email == fixture.PersonA.Email)).Id;
        var personB = (await db.Users.SingleAsync(x => x.Email == fixture.PersonB.Email)).Id;
        var accountA = AddAccount(db, personA, "Banco A", "Conta A");
        var cardA = AddAccount(db, personA, "Banco A", "Cartão A", "CREDIT");
        var accountB = AddAccount(db, personB, "Banco B", "Conta B");
        var date = new DateTimeOffset(2026, 10, 2, 12, 0, 0, TimeSpan.Zero);
        db.OpenFinanceTransactions.AddRange(
            NewOpenFinanceTransaction(personA, accountA.Id, "mercado", -100m, date, "food"),
            NewOpenFinanceTransaction(personA, accountA.Id, "transferencia", -80m, date, "other", "TRANSFER"),
            NewOpenFinanceTransaction(personA, cardA.Id, "cinema", -50m, date, "leisure"),
            NewOpenFinanceTransaction(personB, accountB.Id, "segredo", -999m, date, "health"));
        await db.SaveChangesAsync();

        var response = await ana.GetFromJsonAsync<JsonElement>("/api/assistant/open-finance/history/category-summary?source=accounts&startDate=2026-10-01&endDate=2026-10-31");
        Assert.Equal("BRL", response.GetProperty("currency").GetString());
        Assert.Equal(100m, response.GetProperty("total").GetDecimal());
        var category = Assert.Single(response.GetProperty("categories").EnumerateArray());
        Assert.Equal("food", category.GetProperty("category").GetString());
        Assert.Equal(100m, category.GetProperty("amount").GetDecimal());
        Assert.Equal(100m, category.GetProperty("percentage").GetDecimal());

        var cards = await ana.GetFromJsonAsync<JsonElement>("/api/assistant/open-finance/history/category-summary?source=cards&startDate=2026-10-01&endDate=2026-10-31");
        Assert.Equal(50m, cards.GetProperty("total").GetDecimal());
        Assert.Equal("leisure", Assert.Single(cards.GetProperty("categories").EnumerateArray()).GetProperty("category").GetString());
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistant/open-finance/history/category-summary?accountId={accountA.Id}")).StatusCode);
    }

    private static OpenFinanceTransaction NewOpenFinanceTransaction(Guid person, Guid account, string identifier, decimal amount,
        DateTimeOffset date, string category, string? type = "CARD")
    {
        var transaction = new OpenFinanceTransaction(Guid.NewGuid(), person, account, identifier, date,
            identifier, amount, "BRL", "POSTED", type, date);
        transaction.ApplyReview("confirmed", category, null, false);
        return transaction;
    }

    private static OpenFinanceAccount AddAccount(Finance.Infrastructure.Assistant.AssistantDbContext db, Guid person, string fixture, string name, string type = "BANK")
    {
        var connection = new OpenFinanceConnection(Guid.NewGuid(), person, Guid.NewGuid().ToString("N"), fixture, "UPDATED", DateTimeOffset.UtcNow);
        var account = new OpenFinanceAccount(Guid.NewGuid(), person, connection.Id, Guid.NewGuid().ToString("N"), type, null, "1234", name, null, 0m, "BRL", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(connection); db.OpenFinanceAccounts.Add(account);
        return account;
    }
}
