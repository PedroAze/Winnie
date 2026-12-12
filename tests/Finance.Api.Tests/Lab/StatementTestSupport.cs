using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
namespace Finance.Api.Tests.Lab;
internal sealed class StatementClock : TimeProvider
{
    public DateTimeOffset Now { get; set; } = new(2026, 10, 2, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Now;
}
internal sealed class StatementBarrier : SaveChangesInterceptor
{
    private readonly TaskCompletionSource both = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public int Arrivals;
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData e, InterceptionResult<int> result, CancellationToken ct = default)
    {
        if (!e.Context!.ChangeTracker.Entries<AccountRecord>().Any(x => x.State == EntityState.Modified)) return result;
        var n = Interlocked.Increment(ref Arrivals);
        if (n == 2) both.TrySetResult();
        if (n <= 2) await both.Task.WaitAsync(TimeSpan.FromSeconds(15), ct);
        return result;
    }
}
internal sealed class StatementFailure(string point) : DbTransactionInterceptor
{
    public int Occurrences;
    public override ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction t,
        TransactionEventData e, InterceptionResult result, CancellationToken ct = default)
    {
        if (point == "before") { Occurrences++; throw new IOException("Test failure before commit"); }
        return ValueTask.FromResult(result);
    }
    public override Task TransactionCommittedAsync(DbTransaction t, TransactionEndEventData e, CancellationToken ct = default)
    {
        if (point == "depois") { Occurrences++; throw new IOException("Test failure after commit"); }
        return Task.CompletedTask;
    }
}
internal sealed class SecondSaveFailure : SaveChangesInterceptor
{
    public int Calls;
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData e, InterceptionResult<int> result, CancellationToken ct = default)
    {
        if (++Calls == 2) throw new IOException("Test failure between UPDATE and INSERT");
        return ValueTask.FromResult(result);
    }
}
