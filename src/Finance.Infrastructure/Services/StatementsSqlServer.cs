using Finance.Domain.Entities;
using Finance.Infrastructure.Contracts;
using Finance.Infrastructure.Exceptions;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Finance.Infrastructure.Services;
public sealed class StatementsSqlServer(IDbContextFactory<FinanceDbContext> factory)
{
    public Task<StoredStatement?> FindAsync(Guid id, StatementContinuation? continuation,
        CancellationToken ct = default) => AccountsSqlServer.Execute(async () =>
    {
        try { return await Find(id, continuation, ct); }
        catch (Exception e) when (e is ArithmeticException or InvalidCastException)
        { throw new InvalidPersistedStateException(); }
    });
    private async Task<StoredStatement?> Find(Guid id, StatementContinuation? continuation, CancellationToken ct)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var account = await db.Accounts.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (account is null) return null;
        var current = AccountRecordMapper.Restore(account);
        var reference = PersistedMoney.Restore(account.ReferenceBalanceWhole, account.ReferenceBalanceCents);
        if (account.LastSequence < 0 || account.TrackingStartedAt == default ||
            account.TrackingStartedAt.Offset != TimeSpan.Zero ||
            (!account.PartialHistory && reference != 0) ||
            (account.LastSequence == 0 && current.Balance != reference))
            throw new InvalidPersistedStateException();
        var query = db.Movements.AsNoTracking().Where(x => x.AccountId == id);
        MovementRecord? anchor;
        long? before = null;
        if (continuation is not null)
        {
            anchor = await query.SingleOrDefaultAsync(x => x.Id == continuation.Position, ct);
            var last = await query.SingleOrDefaultAsync(x => x.Id == continuation.Before, ct);
            if (anchor is null || last is null || last.Sequence > anchor.Sequence)
                throw new InvalidStatementContinuationException();
            Restore(last);
            before = last.Sequence;
        }
        else if (account.LastSequence == 0)
            return new(id, account.TrackingStartedAt, account.PartialHistory, reference, null, reference, [], null);
        else
        {
            anchor = await query.SingleOrDefaultAsync(x => x.Sequence == account.LastSequence, ct);
            if (anchor is null) throw new InvalidPersistedStateException();
        }
        var position = Restore(anchor);
        if (anchor.Sequence > account.LastSequence) throw new InvalidPersistedStateException();
        var page = query.Where(x => x.Sequence <= anchor.Sequence);
        if (before.HasValue) page = page.Where(x => x.Sequence < before.Value);
        var rows = await page.OrderByDescending(x => x.Sequence).Take(21).ToListAsync(ct);
        // Also validate the extra row used to detect the next page.
        var movements = rows.Select(x => new StoredMovement(x.Id, Restore(x))).ToArray();
        var visible = movements.Take(20).ToArray();
        var next = rows.Count > 20 ? new StatementContinuation(anchor.Id, visible[^1].Id) : null;
        return new(id, account.TrackingStartedAt, account.PartialHistory, reference,
            anchor.Id, position.ResultingBalance, visible, next);
    }
    private static Movement Restore(MovementRecord row)
    {
        try
        {
            if (row.Id == Guid.Empty || row.AccountId == Guid.Empty || row.Sequence <= 0 ||
                row.OccurredAt.Offset != TimeSpan.Zero) throw new InvalidPersistedStateException();
            return new((MovementType)row.Type,
                PersistedMoney.Restore(row.AmountWhole, row.AmountCents),
                PersistedMoney.Restore(row.ResultingBalanceWhole, row.ResultingBalanceCents),
                row.OccurredAt);
        }
        catch (ArgumentException) { throw new InvalidPersistedStateException(); }
    }
}
