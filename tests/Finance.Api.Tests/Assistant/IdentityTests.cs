using System.Text.Json;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Finance.Infrastructure.Assistant;
using System.Net;
using System.Net.Http.Json;

namespace Finance.Api.Tests.Assistant;

public class IdentityTests
{
    [Fact]
    public async Task SignUpSendsConfirmationAndProfileRequiresLogin()
    {
        using var fixture = new AssistantFixture();
        using var api = new AssistantApiScenario(fixture);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.GetAsync("/api/assistant/profile")).StatusCode);
        var person = fixture.PersonA;
        var response = await api.Client.PostAsJsonAsync("/api/assistant/auth/register", new { email = person.Email, password = person.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(fixture.Emails.Read(person.Email, "confirmacao"));
    }

    [Fact]
    public async Task NormalizedEmailIsUniqueAndLoginRequiresConfirmation()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        var person = fixture.PersonA;
        Assert.Equal(HttpStatusCode.OK, (await api.Client.PostAsJsonAsync("/api/assistant/auth/register", new { email = person.Email, password = person.Password })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistant/auth/login", new { email = person.Email, password = person.Password })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await api.Client.PostAsJsonAsync("/api/assistant/auth/register", new { email = person.Email.ToUpperInvariant(), password = person.Password })).StatusCode);
        Assert.Single(fixture.Emails.Read(person.Email, "confirmacao"));
    }

    private static async Task<JsonElement> Tokens(AssistantApiScenario api, TestPerson person)
    {
        var response = await api.Client.PostAsJsonAsync("/api/assistant/auth/login?useCookies=false", new { email = person.Email, password = person.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).Clone();
    }

    [Fact]
    public async Task LogoutRevokesAccessRefreshAndAllSessions()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        await api.SignUpAndConfirm(fixture.PersonA, fixture);
        var tokens = await Tokens(api, fixture.PersonA);
        Assert.Equal(1800, tokens.GetProperty("expiresIn").GetInt32());
        using var first = api.Factory.CreateClient();
        first.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        using var second = await api.LogIn(fixture.PersonA);
        Assert.Equal(HttpStatusCode.OK, (await first.PutAsJsonAsync("/api/assistant/profile", new { displayName = " Ana " })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await second.GetAsync("/api/assistant/auth/manage/info")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await first.PostAsync("/api/assistant/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await first.GetAsync("/api/assistant/profile")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await second.GetAsync("/api/assistant/auth/manage/info")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistant/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() })).StatusCode);
    }

    [Fact]
    public async Task AccessExpiresIn30MinutesAndRefreshIn7Days()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        await api.SignUpAndConfirm(fixture.PersonA, fixture);
        var tokens = await Tokens(api, fixture.PersonA);
        using var client = api.Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        fixture.Clock.Advance(TimeSpan.FromMinutes(30) + TimeSpan.FromSeconds(1));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/assistant/profile")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await api.Client.PostAsJsonAsync("/api/assistant/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() })).StatusCode);
        fixture.Clock.Advance(TimeSpan.FromDays(7));
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistant/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() })).StatusCode);
    }

    [Fact]
    public async Task RecoveryUsesEmailWithoutReturningTheCodeAndRevokesPreviousTokens()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        await api.SignUpAndConfirm(fixture.PersonA, fixture);
        var tokens = await Tokens(api, fixture.PersonA);
        var response = await api.Client.PostAsJsonAsync("/api/assistant/auth/forgotPassword", new { email = fixture.PersonA.Email });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var code = Assert.Single(fixture.Emails.Read(fixture.PersonA.Email, "recuperacao-codigo"));
        Assert.DoesNotContain(code, await response.Content.ReadAsStringAsync());
        var newOne = "NovaSenha!Ab12345";
        Assert.Equal(HttpStatusCode.OK, (await api.Client.PostAsJsonAsync("/api/assistant/auth/resetPassword", new { email = fixture.PersonA.Email, resetCode = code, newPassword = newOne })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistant/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistant/auth/login", new { email = fixture.PersonA.Email, password = fixture.PersonA.Password })).StatusCode);
        using var client = await api.LogIn(fixture.PersonA with { Password = newOne });
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/assistant/profile")).StatusCode);
    }

    [Fact]
    public async Task FiveFailuresLockTheAccountAndTooManyAttemptsReturn429()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        await api.SignUpAndConfirm(fixture.PersonA, fixture);
        for (var i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistant/auth/login", new { email = fixture.PersonA.Email, password = "Incorreta!1" })).StatusCode);
        var sixth = await api.Client.PostAsJsonAsync("/api/assistant/auth/login", new { email = fixture.PersonA.Email, password = fixture.PersonA.Password });
        Assert.Equal(HttpStatusCode.TooManyRequests, sixth.StatusCode);
        Assert.NotNull(sixth.Headers.RetryAfter);
        using var scope = api.Factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = (await users.FindByEmailAsync(fixture.PersonA.Email))!;
        Assert.True(await users.IsLockedOutAsync(user));
        Assert.InRange((user.LockoutEnd!.Value - DateTimeOffset.UtcNow).TotalMinutes, 4, 5.1);
        // Expires the lockout through Identity's public API instead of waiting five minutes.
        Assert.True((await users.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddSeconds(-1))).Succeeded);
        using var otherHost = new AssistantApiScenario(fixture);
        using var client = await otherHost.LogIn(fixture.PersonA);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/assistant/profile")).StatusCode);
    }

    [Fact]
    public async Task InvalidNameExplainsTheLimitInReadableText()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "Ana");

        var response = await client.PutAsJsonAsync("/api/assistant/profile", new { displayName = " " });

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Informe um nome de 1 a 100 caracteres.", problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task InvalidProfileKeepsTheNameAndCookiesAreNotAccepted()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, " Ana ");
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync("/api/assistant/profile", new { displayName = " " })).StatusCode);
        var profile = await client.GetFromJsonAsync<JsonElement>("/api/assistant/profile");
        Assert.Equal("Ana", profile.GetProperty("displayName").GetString());
        var cookie = await api.Client.PostAsJsonAsync("/api/assistant/auth/login?useCookies=true", new { email = fixture.PersonA.Email, password = fixture.PersonA.Password });
        Assert.Equal(HttpStatusCode.BadRequest, cookie.StatusCode);
        Assert.False(cookie.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task VariantsOfTheSameRouteNeitherBypassTheLimitNorEnableCookies()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        await api.SignUpAndConfirm(fixture.PersonA, fixture);
        var cookies = await api.Client.PostAsJsonAsync("/api/assistant/auth/LOGIN/?useCookies=true", new { email = fixture.PersonA.Email, password = fixture.PersonA.Password });
        Assert.Equal(HttpStatusCode.BadRequest, cookies.StatusCode);
        Assert.False(cookies.Headers.Contains("Set-Cookie"));
        foreach (var route in new[] { "login", "LOGIN", "login/", "LoGiN" })
            Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistant/auth/" + route, new { email = "ausente@example.test", password = "Incorreta!1" })).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await api.Client.PostAsJsonAsync("/api/assistant/auth/Login/", new { email = "ausente@example.test", password = "Incorreta!1" })).StatusCode);
    }
}
