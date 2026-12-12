using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace Finance.Api.Tests.Lab;
public class InvalidPersistedStateTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Cenario", "003-EC-03")]
    public async Task NeitherFixesNorMovesAnInvalidState(bool holder)
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        var id = Guid.Parse(await api.Create());
        using (var db = fixture.Context())
        {
            if (holder) await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE dbo.Accounts SET Holder = N' Ana ' WHERE Id = {id}");
            else await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE dbo.Accounts SET BalanceWhole = 792281625142643375935439503, BalanceCents = 36 WHERE Id = {id}");
        }
        await LabApiScenario.Error(await api.Client.GetAsync("/api/accounts/" + id), HttpStatusCode.InternalServerError, "internal_error");
        foreach (var op in new[] { "deposits", "withdrawals" })
            await LabApiScenario.Error(await api.Move(id.ToString(), op, "1"), HttpStatusCode.InternalServerError, "internal_error");
        using var read = fixture.Context();
        var row = await read.Accounts.SingleAsync();
        Assert.Equal(holder ? " Ana " : "Ana", row.Holder);
        Assert.Equal(holder ? 0m : 792281625142643375935439503m, row.BalanceWhole);
        Assert.Equal(holder ? 0 : 36, row.BalanceCents);
    }
    [Theory]
    [InlineData("BalanceWhole = -1")]
    [InlineData("BalanceCents = 100")]
    [InlineData("BalanceWhole = 79228162514264337593543950335, BalanceCents = 1")]
    public async Task ConstraintsRejectInvalidComponents(string assignment)
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        var id = await api.Create();
        using var db = fixture.Context();
        // The values in this SQL are theory constants, never external input.
        await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlRawAsync("UPDATE dbo.Accounts SET " + assignment));
        await api.Find(id, "0.00");
    }
}
