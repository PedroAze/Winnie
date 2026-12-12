using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public class TypedAmountTests
{
    [Theory]
    [InlineData("32,50", "32.50")]
    [InlineData("32.50", "32.50")]
    [InlineData(" 00032,5 ", "32.50")]
    [InlineData("1", "1.00")]
    [InlineData("0,01", "0.01")]
    [InlineData("79228162514264337593543950335", "79228162514264337593543950335.00")]
    [InlineData("792281625142643375935439503.35", "792281625142643375935439503.35")]
    public void ConvertsWithoutLosingCents(string text, string expected)
    {
        Assert.True(TypedAmount.TryParse(text, out var result));
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("0")]
    [InlineData("-1,00")]
    [InlineData("+1")]
    [InlineData("0,001")]
    [InlineData("1.234,56")]
    [InlineData("1,234.56")]
    [InlineData("1e2")]
    [InlineData("R$ 10,00")]
    [InlineData("1 000")]
    [InlineData("1,")]
    [InlineData(",50")]
    [InlineData("79228162514264337593543950336")]
    [InlineData("7922816251426433759354395033,51")]
    public void RejectsAmbiguousOrInexactInput(string? text)
    {
        Assert.False(TypedAmount.TryParse(text, out var result));
        Assert.Equal("", result);
    }
}
