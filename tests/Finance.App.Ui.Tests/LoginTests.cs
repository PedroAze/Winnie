using System.Net;
using Finance.App.Ui.Pages;
using Finance.Mobile.Core.Presentation;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.App.Ui.Tests;

public class LoginTests : BunitContext
{
    private readonly FakeApi api;

    // bUnit starts at "/", which is also where a successful login goes; start where the app does.
    public LoginTests()
    {
        api = FakeApi.AddTo(this);
        Services.GetRequiredService<NavigationManager>().NavigateTo(Routes.Login);
    }

    private string CurrentPath => new Uri(Services.GetRequiredService<NavigationManager>().Uri).AbsolutePath;

    private static void Fill(IRenderedComponent<Login> login, string email, string password)
    {
        login.Find("#email").Input(email);
        login.Find("#password").Input(password);
    }

    [Fact]
    public void ValidCredentialsOpenTheHomeScreen()
    {
        api.Respond = _ => FakeApi.Tokens();
        var login = Render<Login>();

        Fill(login, "pessoa@exemplo.com", "senha");
        login.Find("form").Submit();

        login.WaitForAssertion(() => Assert.Equal(Routes.Home, CurrentPath));
        Assert.NotNull(api.Session.Current);
    }

    [Fact]
    public void WrongCredentialsStayOnTheLoginWithAnAnnouncedError()
    {
        api.Respond = _ => FakeApi.Status(HttpStatusCode.Unauthorized);
        var login = Render<Login>();

        Fill(login, "pessoa@exemplo.com", "errada");
        login.Find("form").Submit();

        login.WaitForAssertion(() => Assert.Equal(SignInService.WrongCredentials, login.Find("[role=alert]").TextContent));
        Assert.Null(api.Session.Current);
        Assert.Equal(Routes.Login, CurrentPath);
    }

    [Fact]
    public void EmptyEmailIsReportedWithoutCallingTheApi()
    {
        var login = Render<Login>();

        Fill(login, "", "senha");
        login.Find("form").Submit();

        Assert.Equal(SignInService.EmailRequired, login.Find("[role=alert]").TextContent);
        Assert.Empty(api.Paths);
    }

    [Fact]
    public void WhileSigningInFieldsAndButtonAreDisabled()
    {
        var response = new TaskCompletionSource<HttpResponseMessage>();
        api.Respond = _ => response.Task;
        var login = Render<Login>();

        Fill(login, "pessoa@exemplo.com", "senha");
        login.Find("form").Submit();

        Assert.True(login.Find("#email").HasAttribute("disabled"));
        Assert.True(login.Find("#password").HasAttribute("disabled"));
        Assert.Equal("Entrando...", login.Find("button").TextContent.Trim());

        response.SetResult(new HttpResponseMessage(HttpStatusCode.Unauthorized));
        login.WaitForAssertion(() => Assert.False(login.Find("button").HasAttribute("disabled")));
    }

    [Fact]
    public void ASecondSubmitWhileWaitingSendsOnlyOneRequest()
    {
        var response = new TaskCompletionSource<HttpResponseMessage>();
        api.Respond = _ => response.Task;
        var login = Render<Login>();

        Fill(login, "pessoa@exemplo.com", "senha");
        login.Find("form").Submit();
        login.Find("form").Submit();

        Assert.Single(api.Paths);
    }

    [Fact]
    public void AlreadySignedInSkipsTheLogin()
    {
        api.SignIn();

        Render<Login>();

        Assert.Equal(Routes.Home, CurrentPath);
    }
}
