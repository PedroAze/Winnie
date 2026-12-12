using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests.Lab;
public class MigrationsTests
{
    [Fact]
    [Trait("Cenario", "003-US4-AC02")]
    public async Task ReapplyingMigrationsKeepsEveryAccount()
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        var a = await api.Create("Ana");
        var b = await api.Create("Bia");
        await LabApiScenario.Account(await api.Move(a, "depositos", "60.25"), HttpStatusCode.OK, "60.25");
        using (var db = fixture.Context())
        {
            var before = await db.Accounts.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
            var history = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
            Assert.Equal(db.Database.GetMigrations(), history);
            await db.Database.MigrateAsync();
            var after = await db.Accounts.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
            Assert.Equal(before.Select(x => (x.Id,x.Holder,x.BalanceWhole,x.BalanceCents,Convert.ToHexString(x.Version))),
                after.Select(x => (x.Id,x.Holder,x.BalanceWhole,x.BalanceCents,Convert.ToHexString(x.Version))));
            Assert.Equal(history, (await db.Database.GetAppliedMigrationsAsync()).ToArray());
        }
        using var reopened = new LabApiScenario(fixture);
        await reopened.Find(a, "60.25");
        await reopened.Find(b, "0.00", "Bia");
    }
}
