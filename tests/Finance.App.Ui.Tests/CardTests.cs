using Finance.App.Ui.Components;

namespace Finance.App.Ui.Tests;

public class CardTests : BunitContext
{
    [Fact]
    public void ShowsTitleAndContent()
    {
        var card = Render<Card>(p => p
            .Add(x => x.Title, "Contas")
            .AddChildContent("<p>Nubank</p>"));

        Assert.Equal("Contas", card.Find("h2").TextContent);
        Assert.Equal("Nubank", card.Find("p").TextContent);
    }

    [Fact]
    public void WithoutTitleRendersNoHeading()
    {
        var card = Render<Card>(p => p.AddChildContent("<p>Nubank</p>"));

        Assert.Empty(card.FindAll("h2"));
    }
}
