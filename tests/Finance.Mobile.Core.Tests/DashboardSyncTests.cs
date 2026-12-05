using System.Net;
using System.Net.Http.Json;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Apresentacao;

namespace Finance.Mobile.Core.Tests;

public sealed class DashboardSyncTests
{
    private sealed class Store : ICredenciais
    {
        public Tokens? Ler() => new("teste", "refresh");
        public void Salvar(Tokens tokens) { }
        public void Limpar() { }
    }
    private sealed class Handler(bool incompleta) : HttpMessageHandler
    {
        public List<string> Chamadas { get; } = [];
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var path = request.RequestUri!.AbsolutePath;
            Chamadas.Add(path);
            object response;
            if (path.EndsWith("conexoes-salvas"))
                response = new[] { new { id = "banco-1", instituicao = "Banco 1" }, new { id = "banco-2", instituicao = "Banco 2" } };
            else if (path.EndsWith("contas/sincronizar")) response = new { total = 3 };
            else if (path.EndsWith("/contas"))
                response = new { contas = path.Contains("banco-1")
                    ? new[] { new { id = "primeira" }, new { id = "falha" }, new { id = "terceira" } }
                    : new[] { new { id = "quarta" } } };
            else if (path.Contains("/falha/"))
            {
                if (!incompleta) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
                response = new { importadas = 0, proximaPagina = "restante" };
            }
            else response = new { importadas = 2, proximaPagina = (string?)null };
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(response) });
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ContinuaOutrasContasPreservaContagemENaoDeclaraSucessoParcial(bool incompleta)
    {
        var handler = new Handler(incompleta);
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://local.test/") };
        var service = new DashboardSyncService(new ClienteAssistente(http, new Sessao(new Store())));
        var result = await service.SynchronizeAsync();
        Assert.Equal(6, result.NewTransactions);
        Assert.Equal(1, result.Failures);
        Assert.False(result.Succeeded);
        Assert.False(result.Sources[0].Succeeded);
        Assert.True(result.Sources[1].Succeeded);
        Assert.Contains(handler.Chamadas, x => x.Contains("/terceira/"));
        Assert.Contains(handler.Chamadas, x => x.Contains("/quarta/"));
    }
}
