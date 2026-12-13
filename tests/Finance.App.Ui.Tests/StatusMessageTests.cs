using System.Net;
using Finance.App.Ui.Components;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.App.Ui.Tests;

public class StatusMessageTests : BunitContext
{
    [Fact]
    public void RendersNothingWithoutTextOrError()
    {
        var status = Render<StatusMessage>();

        Assert.Empty(status.Markup.Trim());
    }

    [Fact]
    public void ShowsInformationAsAPoliteStatus()
    {
        var status = Render<StatusMessage>(p => p.Add(x => x.Text, "Dados atualizados."));

        Assert.Equal("status", status.Find("p").GetAttribute("role"));
        Assert.Equal("Dados atualizados.", status.Find("p").TextContent);
    }

    [Fact]
    public void ErrorUsesTheSameWordingAsTheOldAppAndIsAnnounced()
    {
        var status = Render<StatusMessage>(p => p.Add(x => x.Error, new ApiFailure(HttpStatusCode.InternalServerError)));

        Assert.Equal("alert", status.Find("p").GetAttribute("role"));
        Assert.Equal(FailureMessage.Of(new ApiFailure(HttpStatusCode.InternalServerError)), status.Find("p").TextContent);
    }

    [Fact]
    public void TextMarkedAsErrorIsAnnounced()
    {
        var status = Render<StatusMessage>(p => p.Add(x => x.Text, "Informe seu email.").Add(x => x.IsError, true));

        Assert.Equal("alert", status.Find("p").GetAttribute("role"));
        Assert.Contains("error", status.Find("p").ClassList);
    }

    [Fact]
    public void ErrorWinsOverText()
    {
        var status = Render<StatusMessage>(p => p
            .Add(x => x.Text, "Carregando...")
            .Add(x => x.Error, new HttpRequestException()));

        Assert.Equal(FailureMessage.Offline, status.Find("p").TextContent);
    }
}
