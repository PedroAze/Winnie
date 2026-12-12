using Finance.Domain.Entities;
namespace Finance.Domain.Tests;

public class AccountRestoreTests
{
    [Theory]
    [InlineData("0")]
    [InlineData("60.25")]
    [InlineData("79228162514264337593543950335")]
    [InlineData("792281625142643375935439503.4")]
    public void RestoresAValidState(string balance)
    {
        var amount = decimal.Parse(balance, System.Globalization.CultureInfo.InvariantCulture);
        var account = Account.Restore("Ana  Cláudia", amount);
        Assert.Equal("Ana  Cláudia", account.Holder);
        Assert.Equal(amount, account.Balance);
        Assert.Equal(0m, new Account("Ana").Balance);
    }
    [Fact] public void RejectsNull() => Assert.Throws<ArgumentNullException>(() => Account.Restore(null!, 0m));
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" Ana")]
    [InlineData("Ana ")]
    public void RejectsANonTrimmedHolder(string holder) =>
        Assert.Throws<ArgumentException>(() => Account.Restore(holder, 0m));
    [Theory]
    [InlineData("-1")]
    [InlineData("0.001")]
    public void RejectsAnInvalidBalance(string balance) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Account.Restore("Ana",
            decimal.Parse(balance, System.Globalization.CultureInfo.InvariantCulture)));
}
