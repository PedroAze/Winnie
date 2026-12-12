using Finance.Infrastructure.Contracts;
using Finance.Infrastructure.Exceptions;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Services;

public sealed class AccountListingSqlServer(IDbContextFactory<FinanceDbContext> factory)
{
    public const string Collation = "Latin1_General_100_CI_AI_SC";

    public Task<StoredAccountPage> FindAsync(AccountQuery accountQuery, CancellationToken ct = default) =>
        AccountsSqlServer.Execute(async () =>
        {
            await using var db = await factory.CreateDbContextAsync(ct);
            try
            {
                // CHARINDEX keeps %, _, [ and backslash literal. The input is a parameter,
                // while the collation is a constant. nvarchar(max) keeps long holder names.
                var query = accountQuery.Search.Length == 0 ? db.Accounts.AsNoTracking() :
                    db.Accounts.FromSqlInterpolated($"""
                        SELECT * FROM [Accounts]
                        WHERE CHARINDEX({accountQuery.Search}, [Holder] COLLATE Latin1_General_100_CI_AI_SC) > 0
                        """).AsNoTracking();
                var offset = checked((accountQuery.Page - 1) * AccountQuery.PageSize);
                var rows = await query.OrderBy(x => EF.Functions.Collate(x.Holder, Collation))
                    .ThenBy(x => x.Id).Skip(offset).Take(AccountQuery.PageSize + 1).ToListAsync(ct);
                // The sentinel row is validated too: corruption never yields a partial success.
                var accounts = rows.Select(x => new StoredAccount(x.Id, AccountRecordMapper.Restore(x))).ToArray();
                AccountVerification? verification = accountQuery.VerifyId is Guid id
                    ? new(id, await query.AnyAsync(x => x.Id == id, ct)) : null;
                return new StoredAccountPage(accountQuery.Search, accountQuery.Page,
                    accounts.Take(AccountQuery.PageSize).ToArray(),
                    rows.Count > AccountQuery.PageSize, verification);
            }
            catch (Exception e) when (e is ArithmeticException or InvalidCastException)
            {
                throw new InvalidPersistedStateException();
            }
        });
}
