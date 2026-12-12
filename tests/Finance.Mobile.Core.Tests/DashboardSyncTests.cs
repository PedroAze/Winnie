using System.Net;
using System.Net.Http.Json;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class DashboardSyncTests
{
    private sealed class Store : ITokenStore
    {
        public Tokens? Read() => new("teste", "refresh");
        public void Save(Tokens tokens) { }
        public void Clear() { }
    }
    private sealed class Handler(bool incomplete) : HttpMessageHandler
    {
        public List<string> Calls { get; } = [];
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var path = request.RequestUri!.AbsolutePath;
            Calls.Add(path);
            object response;
            if (path.EndsWith("saved-connections"))
                response = new[] { new { id = "banco-1", institution = "Banco 1" }, new { id = "banco-2", institution = "Banco 2" } };
            else if (path.EndsWith("accounts/sync")) response = new { total = 3 };
            else if (path.EndsWith("/accounts"))
                response = new { accounts = path.Contains("banco-1")
                    ? new[] { new { id = "primeira" }, new { id = "falha" }, new { id = "terceira" } }
                    : new[] { new { id = "quarta" } } };
            else if (path.Contains("/falha/"))
            {
                if (!incomplete) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
                response = new { imported = 0, nextPage = "restante" };
            }
            else response = new { imported = 2, nextPage = (string?)null };
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(response) });
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ContinuesOtherAccountsKeepsCountsAndDoesNotReportPartialSuccess(bool incomplete)
    {
        var handler = new Handler(incomplete);
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://local.test/") };
        var service = new DashboardSyncService(new AssistantClient(http, new Session(new Store())));
        var result = await service.SynchronizeAsync();
        Assert.Equal(6, result.NewTransactions);
        Assert.Equal(1, result.Failures);
        Assert.False(result.Succeeded);
        Assert.False(result.Sources[0].Succeeded);
        Assert.True(result.Sources[1].Succeeded);
        Assert.Contains(handler.Calls, x => x.Contains("/terceira/"));
        Assert.Contains(handler.Calls, x => x.Contains("/quarta/"));
    }
}
