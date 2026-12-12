using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.Api.Tests.Assistant;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Pluggy;

public sealed class OpenFinanceIsolationTests
{
    [Fact]
    public async Task BlocksSomeoneElsesLegacyRegistrationAndUnavailabilityWithoutSaving()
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
        var a = (await db.Users.SingleAsync(x => x.Email == fixture.PersonA.Email)).Id;
        var b = (await db.Users.SingleAsync(x => x.Email == fixture.PersonB.Email)).Id;
        fake.Items.Add(new("item-a", new("Banco teste"), "UPDATED", null, a.ToString()));
        fake.Items.Add(new("sem-dono", null, "UPDATED", null));
        const string route = "/api/assistant/open-finance/connections";
        Assert.Equal(HttpStatusCode.Forbidden, (await bia.PostAsJsonAsync(route, new { itemId = "item-a" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await ana.PostAsJsonAsync(route, new { itemId = "sem-dono" })).StatusCode);
        fake.Unavailable = true;
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await ana.PostAsJsonAsync(route, new { itemId = "item-a" })).StatusCode);
        Assert.Empty(await db.OpenFinanceConnections.IgnoreQueryFilters().ToListAsync());
        fake.Unavailable = false;
        var created = await ana.PostAsJsonAsync(route, new { itemId = "item-a" });
        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"{route}/{id}/accounts")).StatusCode);
        Assert.Equal(0, (await bia.GetFromJsonAsync<JsonElement>(route)).GetProperty("total").GetInt32());

        // Simulates a wrong link saved by an old version.
        var legacy = new OpenFinanceConnection(Guid.NewGuid(), b, "item-a", "Banco teste", "UPDATED", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(legacy);
        await db.SaveChangesAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await bia.GetAsync($"{route}/{legacy.Id}/accounts")).StatusCode);
        Assert.Equal(0, (await bia.GetFromJsonAsync<JsonElement>("/api/assistant/open-finance/saved-connections")).GetArrayLength());
    }

    [Fact]
    public async Task ImportsPastThe20thPageAndRollsBackWhenTheProviderFails()
    {
        using var fixture = new AssistantFixture();
        var fake = new PluggyFake();
        using var api = new AssistantApiScenario(fixture, services =>
        {
            services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
        });
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        await using var db = fixture.Context();
        var person = (await db.Users.SingleAsync(x => x.Email == fixture.PersonA.Email)).Id;
        fake.Items.Add(new("item", null, "UPDATED", null, person.ToString()));
        var connection = new OpenFinanceConnection(Guid.NewGuid(), person, "item", "Banco", "UPDATED", DateTimeOffset.UtcNow);
        var account = new OpenFinanceAccount(Guid.NewGuid(), person, connection.Id, "account", "BANK", null, null, "Conta", null, 10m, "BRL", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(connection); db.OpenFinanceAccounts.Add(account); await db.SaveChangesAsync();
        var failing = false;
        fake.Transactions = (account, cursor) =>
        {
            var page = cursor is null ? 0 : int.Parse(cursor);
            if (failing && page == 1) throw new PluggyDependencyException("Second page failed");
            return new(25, [new($"t-{page}", account, DateTimeOffset.UtcNow, "Sintética", failing ? 999m : page + 1m, "BRL", "POSTED", "CREDIT")], page < 24 ? (page + 1).ToString() : null);
        };
        var route = $"/api/assistant/open-finance/accounts/{account.Id}/transactions/sync";
        Assert.Equal(HttpStatusCode.OK, (await ana.PostAsJsonAsync(route, new { })).StatusCode);
        Assert.Equal(25, await db.OpenFinanceTransactions.IgnoreQueryFilters().CountAsync());
        Assert.Equal(HttpStatusCode.OK, (await ana.PostAsJsonAsync(route, new { })).StatusCode);
        Assert.Equal(25, await db.OpenFinanceTransactions.IgnoreQueryFilters().CountAsync());
        failing = true;
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await ana.PostAsJsonAsync(route, new { })).StatusCode);
        var first = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking().SingleAsync(x => x.ProviderTransactionId == "t-0");
        Assert.Equal(1m, first.Amount);
    }
}
