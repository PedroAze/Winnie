using Finance.App.Ui.Components;

namespace Finance.App.Ui.Tests;

public class PrimaryButtonTests : BunitContext
{
    [Fact]
    public void ClickRunsTheAction()
    {
        var clicks = 0;
        var button = Render<PrimaryButton>(p => p
            .Add(x => x.Text, "Entrar")
            .Add(x => x.OnClick, () => clicks++));

        button.Find("button").Click();

        Assert.Equal(1, clicks);
    }

    [Fact]
    public void WhileTheActionRunsTheButtonIsDisabledAndIgnoresASecondTap()
    {
        var pending = new TaskCompletionSource();
        var calls = 0;
        var button = Render<PrimaryButton>(p => p
            .Add(x => x.Text, "Entrar")
            .Add(x => x.BusyText, "Entrando...")
            .Add(x => x.OnClick, () => { calls++; return pending.Task; }));

        button.Find("button").Click();

        Assert.True(button.Find("button").HasAttribute("disabled"));
        Assert.Equal("Entrando...", button.Find("button").TextContent.Trim());
        Assert.Equal("true", button.Find("button").GetAttribute("aria-busy"));
        // A real browser drops taps on a disabled button; bUnit still dispatches the event,
        // which proves the guard inside the component and not only the attribute.
        button.Find("button").Click();
        Assert.Equal(1, calls);

        pending.SetResult();
        button.WaitForAssertion(() => Assert.False(button.Find("button").HasAttribute("disabled")));
        Assert.Equal("Entrar", button.Find("button").TextContent.Trim());
    }

    [Fact]
    public void AFailedActionStillReleasesTheButton()
    {
        var button = Render<PrimaryButton>(p => p
            .Add(x => x.Text, "Entrar")
            .Add(x => x.OnClick, () => Task.FromException(new HttpRequestException())));

        Assert.ThrowsAny<Exception>(() => button.Find("button").Click());

        Assert.False(button.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void DisabledParameterDisablesTheButton()
    {
        var button = Render<PrimaryButton>(p => p
            .Add(x => x.Text, "Entrar")
            .Add(x => x.Disabled, true));

        Assert.True(button.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void BusyFromThePageDisablesAndShowsTheBusyText()
    {
        var button = Render<PrimaryButton>(p => p
            .Add(x => x.Text, "Entrar")
            .Add(x => x.BusyText, "Entrando...")
            .Add(x => x.Busy, true));

        Assert.True(button.Find("button").HasAttribute("disabled"));
        Assert.Equal("Entrando...", button.Find("button").TextContent.Trim());
    }

    [Fact]
    public void SubmitTypeIsRenderedForForms()
    {
        var button = Render<PrimaryButton>(p => p.Add(x => x.Text, "Entrar").Add(x => x.Type, "submit"));

        Assert.Equal("submit", button.Find("button").GetAttribute("type"));
    }
}
