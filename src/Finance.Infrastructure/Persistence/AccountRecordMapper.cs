using Finance.Domain.Entities;
using Finance.Infrastructure.Exceptions;
namespace Finance.Infrastructure.Persistence;
internal static class AccountRecordMapper
{
    public static Account Restore(AccountRecord stored)
    {
        try
        {
            if (stored.Id == Guid.Empty) throw new InvalidPersistedStateException();
            return Account.Restore(stored.Holder,
                PersistedMoney.Restore(stored.BalanceWhole, stored.BalanceCents));
        }
        catch (Exception error) when (error is ArgumentException or ArithmeticException)
        { throw new InvalidPersistedStateException(); }
    }
    public static void Update(AccountRecord stored, Account account)
    {
        stored.Holder = account.Holder;
        (stored.BalanceWhole, stored.BalanceCents) = PersistedMoney.Split(account.Balance);
    }
}
