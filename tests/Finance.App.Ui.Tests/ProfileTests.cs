using System.Net;
using Finance.App.Ui.Pages;
using Finance.Mobile.Core.Presentation;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.App.Ui.Tests;

public class ProfileTests : BunitContext
{
    private readonly FakeApi api;
    private readonly List<string> saved = [];
    private Func<HttpRequestMessage, Task<HttpResponseMessage>>? load;

    public ProfileTests()
    {
        api = FakeApi.AddTo(this);
        api.SignIn();
        api.Respond = async request =>
        {
            if (!request.RequestUri!.AbsolutePath.EndsWith("assistant/profile")) return await FakeApi.Status(HttpStatusCode.NotFound);
            if (request.Method == HttpMethod.Put)
            {
                saved.Add(await request.Content!.ReadAsStringAsync());
                return await FakeApi.Json(new { displayName = "x" });
            }
            return await (load?.Invoke(request) ?? FakeApi.Json(new { id = Guid.NewGuid(), displayName = "Ana" }));
        };
    }

    private IRenderedComponent<ProfileScreen> RenderLoaded()
    {
        var screen = Render<ProfileScreen>();
        screen.WaitForAssertion(() => Assert.Equal("Ana", screen.Find("#display-name").GetAttribute("value")));
        return screen;
    }

    private static string? Status(IRenderedComponent<ProfileScreen> screen) =>
        screen.FindAll("p.status").SingleOrDefault()?.TextContent;

    [Fact]
    public void TheNameLoadsIntoTheField()
    {
        var screen = RenderLoaded();

        Assert.Null(Status(screen));
        Assert.False(screen.Find("#display-name").HasAttribute("disabled"));
    }

    [Fact]
    public void SavingSendsTheTypedNameAndSaysSo()
    {
        var screen = RenderLoaded();

        screen.Find("#display-name").Input("Ana Maria");
        screen.Find("form").Submit();

        screen.WaitForAssertion(() => Assert.Equal(ProfileService.Saved, Status(screen)));
        Assert.Equal(["{\"displayName\":\"Ana Maria\"}"], saved);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AnEmptyNameIsRefusedWithoutCallingTheApi(string typed)
    {
        var screen = RenderLoaded();

        screen.Find("#display-name").Input(typed);
        screen.Find("form").Submit();

        Assert.Equal(ProfileService.InvalidName, Status(screen));
        Assert.Equal("alert", screen.Find("p.status").GetAttribute("role"));
        Assert.Empty(saved);
    }

    [Fact]
    public void ALoadRefusalShowsTheScreenMessageAndBlocksSaving()
    {
        load = _ => FakeApi.Status(HttpStatusCode.NotFound);

        var screen = Render<ProfileScreen>();

        screen.WaitForAssertion(() => Assert.Equal(ProfileService.LoadFailed, Status(screen)));
        Assert.True(screen.Find("button.primary-button").HasAttribute("disabled"));
        Assert.True(screen.Find("#display-name").HasAttribute("disabled"));
    }

    [Fact]
    public void WithoutConnectionTheUsualOfflineMessageShows()
    {
        load = _ => throw new HttpRequestException("offline");

        var screen = Render<ProfileScreen>();

        screen.WaitForAssertion(() => Assert.Equal(FailureMessage.Offline, Status(screen)));
    }

    [Fact]
    public void HidingValuesIsSavedForEveryScreen()
    {
        var screen = RenderLoaded();
        var box = screen.Find(".switch input");
        Assert.False(box.HasAttribute("checked"));

        box.Change(true);

        Assert.True(api.Display.HideValues);
        box.Change(false);
        Assert.False(api.Display.HideValues);
    }

    [Fact]
    public void TheSwitchStartsFromTheSavedSetting()
    {
        api.Display.HideValues = true;

        var screen = RenderLoaded();

        Assert.True(screen.Find(".switch input").HasAttribute("checked"));
    }

    [Fact]
    public void TheDashboardOpensTheProfile()
    {
        api.Respond = _ => FakeApi.Status(HttpStatusCode.NotFound);
        var home = Render<Home>();

        home.Find("button.profile").Click();

        Assert.Equal(Routes.Profile, new Uri(Services.GetRequiredService<NavigationManager>().Uri).AbsolutePath);
    }
}
