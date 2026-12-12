using Finance.Domain.Entities;
using Finance.Domain.Exceptions;

namespace Finance.Domain.Tests.Entities;

public class AccountWithdrawalTests
{
    public static TheoryData<decimal, decimal, decimal> ValidWithdrawals => new()
    {
        { 100m, 40m, 60m },
        { 100m, 100m, 0m },
        { 25.50m, 0.01m, 25.49m },
        { 100m, 10.000m, 90m },
        { 1_000_000_000m, 1_000_000_000m, 0m }
    };

    [Theory]
    [MemberData(nameof(ValidWithdrawals))]
    [Trait("Cenario", "US3-AC01")]
    [Trait("Cenario", "US3-AC02")]
    [Trait("Cenario", "US3-AC06")]
    [Trait("Cenario", "US3-AC09")]
    [Trait("Cenario", "US3-AC10")]
    [Trait("Fronteira", "N13")]
    public void WithdrawalWithinTheBalanceSubtractsExactly(decimal balance, decimal amount, decimal expected)
    {
        var account = new Account("Ana");
        account.Deposit(balance);
        account.Withdraw(amount);
        Assert.Equal(expected, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }

    public static TheoryData<decimal, decimal> InvalidAmounts
    {
        get
        {
            var cases = new TheoryData<decimal, decimal>();
            foreach (var balance in new[] { 0m, 100m })
            foreach (var amount in new[] { 0m, -0.00m, -10m, -0.01m, 0.001m, 10.005m })
                cases.Add(balance, amount);
            return cases;
        }
    }

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    [Trait("Cenario", "US3-AC05")]
    [Trait("Cenario", "US3-AC08")]
    [Trait("Fronteira", "N12")]
    public void WithdrawalWithAnInvalidAmountIsRejectedBeforeCheckingTheBalance(decimal balance, decimal amount)
    {
        var account = new Account("Ana");
        if (balance > 0m)
            account.Deposit(balance);
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(amount));
        Assert.Equal("amount", error.ParamName);
        Assert.Equal(balance, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }

    public static TheoryData<decimal, decimal> InsufficientBalances => new()
    {
        { 100m, 100.01m }, { 0m, 0.01m }
    };

    [Theory]
    [MemberData(nameof(InsufficientBalances))]
    [Trait("Cenario", "US3-AC03")]
    [Trait("Cenario", "US3-AC04")]
    public void WithdrawalAboveTheBalanceIsRejectedWithoutChangingState(decimal balance, decimal amount)
    {
        var account = new Account("Ana");
        if (balance > 0m)
            account.Deposit(balance);
        Assert.Throws<InsufficientBalanceException>(() => account.Withdraw(amount));
        Assert.Equal(balance, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }

    [Fact]
    [Trait("Cenario", "US3-AC07")]
    public void WithdrawalAfterARejectionUsesTheKeptBalance()
    {
        var account = new Account("Ana");
        account.Deposit(100m);
        Assert.Equal(100m, account.Balance);
        account.Deposit(25.50m);
        Assert.Throws<InsufficientBalanceException>(() => account.Withdraw(200m));
        Assert.Equal(125.50m, account.Balance);
        Assert.Equal("Ana", account.Holder);
        account.Withdraw(40m);
        Assert.Equal(85.50m, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }
}