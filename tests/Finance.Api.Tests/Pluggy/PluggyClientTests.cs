using System.Net;
using System.Net.Http.Json;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Finance.Api.Tests.Pluggy;

public sealed class PluggyClientTests
{
    [Fact]
    public async Task ListaItensAutenticaUmaVezEnquantoAChaveContinuaValida()
    {
        var handler = new RespostasPluggyHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://pluggy.test/") };
        var client = new PluggyClient(
            http,
            Options.Create(new PluggyOptions { ClientId = "client", ClientSecret = "secret" }),
            TimeProvider.System,
            NullLogger<PluggyClient>.Instance);

        var first = await client.ListItemsAsync(CancellationToken.None);
        var second = await client.ListItemsAsync(CancellationToken.None);

        Assert.Equal(0, first.Total);
        Assert.Equal(0, second.Total);
        Assert.Equal(1, handler.AuthenticationCalls);
        Assert.Equal(2, handler.ItemCalls);
        Assert.All(handler.ItemRequests, request => Assert.DoesNotContain("secret", request));
        Assert.All(handler.ItemApiKeys, apiKey => Assert.Equal("api-key-1", apiKey));
        Assert.All(handler.AuthorizationHeaders, header => Assert.Equal("Bearer api-key-1", header));
    }

    [Fact]
    public async Task RenovaChaveQuandoPluggyResponde401()
    {
        var handler = new RespostasPluggyHandler { UnauthorizedFirstItemRequest = true };
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://pluggy.test/") };
        var client = new PluggyClient(
            http,
            Options.Create(new PluggyOptions { ClientId = "client", ClientSecret = "secret" }),
            TimeProvider.System,
            NullLogger<PluggyClient>.Instance);

        var result = await client.ListItemsAsync(CancellationToken.None);

        Assert.Equal(0, result.Total);
        Assert.Equal(2, handler.AuthenticationCalls);
        Assert.Equal(2, handler.ItemCalls);
    }

    [Fact]
    public async Task CriaConnectTokenComClientUserIdEApiKey()
    {
        var handler = new RespostasPluggyHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://pluggy.test/") };
        var client = new PluggyClient(
            http,
            Options.Create(new PluggyOptions { ApiKey = "api-key-configurada" }),
            TimeProvider.System,
            NullLogger<PluggyClient>.Instance);

        var result = await client.CreateConnectTokenAsync("pessoa-1", CancellationToken.None);

        Assert.Equal("connect-token", result.AccessToken);
        Assert.Equal("api-key-configurada", handler.ConnectTokenApiKey);
        Assert.Contains("pessoa-1", handler.ConnectTokenBody);
    }

    private sealed class RespostasPluggyHandler : HttpMessageHandler
    {
        public int AuthenticationCalls { get; private set; }
        public int ItemCalls { get; private set; }
        public bool UnauthorizedFirstItemRequest { get; init; }
        public List<string> ItemRequests { get; } = [];
        public List<string?> ItemApiKeys { get; } = [];
        public string? ConnectTokenApiKey { get; private set; }
        public string ConnectTokenBody { get; private set; } = "";
        public List<string?> AuthorizationHeaders { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri!.AbsolutePath == "/auth")
            {
                AuthenticationCalls++;
                return Task.FromResult(Json(HttpStatusCode.OK, new { apiKey = $"api-key-{AuthenticationCalls}" }));
            }

            if (request.RequestUri.AbsolutePath == "/connect_token")
            {
                ConnectTokenApiKey = request.Headers.GetValues("X-API-KEY").SingleOrDefault();
                ConnectTokenBody = request.Content?.ReadAsStringAsync().Result ?? "";
                return Task.FromResult(Json(HttpStatusCode.OK, new { accessToken = "connect-token" }));
            }

            ItemRequests.Add(request.Content is null ? request.RequestUri.ToString() : request.Content.ReadAsStringAsync().Result);
            ItemApiKeys.Add(request.Headers.GetValues("X-API-KEY").SingleOrDefault());
            AuthorizationHeaders.Add(request.Headers.Authorization?.ToString());
            ItemCalls++;
            if (UnauthorizedFirstItemRequest && ItemCalls == 1)
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized));

            return Task.FromResult(Json(HttpStatusCode.OK, new { total = 0, results = Array.Empty<object>() }));
        }

        private static HttpResponseMessage Json(HttpStatusCode status, object value) =>
            new(status) { Content = JsonContent.Create(value) };
    }
}
