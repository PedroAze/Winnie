using Finance.Domain.Entities;
using Finance.Domain.Exceptions;

namespace Finance.Domain.Tests.Entities;

public class AccountPrecisionTests
{
    public static TheoryData<decimal, decimal, decimal> ExactDeposits => new()
    {
        { 0m, 0.01m, 0.01m },
        { 0.99m, 0.01m, 1m },
        { 0m, decimal.MaxValue, decimal.MaxValue },
        { 792281625142643375935439503.35m, 0.05m, 792281625142643375935439503.40m }
    };

    [Theory]
    [MemberData(nameof(ExactDeposits))]
    [Trait("Fronteira", "N01")]
    [Trait("Fronteira", "N02")]
    [Trait("Fronteira", "N04")]
    [Trait("Fronteira", "N11")]
    public void DepositAtRepresentableBoundariesKeepsTheExactResult(
        decimal balance, decimal amount, decimal expected)
    {
        var account = new Account("Ana");
        if (balance > 0m)
            account.Deposit(balance);
        account.Deposit(amount);
        Assert.Equal(expected, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }

    public static TheoryData<decimal> AmountsAboveCapacity => new() { 1m, 0.01m };

    [Theory]
    [MemberData(nameof(AmountsAboveCapacity))]
    [Trait("Cenario", "US2-AC06")]
    [Trait("Fronteira", "N05")]
    [Trait("Fronteira", "N06")]
    public void DepositAboveCapacityIsRejectedWithoutChangingState(decimal amount)
    {
        var account = new Account("Ana");
        account.Deposit(decimal.MaxValue);
        Assert.Throws<OverflowException>(() => account.Deposit(amount));
        Assert.Equal(decimal.MaxValue, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }

    [Fact]
    [Trait("Fronteira", "N10")]
    public void DepositWithAnInexactResultIsRejectedWithoutChangingState()
    {
        var account = new Account("Ana");
        account.Deposit(792281625142643375935439503.35m);
        Assert.Throws<MonetaryPrecisionException>(() => account.Deposit(0.01m));
        Assert.Equal(792281625142643375935439503.35m, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }
    public static TheoryData<decimal, decimal, decimal> ExactWithdrawals => new()
    {
        { 10m, 0.01m, 9.99m },
        { decimal.MaxValue, 1m, 79228162514264337593543950334m },
        { decimal.MaxValue, decimal.MaxValue, 0m }
    };

    [Theory]
    [MemberData(nameof(ExactWithdrawals))]
    [Trait("Fronteira", "N03")]
    [Trait("Fronteira", "N08")]
    [Trait("Fronteira", "N09")]
    public void WithdrawalAtRepresentableBoundariesKeepsTheExactResult(
        decimal balance, decimal amount, decimal expected)
    {
        var account = new Account("Ana");
        account.Deposit(balance);
        account.Withdraw(amount);
        Assert.Equal(expected, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }

    [Fact]
    [Trait("Fronteira", "N07")]
    public void WithdrawalWithAnInexactResultIsRejectedWithoutChangingState()
    {
        var account = new Account("Ana");
        account.Deposit(decimal.MaxValue);
        Assert.Throws<MonetaryPrecisionException>(() => account.Withdraw(0.01m));
        Assert.Equal(decimal.MaxValue, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }
}