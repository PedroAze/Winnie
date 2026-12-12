using System.Net;

namespace Finance.Api.Tests.Lab;

public class PageTests
{
    [Theory]
    [InlineData("/", "text/html")]
    [InlineData("/app.js", "text/javascript")]
    [InlineData("/styles.css", "text/css")]
    [Trait("Cenario", "US4-AC01")]
    public async Task PageFilesAreServed(string path, string mediaType)
    {
        using var api = new LabApiScenario();
        var response = await api.Client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(mediaType, response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    [Trait("Cenario", "US4-AC04")]
    public async Task PageOffersOperationsAndANotice()
    {
        using var api = new LabApiScenario();
        var html = await api.Client.GetStringAsync("/");
        Assert.Contains("permanecem após reiniciar", html);
        Assert.DoesNotContain("perdidos ao reiniciar", html);
        foreach (var text in new[] { "Criar conta", "Consultar conta", "Depositar", "Sacar",
            "reiniciar", "100.00", "label", "inputmode=\"decimal\"" })
            Assert.Contains(text, html);
    }

    [Fact]
    public async Task MissingRouteDoesNotReturnThePageHtml()
    {
        using var api = new LabApiScenario();
        var response = await api.Client.GetAsync("/api/nao-existe");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEqual("text/html", response.Content.Headers.ContentType?.MediaType);
    }
}
