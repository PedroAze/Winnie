using System.Net;
using System.Net.Http.Json;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public class SignInServiceTests
{
    private sealed class MemoryStore : ITokenStore
    {
        public Tokens? Value;
        public Tokens? Read() => Value;
        public void Save(Tokens value) => Value = value;
        public void Clear() => Value = null;
    }

    private sealed class FakeApi(Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        // The client disposes each request after sending it, so the body is read while it arrives.
        public List<string> Bodies { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Bodies.Add(request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken));
            return await respond(request);
        }
    }

    private static (SignInService Service, Session Session, FakeApi Api) Create(Func<HttpRequestMessage, Task<HttpResponseMessage>> respond)
    {
        var api = new FakeApi(respond);
        var session = new Session(new MemoryStore());
        var client = new AssistantClient(new HttpClient(api) { BaseAddress = new Uri("https://localhost/api/assistant/") }, session);
        return (new SignInService(client), session, api);
    }

    private static Task<HttpResponseMessage> Tokens() =>
        Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { accessToken = "access", refreshToken = "refresh" })
        });

    private static Task<HttpResponseMessage> Status(HttpStatusCode status) =>
        Task.FromResult(new HttpResponseMessage(status));

    [Fact]
    public async Task ValidCredentialsStartTheSession()
    {
        var (service, session, _) = Create(_ => Tokens());

        var result = await service.SignIn("pessoa@exemplo.com", "senha");

        Assert.True(result.Succeeded);
        Assert.Null(result.Message);
        Assert.Equal("access", session.Current!.AccessToken);
    }

    [Fact]
    public async Task EmailIsTrimmedButThePasswordIsSentAsTyped()
    {
        var (service, _, api) = Create(_ => Tokens());

        await service.SignIn("  pessoa@exemplo.com ", " senha com espaço ");

        var body = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(api.Bodies.Single());
        Assert.Equal("pessoa@exemplo.com", body!["email"]);
        Assert.Equal(" senha com espaço ", body["password"]);
    }

    [Theory]
    [InlineData(null, "senha", SignInService.EmailRequired)]
    [InlineData("   ", "senha", SignInService.EmailRequired)]
    [InlineData("pessoa@exemplo.com", null, SignInService.PasswordRequired)]
    [InlineData("pessoa@exemplo.com", "", SignInService.PasswordRequired)]
    [InlineData("pessoa@exemplo.com", "   ", SignInService.PasswordRequired)]
    public async Task MissingFieldIsReportedWithoutCallingTheApi(string? email, string? password, string expected)
    {
        var (service, session, api) = Create(_ => Tokens());

        var result = await service.SignIn(email, password);

        Assert.False(result.Succeeded);
        Assert.Equal(expected, result.Message);
        Assert.Empty(api.Bodies);
        Assert.Null(session.Current);
    }

    [Fact]
    public async Task ApiOutOfReachGivesTheConnectionGuidance()
    {
        var (service, session, _) = Create(_ => throw new HttpRequestException());

        var result = await service.SignIn("pessoa@exemplo.com", "senha");

        Assert.Equal(FailureMessage.Offline, result.Message);
        Assert.Null(session.Current);
    }

    // Regression: the old login showed FailureMessage.SessionExpired ("Sua sessão expirou") for a
    // wrong password. On the login, 401 means wrong credentials, unconfirmed email or a locked
    // account; the API answers the same 401 for all three on purpose, so the message covers all.
    [Fact]
    public async Task WrongCredentialsNeverTalkAboutAnExpiredSession()
    {
        var (service, session, _) = Create(_ => Status(HttpStatusCode.Unauthorized));

        var result = await service.SignIn("pessoa@exemplo.com", "senha errada");

        Assert.False(result.Succeeded);
        Assert.Equal(SignInService.WrongCredentials, result.Message);
        Assert.DoesNotContain("expirou", result.Message);
        Assert.Null(session.Current);
    }

    [Fact]
    public async Task TooManyAttemptsAsksToWait()
    {
        var (service, _, _) = Create(_ => Status(HttpStatusCode.TooManyRequests));

        var result = await service.SignIn("pessoa@exemplo.com", "senha");

        Assert.Equal("Muitas tentativas. Aguarde um minuto.", result.Message);
    }
}
