using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class BankConnectionTests
{
    [Fact]
    public void ThePageOpensTheWidgetWithTheTokenAndWithoutSandbox()
    {
        var page = PluggyConnectPage.Create("token-123");

        Assert.Contains("connectToken: \"token-123\",", page);
        Assert.Contains("includeSandbox: false", page);
        Assert.Contains("https://cdn.pluggy.ai/pluggy-connect/v2.8.2/pluggy-connect.js", page);
        Assert.Contains("window.Winnie.connectionCreated(itemId)", page);
    }

    [Fact]
    public void ATokenCannotBreakOutOfTheScript()
    {
        var page = PluggyConnectPage.Create("\"});alert(1);</script><script>//");

        Assert.DoesNotContain("</script><script>", page);
        Assert.DoesNotContain("\"});alert(1)", page);
    }

    [Theory]
    [InlineData("https://connect.pluggy.ai/oauthCallback.html?itemId=abc-1", "abc-1")]
    [InlineData("https://connect.pluggy.ai/OAUTHCALLBACK.HTML?state=x&itemId=abc-1", "abc-1")]
    [InlineData("https://connect.pluggy.ai/oauthCallback.html?itemId=a%2Bb+c", "a+b c")]
    public void TheCallbackGivesTheItemId(string url, string expected) =>
        Assert.Equal(expected, PluggyConnectPage.CallbackItemId(url));

    [Theory]
    [InlineData(null)]
    [InlineData("not a url")]
    [InlineData("https://bank.example/login?itemId=abc")]
    [InlineData("https://connect.pluggy.ai/oauthCallback.html")]
    [InlineData("https://connect.pluggy.ai/oauthCallback.html?itemId=")]
    [InlineData("https://connect.pluggy.ai/oauthCallback.html?itemid=abc")]
    public void AnyOtherAddressIsNotACallback(string? url) =>
        Assert.Null(PluggyConnectPage.CallbackItemId(url));

    [Fact]
    public async Task TheConnectTokenComesFromTheApi()
    {
        var api = new RoutedApi().Answer("open-finance/connect-token", new { accessToken = "t1" });

        Assert.Equal("t1", await new BankConnectionService(api.Client).CreateConnectTokenAsync());
        Assert.Equal(HttpMethod.Post, api.Methods.Single());
    }

    [Fact]
    public async Task AnEmptyTokenIsAFailure()
    {
        var api = new RoutedApi().Answer("open-finance/connect-token", new { accessToken = "" });

        await Assert.ThrowsAsync<InvalidOperationException>(() => new BankConnectionService(api.Client).CreateConnectTokenAsync());
    }

    [Fact]
    public async Task SavingSendsTheItemId()
    {
        var api = new RoutedApi().Answer("open-finance/connections", new { id = "c1" });

        await new BankConnectionService(api.Client).SaveAsync("item-9");

        Assert.Equal("{\"itemId\":\"item-9\"}", api.Bodies.Single());
        Assert.Equal(HttpMethod.Post, api.Methods.Single());
    }

    [Fact]
    public async Task ARejectedSaveIsThrown()
    {
        var api = new RoutedApi().Fail("open-finance/connections", HttpStatusCode.Forbidden);

        await Assert.ThrowsAsync<ApiFailure>(() => new BankConnectionService(api.Client).SaveAsync("item-9"));
    }
}
