using Finance.Domain.Entities;

namespace Finance.Domain.Tests.Entities;

public class AccountCreationTests
{
    [Fact]
    [Trait("Cenario", "US1-AC01")]
    public void ConstructorWithAValidNameStartsWithHolderAndZeroBalance()
    {
        var account = new Account("Ana Silva");

        Assert.Equal("Ana Silva", account.Holder);
        Assert.Equal(0m, account.Balance);
    }

    [Fact]
    [Trait("Cenario", "US1-AC02")]
    public void ConstructorRejectsANullHolder()
    {
        var error = Assert.Throws<ArgumentNullException>(() => new Account(null!));

        Assert.Equal("holder", error.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\r\n")]
    [Trait("Cenario", "US1-AC02")]
    public void ConstructorRejectsABlankHolder(string holder)
    {
        var error = Assert.Throws<ArgumentException>(() => new Account(holder));

        Assert.Equal("holder", error.ParamName);
    }

    [Theory]
    [InlineData("  Ana Silva  ", "Ana Silva")]
    [InlineData("  Ana  Cláudia  ", "Ana  Cláudia")]
    [InlineData("\tAna  Cláudia\r\n", "Ana  Cláudia")]
    [Trait("Cenario", "US1-AC03")]
    [Trait("Cenario", "US1-AC04")]
    public void ConstructorTrimsOnlyTheEnds(string given, string expected)
    {
        var account = new Account(given);

        Assert.Equal(expected, account.Holder);
        Assert.Equal(0m, account.Balance);
    }

    [Fact]
    [Trait("Cenario", "US1-AC05")]
    public void ConstructorWithTheSameNameCreatesIndependentAccounts()
    {
        var first = new Account("Ana Silva");
        var second = new Account("Ana Silva");

        Assert.NotSame(first, second);
        Assert.NotEqual(first, second);
        Assert.Equal(0m, first.Balance);
        Assert.Equal(0m, second.Balance);
    }
}
