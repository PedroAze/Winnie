using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests.Lab;
public class StatementInvalidStateTests
{
    [Theory]
    [InlineData("UPDATE dbo.Movements SET Type=8")]
    [InlineData("UPDATE dbo.Movements SET OccurredAt='0001-01-01T00:00:00+00:00'")]
    [InlineData("UPDATE dbo.Movements SET AmountWhole=792281625142643375935439503,AmountCents=36")]
    [InlineData("UPDATE dbo.Movements SET ResultingBalanceWhole=792281625142643375935439503,ResultingBalanceCents=36")]
    [InlineData("DELETE dbo.Movements")]
    [InlineData("UPDATE dbo.Accounts SET ReferenceBalanceCents=100")]
    public async Task CorruptionDoesNotBecomeInvalidInput(string sql)
    {
        using var fixture=new SqlServerFixture();
        using var api=new LabApiScenario(fixture);
        var id=await api.Create();
        await api.Move(id,"deposits","1");
        using var db=fixture.Context();
        await db.Database.ExecuteSqlRawAsync("ALTER TABLE dbo.Movements NOCHECK CONSTRAINT ALL; ALTER TABLE dbo.Accounts NOCHECK CONSTRAINT ALL;");
        await db.Database.ExecuteSqlRawAsync(sql);
        await LabApiScenario.Error(await api.Client.GetAsync($"/api/accounts/{id}/statement"),HttpStatusCode.InternalServerError,"internal_error");
    }
}
