using Finance.App.Ui.Components;
using Finance.App.Ui.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.App.Ui.Tests;

public class SessionNavigationTests : BunitContext
{
    private readonly FakeApi api;

    public SessionNavigationTests() => api = FakeApi.AddTo(this);

    private string CurrentPath => new Uri(Services.GetRequiredService<NavigationManager>().Uri).AbsolutePath;

    [Fact]
    public void WithoutSessionTheScreenGoesToLoginAndShowsNothing()
    {
        var screen = Render<RequireSession>(p => p.AddChildContent("<p id='private'>dados</p>"));

        Assert.Equal(Routes.Login, CurrentPath);
        Assert.Empty(screen.FindAll("#private"));
    }

    [Fact]
    public void WithSessionTheScreenIsShown()
    {
        api.SignIn();

        var screen = Render<RequireSession>(p => p.AddChildContent("<p id='private'>dados</p>"));

        Assert.Single(screen.FindAll("#private"));
    }

    [Fact]
    public void SignOutEndsTheSessionAndReturnsToLogin()
    {
        api.SignIn();
        api.Respond = request => request.RequestUri!.AbsolutePath.EndsWith("local-connections")
            ? FakeApi.Json(Array.Empty<object>())
            : FakeApi.Status(request.RequestUri.AbsolutePath.EndsWith("/auth/logout")
                ? System.Net.HttpStatusCode.OK
                : System.Net.HttpStatusCode.NotFound);
        var home = Render<Home>();

        home.Find("button.sign-out").Click();

        home.WaitForAssertion(() => Assert.Equal(Routes.Login, CurrentPath));
        Assert.Null(api.Session.Current);
        Assert.Contains(api.Paths, path => path.EndsWith("/auth/logout"));
    }

    [Fact]
    public void SignOutStillEndsTheLocalSessionWhenTheApiIsOutOfReach()
    {
        api.SignIn();
        api.Respond = _ => throw new HttpRequestException();
        var home = Render<Home>();

        home.Find("button.sign-out").Click();

        home.WaitForAssertion(() => Assert.Equal(Routes.Login, CurrentPath));
        Assert.Null(api.Session.Current);
        Assert.True(api.Session.RevocationPending);
    }
}
