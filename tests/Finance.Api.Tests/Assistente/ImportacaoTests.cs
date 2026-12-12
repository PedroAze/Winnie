using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
namespace Finance.Api.Tests.Assistente;
public class ImportacaoTests
{
    private static object Envelope(Guid instalacao, Guid evento, string texto = "Compra sintetica") => new
    {
        installationId = instalacao, eventId = evento, bank = "nubank", package = "com.nu.production",
        notificationKey = "synthetic-key", postTime = 1L, firstReceivedAt = "2026-10-04T09:00:00-03:00",
        localReceivedDate = "2026-10-04", title = "Teste sintetico", text = texto
    };
    [Fact] public async Task ReentregaPreservaPendenciaEConflitoNaoSobrescreve()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Pessoa A");
        var instalacao = Guid.NewGuid(); var evento = Guid.NewGuid();
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync($"/api/assistant/installations/{instalacao}", new { sources = new[] { "nubank" }, captureEnabled = true })).StatusCode);
        var first = await client.PostAsJsonAsync("/api/assistant/notifications", Envelope(instalacao, evento));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("pending", (await first.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("status").GetString());
        for (var i = 0; i < 10; i++) Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/assistant/notifications", Envelope(instalacao, evento))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/assistant/notifications", Envelope(instalacao, evento, "Outro texto"))).StatusCode);
        var lista = await client.GetFromJsonAsync<JsonElement>("/api/assistant/pending-reviews");
        Assert.Single(lista.GetProperty("items").EnumerateArray());
        var id = lista.GetProperty("items")[0].GetProperty("id").GetString();
        var detalhe = await client.GetAsync("/api/assistant/pending-reviews/" + id);
        using var request = new HttpRequestMessage(HttpMethod.Delete, "/api/assistant/pending-reviews/" + id);
        request.Headers.IfMatch.Add(detalhe.Headers.ETag!);
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(request)).StatusCode);
        var retry = await client.PostAsJsonAsync("/api/assistant/notifications", Envelope(instalacao, evento));
        Assert.Equal("discarded", (await retry.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("status").GetString());
    }
    // O app lê esses nomes; um rename de propriedade C# não pode mudá-los sem aviso.
    [Fact]
    public async Task Resposta_da_importacao_mantem_os_nomes_que_o_app_le()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Pessoa A");
        var instalacao = Guid.NewGuid(); var evento = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistant/installations/{instalacao}", new { sources = new[] { "nubank" }, captureEnabled = true });

        var resposta = await (await client.PostAsJsonAsync("/api/assistant/notifications", Envelope(instalacao, evento)))
            .Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(evento, resposta.GetProperty("eventId").GetGuid());
        Assert.NotEqual(Guid.Empty, resposta.GetProperty("notificationId").GetGuid());
        Assert.Equal(["eventId", "notificationId", "status"], resposta.EnumerateObject().Select(x => x.Name));
    }

    [Fact] public async Task InstalacaoNaoTransfereEntrePessoasENaoCapturaDesativada()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var a = await api.PrepararPessoa(banco.PessoaA, banco, "A"); using var b = await api.PrepararPessoa(banco.PessoaB, banco, "B");
        var id = Guid.NewGuid(); var config = new { sources = new[] { "nubank" }, captureEnabled = false };
        Assert.Equal(HttpStatusCode.OK, (await a.PutAsJsonAsync($"/api/assistant/installations/{id}", config)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await b.PutAsJsonAsync($"/api/assistant/installations/{id}", config)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await a.PostAsJsonAsync("/api/assistant/notifications", Envelope(id, Guid.NewGuid()))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await b.PostAsJsonAsync("/api/assistant/notifications", Envelope(id, Guid.NewGuid()))).StatusCode);
    }
    [Fact] public async Task CorridaDeReenviosCriaSomenteUmaPendencia()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "A");
        var id = Guid.NewGuid(); var evento = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistant/installations/{id}", new { sources = new[] { "nubank" }, captureEnabled = true });
        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => client.PostAsJsonAsync("/api/assistant/notifications", Envelope(id, evento))));
        Assert.Single(results, x => x.StatusCode == HttpStatusCode.Created);
        Assert.All(results, x => Assert.True(x.StatusCode is HttpStatusCode.Created or HttpStatusCode.OK));
    }
    [Theory]
    [InlineData("package", "outro.app", 403)]
    [InlineData("localReceivedDate", "2026-10-05", 400)]
    [InlineData("status", "confirmed", 400)]
    [InlineData("relatedEventId", "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa", 400)]
    public async Task EnvelopeInvalidoNaoCriaPendencia(string campo, string valor, int esperado)
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "A");
        var id = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistant/installations/{id}", new { sources = new[] { "nubank" }, captureEnabled = true });
        var json = JsonSerializer.SerializeToNode(Envelope(id, Guid.NewGuid()))!;
        json[campo] = valor;
        Assert.Equal(esperado, (int)(await client.PostAsJsonAsync("/api/assistant/notifications", json)).StatusCode);
        var lista = await client.GetFromJsonAsync<JsonElement>("/api/assistant/pending-reviews");
        Assert.Empty(lista.GetProperty("items").EnumerateArray());
    }

    // Um envelope com os nomes antigos (português) ainda pode estar na fila do celular quando a
    // Api for atualizada: ele é recusado com 400, sem criar pendência, e o app o descarta.
    [Fact]
    public async Task Envelope_com_nomes_antigos_e_recusado_sem_criar_pendencia()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "A");
        var id = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistant/installations/{id}", new { sources = new[] { "nubank" }, captureEnabled = true });
        var antigo = new
        {
            instalacaoId = id, eventoId = Guid.NewGuid(), banco = "nubank", pacote = "com.nu.production",
            chaveNotificacao = "synthetic-key", postTime = 1L, primeiroRecebimento = "2026-10-04T09:00:00-03:00",
            dataLocalRecebimento = "2026-10-04", titulo = "Teste sintetico", texto = "Compra sintetica",
        };

        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/assistant/notifications", antigo)).StatusCode);
        var lista = await client.GetFromJsonAsync<JsonElement>("/api/assistant/pending-reviews");
        Assert.Empty(lista.GetProperty("items").EnumerateArray());
    }
}
