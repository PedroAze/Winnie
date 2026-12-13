using Finance.App.Ui.Components;

namespace Finance.App.Ui.Tests;

public class AmountRowTests : BunitContext
{
    [Theory]
    [InlineData("100", "positive")]
    [InlineData("-52.90", "negative")]
    [InlineData("0", "neutral")]
    public void ColorFollowsTheSignOfTheAmount(string amount, string expectedClass)
    {
        var row = Render<AmountRow>(p => p
            .Add(x => x.Label, "Saldo")
            .Add(x => x.Amount, decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture)));

        Assert.Contains(expectedClass, row.Find(".amount-row > span:last-child").ClassList);
    }

    // The color alone would tell an observer whether money went in or out.
    [Fact]
    public void HiddenAmountIsNeutralEvenWhenNegative()
    {
        var row = Render<AmountRow>(p => p
            .Add(x => x.Label, "Saídas")
            .Add(x => x.Amount, -52.90m)
            .Add(x => x.Hidden, true));

        var amount = row.Find(".amount-row > span:last-child");
        Assert.Contains("neutral", amount.ClassList);
        Assert.Equal("••••", amount.TextContent);
    }
}
