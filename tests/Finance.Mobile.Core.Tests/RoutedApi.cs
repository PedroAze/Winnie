using System.Net;
using System.Net.Http.Json;
using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Tests;

/// <summary>
/// A signed-in <see cref="AssistantClient"/> whose answers are chosen by the end of the request path.
/// A path with no answer gets 404, so a test fails loudly if the code calls something unexpected.
/// </summary>
internal sealed class RoutedApi : HttpMessageHandler
{
    private sealed class SignedIn : ITokenStore
    {
        public Tokens? Read() => new("access", "refresh");
        public void Save(Tokens tokens) { }
        public void Clear() { }
    }

    private readonly List<(string PathEnd, Func<HttpResponseMessage> Respond)> routes = [];

    /// <summary>Path and query of every request, in order.</summary>
    public List<string> Calls { get; } = [];

    public List<HttpMethod> Methods { get; } = [];

    /// <summary>Body of every request ("" when there is none), in order.</summary>
    public List<string> Bodies { get; } = [];

    /// <summary>Authorization header of every request (null when there is none), in order.</summary>
    public List<string?> Authorizations { get; } = [];

    public AssistantClient Client { get; }

    public RoutedApi() =>
        Client = new AssistantClient(
            new HttpClient(this) { BaseAddress = new Uri("https://local.test/api/assistant/") },
            new Session(new SignedIn()));

    public RoutedApi Answer(string pathEnd, object body) =>
        Respond(pathEnd, () => new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(body) });

    public RoutedApi Fail(string pathEnd, HttpStatusCode status) =>
        Respond(pathEnd, () => new HttpResponseMessage(status));

    public RoutedApi Respond(string pathEnd, Func<HttpResponseMessage> respond)
    {
        routes.Add((pathEnd, respond));
        return this;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        Calls.Add(request.RequestUri.PathAndQuery);
        Methods.Add(request.Method);
        Authorizations.Add(request.Headers.Authorization?.ToString());
        // The client disposes each request after sending it, so the body is read while it arrives.
        Bodies.Add(request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken));
        // The last matching route wins, so a test can override a shared answer.
        var route = routes.LastOrDefault(x => path.EndsWith(x.PathEnd, StringComparison.Ordinal));
        return route.Respond?.Invoke() ?? new HttpResponseMessage(HttpStatusCode.NotFound);
    }
}
