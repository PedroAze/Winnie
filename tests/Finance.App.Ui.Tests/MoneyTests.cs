using Finance.App.Ui.Components;

namespace Finance.App.Ui.Tests;

public class MoneyTests : BunitContext
{
    [Fact]
    public void ShowsTheAmountInBrazilianFormat()
    {
        var money = Render<Money>(p => p.Add(x => x.Amount, 1234.56m));

        Assert.Equal("1.234,56 BRL", money.Find(".money").TextContent);
    }

    [Fact]
    public void HiddenAmountNeverReachesTheMarkup()
    {
        var money = Render<Money>(p => p.Add(x => x.Amount, 1234.56m).Add(x => x.Hidden, true));

        Assert.DoesNotContain("1.234", money.Markup);
        Assert.Contains("••••", money.Markup);
    }
}
