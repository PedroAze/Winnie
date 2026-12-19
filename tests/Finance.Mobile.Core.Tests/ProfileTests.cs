using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class ProfileTests
{
    [Fact]
    public async Task TheNameComesFromTheProfile()
    {
        var api = new RoutedApi().Answer("assistant/profile", new { id = Guid.NewGuid(), displayName = "Ana" });

        Assert.Equal("Ana", await new ProfileService(api.Client).LoadNameAsync());
        Assert.Equal(HttpMethod.Get, api.Methods.Single());
    }

    [Fact]
    public async Task SavingPutsTheNameAsTyped()
    {
        var api = new RoutedApi().Answer("assistant/profile", new { displayName = "Ana" });

        await new ProfileService(api.Client).SaveNameAsync(" Ana ");

        Assert.Equal(HttpMethod.Put, api.Methods.Single());
        Assert.Equal("{\"displayName\":\" Ana \"}", api.Bodies.Single());
    }

    [Fact]
    public async Task ARejectedNameIsAFailureAboutTheFields()
    {
        var api = new RoutedApi().Fail("assistant/profile", HttpStatusCode.BadRequest);

        var failure = await Assert.ThrowsAsync<ApiFailure>(() => new ProfileService(api.Client).SaveNameAsync(""));

        Assert.Equal(HttpStatusCode.BadRequest, failure.Status);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AnEmptyNameIsRefusedBeforeSending(string? name) =>
        Assert.Equal(ProfileService.InvalidName, ProfileService.Check(name));

    [Fact]
    public void TheNameLimitCountsTheTrimmedText()
    {
        Assert.Null(ProfileService.Check("  " + new string('a', 100) + "  "));
        Assert.Equal(ProfileService.InvalidName, ProfileService.Check(new string('a', 101)));
        Assert.Null(ProfileService.Check("A"));
    }

    [Fact]
    public async Task AMissingProfileIsAFailure()
    {
        var api = new RoutedApi().Fail("assistant/profile", HttpStatusCode.NotFound);

        await Assert.ThrowsAsync<ApiFailure>(() => new ProfileService(api.Client).LoadNameAsync());
    }
}
