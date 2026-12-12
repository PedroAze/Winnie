using Finance.Domain.Entities;
using Finance.Infrastructure.Contracts;
using Finance.Infrastructure.Exceptions;
using Finance.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace Finance.Infrastructure.Services;
public sealed class AccountsSqlServer(IDbContextFactory<FinanceDbContext> factory, TimeProvider clock)
{
    public Task<StoredAccount> CreateAsync(string holder, CancellationToken cancellationToken = default)
    {
        var account = new Account(holder);
        return Execute(async () =>
        {
            await using var db = await factory.CreateDbContextAsync(cancellationToken);
            var stored = new AccountRecord { Id = Guid.NewGuid(), TrackingStartedAt = clock.GetUtcNow().ToUniversalTime() };
            AccountRecordMapper.Update(stored, account);
            db.Accounts.Add(stored);
            await db.SaveChangesAsync(cancellationToken);
            return new StoredAccount(stored.Id, account);
        });
    }
    public Task<StoredAccount?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        Execute(async () =>
        {
            await using var db = await factory.CreateDbContextAsync(cancellationToken);
            var stored = await Read(db, id, cancellationToken);
            return stored is null ? null : new StoredAccount(stored.Id, AccountRecordMapper.Restore(stored));
        });
    public Task<StoredAccount?> ApplyMovementAsync(Guid id, MovementType type, Func<decimal> getAmount,
        CancellationToken cancellationToken = default) => Execute(async () =>
    {
        for (var attempt = 1; attempt <= 5; attempt++)
        {
            await using var db = await factory.CreateDbContextAsync(cancellationToken);
            var stored = await Read(db, id, cancellationToken);
            if (stored is null) return null;
            var account = AccountRecordMapper.Restore(stored);
            var amount = getAmount();
            if (type == MovementType.Deposit) account.Deposit(amount);
            else if (type == MovementType.Withdrawal) account.Withdraw(amount);
            else throw new ArgumentOutOfRangeException(nameof(type));
            // Running out of sequence numbers must not be reported by HTTP as a monetary overflow.
            if (stored.LastSequence < 0 || stored.LastSequence == long.MaxValue)
                throw new InvalidPersistedStateException();
            stored.LastSequence = checked(stored.LastSequence + 1);
            AccountRecordMapper.Update(stored, account);
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                // The INSERT only joins the context after the rowversion check.
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                // If the rollback fails, propagate the failure and do not retry.
                await transaction.RollbackAsync(CancellationToken.None);
                if (attempt == 5) throw new PersistentConcurrencyException();
                continue;
            }
            var movement = new Movement(type, amount, account.Balance, clock.GetUtcNow());
            var (whole, cents) = PersistedMoney.Split(movement.Amount);
            db.Movements.Add(new MovementRecord {
                Id = Guid.NewGuid(), AccountId = id, Sequence = stored.LastSequence,
                Type = (byte)movement.Type, AmountWhole = whole, AmountCents = cents,
                ResultingBalanceWhole = stored.BalanceWhole, ResultingBalanceCents = stored.BalanceCents,
                OccurredAt = movement.OccurredAt
            });
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new StoredAccount(id, account);
        }
        throw new PersistentConcurrencyException();
    });
    private static async Task<AccountRecord?> Read(FinanceDbContext db, Guid id, CancellationToken cancellationToken)
    {
        try { return await db.Accounts.SingleOrDefaultAsync(x => x.Id == id, cancellationToken); }
        catch (Exception error) when (error is OverflowException or InvalidCastException)
        { throw new InvalidPersistedStateException(); }
    }
    internal static async Task<T> Execute<T>(Func<Task<T>> operation)
    {
        try { return await operation(); }
        catch (SqlException error) when (IsUnavailable(error)) { throw new PersistenceUnavailableException(); }
        catch (DbUpdateException error) when (error.InnerException is SqlException sql && IsUnavailable(sql))
        { throw new PersistenceUnavailableException(); }
    }
    // 10053–11001 are Winsock codes and only show up on Windows. On Linux, a refused connection
    // or an unknown host arrives as Number 0 (the client's own network error) with
    // Class 20 (fatal connection failure) — found when the tests first ran in CI on Linux.
    private static bool IsUnavailable(SqlException error) => error.Errors.Cast<SqlError>().Any(item =>
        item.Number is -2 or 2 or 53 or 64 or 233 or 258 or 1205 or 4060 or 18456
            or 10053 or 10054 or 10060 or 10061 or 11001 or 40197 or 40501 or 40613
        || (item.Number == 0 && item.Class >= 20));
}
