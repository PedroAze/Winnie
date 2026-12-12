using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests.Lab;
public class StatementFailureTests
{
    [Theory]
    [InlineData("entre")]
    [InlineData("insert")]
    [InlineData("before")]
    [InlineData("depois")]
    public async Task BalanceAndRecordHaveTheSameDurableResult(string point)
    {
        using var fixture = new SqlServerFixture();
        string id;
        using (var normal = new LabApiScenario(fixture)) id = await normal.Create();
        if (point == "insert") {
            using var db = fixture.Context();
            await db.Database.ExecuteSqlRawAsync("CREATE TRIGGER dbo.FalharInsert ON dbo.Movements AFTER INSERT AS THROW 51000, 'Teste INSERT', 1;");
        }
        var failure = new StatementFailure(point);
        var second = new SecondSaveFailure();
        using (var api = new LabApiScenario(fixture,s => LabApiScenario.Intercept(s,fixture,
            point == "entre" ? second : failure)))
            await LabApiScenario.Error(await api.Move(id,"deposits","10"),HttpStatusCode.InternalServerError,"internal_error");
        using var read = fixture.Context();
        var account = await read.Accounts.SingleAsync();
        Assert.Equal(point == "depois" ? 10m : 0m, account.BalanceWhole);
        Assert.Equal(point == "depois" ? 1 : 0, account.LastSequence);
        Assert.Equal(point == "depois" ? 1 : 0, await read.Movements.CountAsync());
        if (point is "before" or "depois") Assert.Equal(1,failure.Occurrences);
        if (point == "entre") Assert.Equal(2,second.Calls);
    }
    [Fact]
    public async Task ExhaustedSequenceIsNotAMonetaryOverflow()
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        var id = await api.Create();
        using var db = fixture.Context();
        await db.Database.ExecuteSqlRawAsync("UPDATE dbo.Accounts SET LastSequence=9223372036854775807");
        await LabApiScenario.Error(await api.Move(id,"deposits","1"),HttpStatusCode.InternalServerError,"internal_error");
        await api.Find(id,"0.00");
        Assert.Equal(0,await db.Movements.CountAsync());
    }
}
