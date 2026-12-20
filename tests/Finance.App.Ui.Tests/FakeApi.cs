using System.Net;
using System.Net.Http.Json;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.App.Ui.Tests;

/// <summary>
/// The real AssistantClient and Session over a fake HTTP handler, so page tests go through the same
/// code the app runs and only the network is replaced.
/// </summary>
public sealed class FakeApi : HttpMessageHandler
{
    private sealed class MemoryStore : ITokenStore
    {
        public Tokens? Value;
        public Tokens? Read() => Value;
        public void Save(Tokens value) => Value = value;
        public void Clear() => Value = null;
    }

    public Func<HttpRequestMessage, Task<HttpResponseMessage>> Respond { get; set; } =
        _ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));

    /// <summary>Path and query of every request, in order.</summary>
    public List<string> Paths { get; } = [];

    public Session Session { get; } = new(new MemoryStore());

    public MemoryDisplaySettings Display { get; } = new();

    public FakeBankConnector Connector { get; } = new();

    public static FakeApi AddTo(BunitContext context)
    {
        var api = new FakeApi();
        var client = new AssistantClient(new HttpClient(api) { BaseAddress = new Uri("https://localhost/api/assistant/") }, api.Session);
        context.Services.AddSingleton(api.Session);
        context.Services.AddSingleton(client);
        context.Services.AddSingleton(new SignInService(client));
        context.Services.AddSingleton(new AccountAccessService(client));
        context.Services.AddSingleton(new DashboardLoader(client));
        context.Services.AddSingleton(new MonthlyFlowService(client));
        context.Services.AddSingleton(new HistoryService(client));
        context.Services.AddSingleton(new TransactionReviewService(client));
        context.Services.AddSingleton(new CategoryAnalysisService(client));
        context.Services.AddSingleton(new CategoryRulesService(client));
        context.Services.AddSingleton(new Finance.App.Ui.History.HistoryState());
        context.Services.AddSingleton(new ConnectionsService(client));
        context.Services.AddSingleton(new ProfileService(client));
        context.Services.AddSingleton(new Finance.App.Ui.Connections.ConnectionsState());
        context.Services.AddSingleton<IDisplaySettings>(api.Display);
        context.Services.AddSingleton<IBankConnector>(api.Connector);
        return api;
    }

    public void SignIn() => Session.SignIn(new Tokens("access", "refresh"));

    public static Task<HttpResponseMessage> Tokens() =>
        Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { accessToken = "access", refreshToken = "refresh" })
        });

    public static Task<HttpResponseMessage> Json(object body) =>
        Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(body) });

    public static Task<HttpResponseMessage> Status(HttpStatusCode status) =>
        Task.FromResult(new HttpResponseMessage(status));

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Paths.Add(request.RequestUri!.PathAndQuery);
        return Respond(request);
    }
}
