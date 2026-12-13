using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public class AmountTextTests
{
    [Theory]
    [InlineData("1234.56", "BRL", "1.234,56 BRL")]
    [InlineData("-52.9", "BRL", "-52,90 BRL")]
    [InlineData("0", "USD", "0,00 USD")]
    [InlineData("1234567890.12", "BRL", "1.234.567.890,12 BRL")]
    public void FormatsInBrazilianStyleWithTheCurrencyCode(string amount, string currency, string expected) =>
        Assert.Equal(expected, AmountText.Format(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture), currency));

    [Fact]
    public void RoundsToCentsOnlyForDisplay() =>
        Assert.Equal("10,01 BRL", AmountText.Format(10.005m, "BRL"));

    [Theory]
    [InlineData("1234.56")]
    [InlineData("-52.90")]
    public void HiddenAmountShowsOnlyTheMask(string amount)
    {
        var text = AmountText.Format(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture), "BRL", hidden: true);

        Assert.Equal(AmountText.Mask, text);
        Assert.DoesNotContain("BRL", text);
    }
}
