using Finance.Domain.Exceptions;

namespace Finance.Domain.Entities;

public sealed class Account
{
    public string Holder { get; private set; }
    public decimal Balance { get; private set; }

    public Account(string holder)
    {
        ArgumentNullException.ThrowIfNull(holder);
        if (string.IsNullOrWhiteSpace(holder))
        {
            throw new ArgumentException("The holder must have a name.", nameof(holder));
        }

        Holder = holder.Trim();
        Balance = 0m;
    }
    public static Account Restore(string holder, decimal balance)
    {
        ArgumentNullException.ThrowIfNull(holder);
        if (string.IsNullOrWhiteSpace(holder) || holder != holder.Trim())
            throw new ArgumentException("The stored holder must be trimmed.", nameof(holder));
        var cents = (balance - decimal.Truncate(balance)) * 100m;
        if (balance < 0m || cents != decimal.Truncate(cents))
            throw new ArgumentOutOfRangeException(nameof(balance), "O saldo armazenado é inválido.");
        return new Account(holder) { Balance = balance };
    }

    public void Deposit(decimal amount)
    {
        ValidateAmount(amount);

        var balanceWhole = decimal.Truncate(Balance);
        var amountWhole = decimal.Truncate(amount);
        var fractionSum = (Balance - balanceWhole) + (amount - amountWhole);
        var carry = decimal.Truncate(fractionSum);
        var whole = balanceWhole + amountWhole + carry;
        var fraction = fractionSum - carry;

        Balance = RecomposeExactly(whole, fraction);
    }

    public void Withdraw(decimal amount)
    {
        ValidateAmount(amount);
        if (amount > Balance)
            throw new InsufficientBalanceException();

        var balanceWhole = decimal.Truncate(Balance);
        var amountWhole = decimal.Truncate(amount);
        var whole = balanceWhole - amountWhole;
        var fraction = (Balance - balanceWhole) - (amount - amountWhole);
        if (fraction < 0m)
        {
            whole -= 1m;
            fraction += 1m;
        }

        Balance = RecomposeExactly(whole, fraction);
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "O valor deve ser positivo.");

        // Multiplying only the fraction avoids limiting valid whole amounts.
        var cents = (amount - decimal.Truncate(amount)) * 100m;
        if (cents != decimal.Truncate(cents))
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "O valor não pode conter fração de centavo.");
    }

    private static decimal RecomposeExactly(decimal whole, decimal fraction)
    {
        if (whole == decimal.MaxValue && fraction > 0m)
            throw new OverflowException("The balance would exceed the numeric capacity.");

        // Native addition can round silently near the decimal limit.
        var sum = whole + fraction;
        var actualWhole = decimal.Truncate(sum);
        if (actualWhole != whole || sum - actualWhole != fraction)
            throw new MonetaryPrecisionException();

        return sum;
    }
}
