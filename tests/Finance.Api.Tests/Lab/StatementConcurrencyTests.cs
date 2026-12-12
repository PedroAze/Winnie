using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests.Lab;
public class StatementConcurrencyTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TwoHostsDoNotDuplicateARecord(bool withdrawal)
    {
        using var fixture = new SqlServerFixture();
        string id;
        using (var api = new LabApiScenario(fixture)) {
            id = await api.Create();
            if (withdrawal) await api.Move(id,"deposits","100");
        }
        var barrier = new StatementBarrier();
        using var a = new LabApiScenario(fixture,s => LabApiScenario.Intercept(s,fixture,barrier));
        using var b = new LabApiScenario(fixture,s => LabApiScenario.Intercept(s,fixture,barrier));
        var responses = await Task.WhenAll(a.Move(id,withdrawal?"withdrawals":"deposits",withdrawal?"80":"10"),b.Move(id,withdrawal?"withdrawals":"deposits",withdrawal?"80":"10"));
        Assert.Equal(withdrawal ? 1 : 2, responses.Count(x => x.StatusCode == HttpStatusCode.OK));
        if (withdrawal) Assert.Single(responses,x=>x.StatusCode==HttpStatusCode.Conflict);
        await a.Find(id,"20.00");
        using var db = fixture.Context();
        var rows = await db.Movements.OrderBy(x => x.Sequence).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.Equal(new long[] {1,2},rows.Select(x=>x.Sequence));
        Assert.Equal(withdrawal ? new decimal[] {100,20} : new decimal[] {10,20}, rows.Select(x=>x.ResultingBalanceWhole));
    }
}
