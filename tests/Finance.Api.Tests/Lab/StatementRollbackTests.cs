using System.Net;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Finance.Api.Tests.Lab;
public class StatementRollbackTests
{
    private sealed class Conflict : SaveChangesInterceptor
    {
        public int Calls;
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData e, InterceptionResult<int> result, CancellationToken ct=default)
        { Calls++; throw new DbUpdateConcurrencyException("Simulated conflict before the write"); }
    }
    private sealed class RollbackFailure : DbTransactionInterceptor
    {
        public override ValueTask<InterceptionResult> TransactionRollingBackAsync(DbTransaction t, TransactionEventData e,
            InterceptionResult result, CancellationToken ct=default) => throw new IOException("Rollback without confirmation");
    }
    [Fact]
    public async Task FailedRollbackDoesNotAllowRetry()
    {
        using var fixture=new SqlServerFixture();
        string id;
        using(var normal=new LabApiScenario(fixture)) id=await normal.Create();
        var conflict=new Conflict();
        using(var api=new LabApiScenario(fixture,s=>LabApiScenario.Intercept(s,fixture,conflict,new RollbackFailure())))
            await LabApiScenario.Error(await api.Move(id,"deposits","10"),HttpStatusCode.InternalServerError,"internal_error");
        Assert.Equal(1,conflict.Calls);
        using var db=fixture.Context();
        Assert.Equal(0m,(await db.Accounts.SingleAsync()).BalanceWhole);
        Assert.Equal(0,await db.Movements.CountAsync());
    }
}
