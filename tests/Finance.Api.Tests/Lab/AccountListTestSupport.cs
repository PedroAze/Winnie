using System.Net;
using System.Text.Json;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests.Lab;
internal static class AccountListTestSupport
{
    public static async Task<JsonElement> Read(LabApiScenario api, string query = "")
    {
        var r=await api.Client.GetAsync("/api/accounts"+query);
        Assert.Equal(HttpStatusCode.OK,r.StatusCode);
        Assert.True(r.Headers.CacheControl?.NoStore);
        using var doc=JsonDocument.Parse(await r.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }
    public static async Task Prepare(SqlServerFixture fixture, int count)
    {
        using var db=fixture.Context();
        for(int i=0;i<count;i++) db.Accounts.Add(new AccountRecord {
            Id=Guid.NewGuid(), Holder=$"Conta {i:D3}", TrackingStartedAt=DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync();
    }
    public static async Task<string> Snapshot(SqlServerFixture fixture)
    {
        using var db=fixture.Context();
        return JsonSerializer.Serialize(new {
            Accounts=await db.Accounts.AsNoTracking().OrderBy(x=>x.Id).ToListAsync(),
            Movements=await db.Movements.AsNoTracking().OrderBy(x=>x.Id).ToListAsync()
        });
    }
}
