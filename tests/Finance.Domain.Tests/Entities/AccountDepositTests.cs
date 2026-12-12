using Finance.Domain.Entities;

namespace Finance.Domain.Tests.Entities;

public class AccountDepositTests
{
    public static TheoryData<decimal> ValidAmounts => new()
    {
        100m, 10.000m, 1_000_000_000m
    };

    [Theory]
    [MemberData(nameof(ValidAmounts))]
    [Trait("Cenario", "US2-AC01")]
    [Trait("Cenario", "US2-AC07")]
    [Trait("Cenario", "US2-AC09")]
    public void DepositWithAValidAmountIncreasesTheBalance(decimal amount)
    {
        var account = new Account("Ana");
        account.Deposit(amount);
        Assert.Equal(amount, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }

    [Fact]
    [Trait("Cenario", "US2-AC02")]
    public void RepeatedDepositsAccumulateTheBalance()
    {
        var account = new Account("Ana");
        account.Deposit(100m);
        account.Deposit(25.50m);
        Assert.Equal(125.50m, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }

    [Fact]
    [Trait("Cenario", "US2-AC04")]
    public void DepositOfTenthsStaysExact()
    {
        var account = new Account("Ana");
        account.Deposit(0.10m);
        account.Deposit(0.20m);
        Assert.Equal(0.30m, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }

    [Fact]
    [Trait("Cenario", "US2-AC08")]
    public void DepositOnANamesakeAccountDoesNotChangeTheOther()
    {
        var account = new Account("Ana Silva");
        var another = new Account("Ana Silva");
        account.Deposit(50m);
        Assert.Equal(50m, account.Balance);
        Assert.Equal(0m, another.Balance);
        Assert.Equal("Ana Silva", account.Holder);
        Assert.Equal("Ana Silva", another.Holder);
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
    [Trait("Cenario", "US2-AC03")]
    [Trait("Cenario", "US2-AC05")]
    [Trait("Fronteira", "N12")]
    public void DepositWithAnInvalidAmountIsRejectedWithoutChangingState(decimal balance, decimal amount)
    {
        var account = new Account("Ana");
        if (balance > 0m)
            account.Deposit(balance);
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(amount));
        Assert.Equal("amount", error.ParamName);
        Assert.Equal(balance, account.Balance);
        Assert.Equal("Ana", account.Holder);
    }
}