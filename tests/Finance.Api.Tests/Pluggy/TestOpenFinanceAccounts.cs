using System.Net;
using System.Net.Http.Json;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Tests.Pluggy;

/// <summary>Open Finance connection and account saved straight to the database, with the item registered in the fake Pluggy.</summary>
internal static class TestOpenFinanceAccounts
{
    public static async Task<OpenFinanceAccount> CreateAsync(
        AssistantDbContext db, PluggyFake fake, string email, string itemId, string accountId)
    {
        var person = (await db.Users.SingleAsync(x => x.Email == email)).Id;
        fake.Items.Add(new(itemId, null, "UPDATED", null, person.ToString()));
        var connection = new OpenFinanceConnection(Guid.NewGuid(), person, itemId, "Banco", "UPDATED", DateTimeOffset.UtcNow);
        var account = new OpenFinanceAccount(Guid.NewGuid(), person, connection.Id, accountId, "BANK", null, null, "Conta", null, 0m, "BRL", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(connection);
        db.OpenFinanceAccounts.Add(account);
        await db.SaveChangesAsync();
        return account;
    }

    public static async Task SyncAsync(HttpClient client, OpenFinanceAccount account)
    {
        var response = await client.PostAsJsonAsync($"/api/assistant/open-finance/accounts/{account.Id}/transactions/sync", new { });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
