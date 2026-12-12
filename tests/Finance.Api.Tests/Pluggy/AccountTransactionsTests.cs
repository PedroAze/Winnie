using System.Net;
using System.Text.Json;
using Finance.Api.Tests.Assistant;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Pluggy;

public sealed class AccountTransactionsTests
{
    private const string Route = "/api/assistant/open-finance";

    [Fact]
    public async Task PagesCoverAllTransactionsWithoutRepeatsEvenWithEqualDates()
    {
        using var fixture = new AssistantFixture();
        var (api, ana, account) = await PrepareAsync(fixture);
        using var _ = api;
        // 120 transactions, 10 per day: repeated dates require a stable tie-break across pages.
        var start = new DateTimeOffset(2026, 11, 1, 12, 0, 0, TimeSpan.Zero);
        await using (var db = fixture.Context())
        {
            for (var i = 0; i < 120; i++)
                db.OpenFinanceTransactions.Add(new OpenFinanceTransaction(Guid.NewGuid(), account.PersonId, account.Id, $"t-{i:000}",
                    start.AddDays(i / 10), $"COMPRA {i}", -1m, "BRL", "POSTED", "DEBIT", DateTimeOffset.UtcNow));
            await db.SaveChangesAsync();
        }

        var first = await PageAsync(ana, account.Id, 1);
        Assert.Equal(120, first.GetProperty("total").GetInt32());
        Assert.Equal(50, first.GetProperty("transactions").GetArrayLength());
        Assert.False(first.GetProperty("hasPreviousPage").GetBoolean());
        Assert.True(first.GetProperty("hasNextPage").GetBoolean());
        Assert.Equal(start.AddDays(11), first.GetProperty("transactions")[0].GetProperty("date").GetDateTimeOffset());

        var last = await PageAsync(ana, account.Id, 3);
        Assert.Equal(20, last.GetProperty("transactions").GetArrayLength());
        Assert.True(last.GetProperty("hasPreviousPage").GetBoolean());
        Assert.False(last.GetProperty("hasNextPage").GetBoolean());

        var ids = new List<string>();
        foreach (var page in new[] { first, await PageAsync(ana, account.Id, 2), last })
            ids.AddRange(page.GetProperty("transactions").EnumerateArray().Select(x => x.GetProperty("transactionId").GetString()!));
        Assert.Equal(120, ids.Distinct().Count());
    }

    [Fact]
    public async Task NoPageGivenReturnsTheFirst()
    {
        using var fixture = new AssistantFixture();
        var (api, ana, account) = await PrepareAsync(fixture);
        using var _ = api;

        var response = await ana.GetAsync($"{Route}/accounts/{account.Id}/transactions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal(1, body.GetProperty("page").GetInt32());
        Assert.Equal(0, body.GetProperty("total").GetInt32());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10_001)]
    public async Task PageOutOfRangeIsInvalidData(int page)
    {
        using var fixture = new AssistantFixture();
        var (api, ana, account) = await PrepareAsync(fixture);
        using var _ = api;

        var response = await ana.GetAsync($"{Route}/accounts/{account.Id}/transactions?page={page}");

        Assert.Equal((HttpStatusCode)422, response.StatusCode);
        Assert.Equal("invalid_data", await ErrorCodeAsync(response));
    }

    private static async Task<(AssistantApiScenario Api, HttpClient Ana, OpenFinanceAccount Account)> PrepareAsync(AssistantFixture fixture)
    {
        var fake = new PluggyFake();
        var api = new AssistantApiScenario(fixture, services =>
        {
            services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
        });
        var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        await using var db = fixture.Context();
        var account = await TestOpenFinanceAccounts.CreateAsync(db, fake, fixture.PersonA.Email, "item-ana", "account-ana");
        return (api, ana, account);
    }

    private static async Task<JsonElement> PageAsync(HttpClient client, Guid accountId, int page)
    {
        var response = await client.GetAsync($"{Route}/accounts/{accountId}/transactions?page={page}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
    }

    private static async Task<string?> ErrorCodeAsync(HttpResponseMessage response)
        => JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("code").GetString();
}
