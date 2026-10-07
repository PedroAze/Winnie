using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
namespace Finance.Api.Tests;
internal sealed class RelogioExtrato : TimeProvider
{
    public DateTimeOffset Agora { get; set; } = new(2026, 10, 2, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Agora;
}
internal sealed class BarreiraExtrato : SaveChangesInterceptor
{
    private readonly TaskCompletionSource ambos = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public int Chegadas;
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData e, InterceptionResult<int> result, CancellationToken ct = default)
    {
        if (!e.Context!.ChangeTracker.Entries<ContaRegistro>().Any(x => x.State == EntityState.Modified)) return result;
        var n = Interlocked.Increment(ref Chegadas);
        if (n == 2) ambos.TrySetResult();
        if (n <= 2) await ambos.Task.WaitAsync(TimeSpan.FromSeconds(15), ct);
        return result;
    }
}
internal sealed class FalhaExtrato(string ponto) : DbTransactionInterceptor
{
    public int Ocorrencias;
    public override ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction t,
        TransactionEventData e, InterceptionResult result, CancellationToken ct = default)
    {
        if (ponto == "antes") { Ocorrencias++; throw new IOException("Teste pre-commit"); }
        return ValueTask.FromResult(result);
    }
    public override Task TransactionCommittedAsync(DbTransaction t, TransactionEndEventData e, CancellationToken ct = default)
    {
        if (ponto == "depois") { Ocorrencias++; throw new IOException("Teste pos-commit"); }
        return Task.CompletedTask;
    }
}
internal sealed class FalhaSegundoSave : SaveChangesInterceptor
{
    public int Chamadas;
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData e, InterceptionResult<int> result, CancellationToken ct = default)
    {
        if (++Chamadas == 2) throw new IOException("Teste entre UPDATE e INSERT");
        return ValueTask.FromResult(result);
    }
}
