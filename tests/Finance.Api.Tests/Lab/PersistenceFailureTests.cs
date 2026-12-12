using System.Data.Common;
using System.Net;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Api.Tests.Lab;
public class PersistenceFailureTests
{
    private sealed class CommitFailure(bool after) : DbTransactionInterceptor
    {
        public int Occurrences;
        public override ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction,
            TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        {
            if (!after) { Interlocked.Increment(ref Occurrences); throw new IOException("Test failure before commit."); }
            return ValueTask.FromResult(result);
        }
        public override Task TransactionCommittedAsync(DbTransaction transaction,
            TransactionEndEventData eventData, CancellationToken cancellationToken = default)
        {
            if (after) { Interlocked.Increment(ref Occurrences); throw new IOException("Test failure after commit."); }
            return Task.CompletedTask;
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [Trait("Cenario", "003-US2-AC05")]
    [Trait("Cenario", "003-EC-02")]
    public async Task FailureDoesNotRepeatTheWrite(bool after, bool movement)
    {
        using var fixture = new SqlServerFixture();
        string? id = null;
        if (movement)
        {
            using var normal = new LabApiScenario(fixture);
            id = await normal.Create();
        }
        var interceptor = new CommitFailure(after);
        using (var api = new LabApiScenario(fixture, services =>
            LabApiScenario.Intercept(services, fixture, interceptor)))
        {
            var response = movement
                ? await api.Move(id!, "deposits", "10")
                : await api.Post("/api/accounts", "{\"holder\":\"Ana\"}");
            await LabApiScenario.Error(response, HttpStatusCode.InternalServerError, "internal_error");
        }
        Assert.Equal(1, interceptor.Occurrences);
        using var db = fixture.Context();
        var rows = await db.Accounts.AsNoTracking().ToListAsync();
        Assert.Equal(movement || after ? 1 : 0, rows.Count);
        if (rows.Count > 0)
        {
            Assert.Equal(movement && after ? 10m : 0m, rows[0].BalanceWhole);
            Assert.Equal(0, rows[0].BalanceCents);
            using var accountQuery = new LabApiScenario(fixture);
            await accountQuery.Find(rows[0].Id.ToString(), movement && after ? "10.00" : "0.00");
        }
    }
}
