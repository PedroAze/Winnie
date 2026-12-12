using System.Net.Http.Json;
using System.Text.Json;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
namespace Finance.Api.Tests.Assistente;

public class RevisaoIsolamentoTests
{
    [Theory]
    [InlineData("/api/assistant/pending-reviews")]
    [InlineData("/api/assistant/pending-reviews/11111111-1111-1111-1111-111111111111")]
    [InlineData("/api/assistant/transactions/11111111-1111-1111-1111-111111111111")]
    public async Task RevisaoExigeAutenticacao(string rota)
    {
        using var banco = new AssistenteFixture();
        using var api = new ApiAssistenteCenario(banco);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.GetAsync(rota)).StatusCode);
    }

    private static object Dados(string valor = "12.34", string data = "2026-10-03") => new { amount = valor, currency = "BRL", type = "outflow", date = data, category = "food", source = "Mercado", description = "Compra de teste" };

    private static async Task<Guid> Semear(ApiAssistenteCenario api, AssistenteFixture banco, PessoaTeste pessoa)
    {
        await using var db = banco.Context();
        var idPessoa = (await db.Users.SingleAsync(x => x.Email == pessoa.Email)).Id;
        var instalacao = new Installation(Guid.NewGuid(), idPessoa);
        var obs = new CapturedNotification(Guid.NewGuid(), idPessoa, instalacao.Id, Guid.NewGuid(), "bradesco", "fixture.sintetica", banco.Relogio.GetUtcNow(), banco.Relogio.GetUtcNow(), Guid.NewGuid().ToString("N"));
        obs.AwaitReview("formato_nao_validado");
        db.Installations.Add(instalacao); db.CapturedNotifications.Add(obs);
        using var scope = api.Factory.Services.CreateScope();
        var protecao = scope.ServiceProvider.GetRequiredService<NotificationTextProtector>();
        db.Entry(obs).Property<string?>("ProtectedText").CurrentValue = protecao.Protect(idPessoa, obs.Id, "EVIDENCIA_SINTETICA");
        await db.SaveChangesAsync();
        return obs.Id;
    }

    private static async Task<HttpResponseMessage> Enviar(HttpClient client, HttpMethod method, string url, object? dados = null, string? etag = null)
    {
        using var request = new HttpRequestMessage(method, url);
        if (dados is not null) request.Content = JsonContent.Create(dados);
        if (etag is not null) request.Headers.TryAddWithoutValidation("If-Match", etag);
        return await client.SendAsync(request);
    }

    [Fact]
    public async Task DuasPessoasNaoLeemNemAlteramDadosAlheios()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        using var bia = await api.PrepararPessoa(banco.PessoaB, banco, "Bia");
        var id = await Semear(api, banco, banco.PessoaA);
        var antes = await ana.GetAsync($"/api/assistant/pending-reviews/{id}");
        var etag = antes.Headers.ETag!.ToString();
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistant/pending-reviews/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Enviar(bia, HttpMethod.Delete, $"/api/assistant/pending-reviews/{id}", etag: etag)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Enviar(bia, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", Dados(), etag)).StatusCode);
        var depois = await ana.GetAsync($"/api/assistant/pending-reviews/{id}");
        Assert.Equal(etag, depois.Headers.ETag!.ToString());
        Assert.Equal(await antes.Content.ReadAsStringAsync(), await depois.Content.ReadAsStringAsync());
        var lista = await bia.GetFromJsonAsync<JsonElement>("/api/assistant/pending-reviews");
        Assert.Equal(0, lista.GetProperty("items").GetArrayLength());
        var confirmado = await Enviar(ana, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", Dados(), etag);
        Assert.Equal(HttpStatusCode.OK, confirmado.StatusCode);
        var m = await confirmado.Content.ReadFromJsonAsync<JsonElement>();
        var mid = m.GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistant/transactions/{mid}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Enviar(bia, HttpMethod.Put, $"/api/assistant/transactions/{mid}", Dados("200"), confirmado.Headers.ETag!.ToString())).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Enviar(bia, HttpMethod.Delete, $"/api/assistant/transactions/{mid}", etag: confirmado.Headers.ETag!.ToString())).StatusCode);
        var proprio = await ana.GetFromJsonAsync<JsonElement>($"/api/assistant/transactions/{mid}");
        Assert.Equal("12.34", proprio.GetProperty("amount").GetString());
    }

    [Fact]
    public async Task RevisaoRejeitaInvalidosEConflitoSemMutarELimpaEvidencia()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        var id = await Semear(api, banco, banco.PessoaA);
        var consulta = await client.GetAsync($"/api/assistant/pending-reviews/{id}");
        var etag = consulta.Headers.ETag!.ToString();
        Assert.Equal((HttpStatusCode)428, (await Enviar(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", Dados())).StatusCode);
        foreach (var valor in new[] { "0", "-1", "0.001", "79228162514264337593543950335.01", "1e2" })
            Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Enviar(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", Dados(valor), etag)).StatusCode);
        var intacto = await client.GetAsync($"/api/assistant/pending-reviews/{id}");
        Assert.Equal(etag, intacto.Headers.ETag!.ToString());
        Assert.Equal(await consulta.Content.ReadAsStringAsync(), await intacto.Content.ReadAsStringAsync());
        var resposta = await Enviar(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", Dados(), etag);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var movimento = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        var mid = movimento.GetProperty("id").GetGuid();
        var versaoInicial = resposta.Headers.ETag!.ToString();
        var corrigido = await Enviar(client, HttpMethod.Put, $"/api/assistant/transactions/{mid}", Dados("10", "2026-09-30"), versaoInicial);
        Assert.Equal(HttpStatusCode.OK, corrigido.StatusCode);
        Assert.NotEqual(versaoInicial, corrigido.Headers.ETag!.ToString());
        Assert.Equal(HttpStatusCode.PreconditionFailed, (await Enviar(client, HttpMethod.Put, $"/api/assistant/transactions/{mid}", Dados("999"), versaoInicial)).StatusCode);
        await using (var db = banco.Context())
        {
            var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync(x => x.Id == id);
            Assert.Null(db.Entry(obs).Property<string?>("ProtectedText").CurrentValue);
            var salvo = await db.PersonalTransactions.IgnoreQueryFilters().SingleAsync();
            Assert.Equal(10m, salvo.ToDomain().Amount);
            Assert.Equal(new DateOnly(2026, 9, 30), salvo.Date);
        }
        Assert.Equal(HttpStatusCode.NoContent, (await Enviar(client, HttpMethod.Delete, $"/api/assistant/transactions/{mid}", etag: corrigido.Headers.ETag!.ToString())).StatusCode);
        await using var depois = banco.Context();
        Assert.Empty(await depois.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
        Assert.Equal("deleted", (await depois.CapturedNotifications.IgnoreQueryFilters().SingleAsync()).Status);
    }

    [Fact]
    public async Task ExpiracaoImpedeConfirmacaoEApagaTexto()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        var id = await Semear(api, banco, banco.PessoaA);
        banco.Relogio.Avancar(TimeSpan.FromDays(30));
        using var renovado = await api.Entrar(banco.PessoaA);
        Assert.Equal(HttpStatusCode.Gone, (await renovado.GetAsync($"/api/assistant/pending-reviews/{id}")).StatusCode);
        await using var db = banco.Context();
        var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
        Assert.Equal("expired", obs.Status);
        Assert.Null(db.Entry(obs).Property<string?>("ProtectedText").CurrentValue);
        Assert.Empty(await db.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
    }

    [Fact]
    public async Task DuasConfirmacoesConcorrentesNaoCriamDuasMovimentacoes()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        var id = await Semear(api, banco, banco.PessoaA);
        var consulta = await client.GetAsync($"/api/assistant/pending-reviews/{id}");
        var etag = consulta.Headers.ETag!.ToString();
        var respostas = await Task.WhenAll(
            Enviar(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", Dados(), etag),
            Enviar(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", Dados(), etag));
        Assert.Single(respostas, x => x.StatusCode == HttpStatusCode.OK);
        Assert.All(respostas.Where(x => x.StatusCode != HttpStatusCode.OK), x => Assert.Contains(x.StatusCode, new[] { HttpStatusCode.PreconditionFailed, HttpStatusCode.NotFound }));
        await using var db = banco.Context();
        Assert.Single(await db.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
    }

    [Fact]
    public async Task DescartarRemoveTextoENaoCriaRegistro()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        var id = await Semear(api, banco, banco.PessoaA);
        var consulta = await client.GetAsync($"/api/assistant/pending-reviews/{id}");
        Assert.Equal(HttpStatusCode.NoContent, (await Enviar(client, HttpMethod.Delete, $"/api/assistant/pending-reviews/{id}", etag: consulta.Headers.ETag!.ToString())).StatusCode);
        await using var db = banco.Context();
        var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
        Assert.Equal("discarded", obs.Status);
        Assert.Null(db.Entry(obs).Property<string?>("ProtectedText").CurrentValue);
        Assert.Empty(await db.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
    }

    [Fact]
    public async Task ManutencaoExpiraTextoSemDependerDeConsultaDaPessoa()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        await Semear(api, banco, banco.PessoaA);
        banco.Relogio.Avancar(TimeSpan.FromDays(30));
        var service = api.Factory.Services.GetServices<Microsoft.Extensions.Hosting.IHostedService>().OfType<PendingReviewExpirationService>().Single();
        Assert.Equal(1, await service.ExpireBatchAsync(CancellationToken.None));
        await using var db = banco.Context();
        var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
        Assert.Equal("expired", obs.Status);
        Assert.Null(db.Entry(obs).Property<string?>("ProtectedText").CurrentValue);
    }

    [Fact]
    public async Task PerdaDeChaveNaoApagaNemReinterpretaEvidencia()
    {
        using var banco = new AssistenteFixture();
        Guid id;
        string textoProtegido;
        using (var api = new ApiAssistenteCenario(banco))
        {
            using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
            id = await Semear(api, banco, banco.PessoaA);
            await using var db = banco.Context();
            var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
            textoProtegido = db.Entry(obs).Property<string?>("ProtectedText").CurrentValue!;
            Assert.DoesNotContain("EVIDENCIA_SINTETICA", textoProtegido);
        } // A fixture remove o keyring temporario deste host.
        using var semChave = new ApiAssistenteCenario(banco);
        using var novoLogin = await semChave.Entrar(banco.PessoaA);
        var response = await novoLogin.GetAsync($"/api/assistant/pending-reviews/{id}");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain("EVIDENCIA_SINTETICA", await response.Content.ReadAsStringAsync());
        await using var intacto = banco.Context();
        var registro = await intacto.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
        Assert.Equal("pending", registro.Status);
        Assert.Equal(textoProtegido, intacto.Entry(registro).Property<string?>("ProtectedText").CurrentValue);
    }
}
