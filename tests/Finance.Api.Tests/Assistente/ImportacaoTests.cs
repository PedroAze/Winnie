using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
namespace Finance.Api.Tests.Assistente;
public class ImportacaoTests
{
    private static object Envelope(Guid instalacao, Guid evento, string texto = "Compra sintetica") => new
    {
        instalacaoId = instalacao, eventoId = evento, banco = "nubank", pacote = "com.nu.production",
        chaveNotificacao = "synthetic-key", postTime = 1L, primeiroRecebimento = "2026-10-04T09:00:00-03:00",
        dataLocalRecebimento = "2026-10-04", titulo = "Teste sintetico", texto
    };
    [Fact] public async Task ReentregaPreservaPendenciaEConflitoNaoSobrescreve()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Pessoa A");
        var instalacao = Guid.NewGuid(); var evento = Guid.NewGuid();
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync($"/api/assistente/instalacoes/{instalacao}", new { origens = new[] { "nubank" }, capturaAtiva = true })).StatusCode);
        var first = await client.PostAsJsonAsync("/api/assistente/observacoes", Envelope(instalacao, evento));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("pendente", (await first.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("estado").GetString());
        for (var i = 0; i < 10; i++) Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/assistente/observacoes", Envelope(instalacao, evento))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/assistente/observacoes", Envelope(instalacao, evento, "Outro texto"))).StatusCode);
        var lista = await client.GetFromJsonAsync<JsonElement>("/api/assistente/pendencias");
        Assert.Single(lista.GetProperty("itens").EnumerateArray());
        var id = lista.GetProperty("itens")[0].GetProperty("id").GetString();
        var detalhe = await client.GetAsync("/api/assistente/pendencias/" + id);
        using var request = new HttpRequestMessage(HttpMethod.Delete, "/api/assistente/pendencias/" + id);
        request.Headers.IfMatch.Add(detalhe.Headers.ETag!);
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(request)).StatusCode);
        var retry = await client.PostAsJsonAsync("/api/assistente/observacoes", Envelope(instalacao, evento));
        Assert.Equal("descartada", (await retry.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("estado").GetString());
    }
    // O app lê esses nomes; um rename de propriedade C# não pode mudá-los sem aviso.
    [Fact]
    public async Task Resposta_da_importacao_mantem_os_nomes_que_o_app_le()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Pessoa A");
        var instalacao = Guid.NewGuid(); var evento = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistente/instalacoes/{instalacao}", new { origens = new[] { "nubank" }, capturaAtiva = true });

        var resposta = await (await client.PostAsJsonAsync("/api/assistente/observacoes", Envelope(instalacao, evento)))
            .Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(evento, resposta.GetProperty("eventoId").GetGuid());
        Assert.NotEqual(Guid.Empty, resposta.GetProperty("observacaoId").GetGuid());
        Assert.Equal(["eventoId", "observacaoId", "estado"], resposta.EnumerateObject().Select(x => x.Name));
    }

    [Fact] public async Task InstalacaoNaoTransfereEntrePessoasENaoCapturaDesativada()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var a = await api.PrepararPessoa(banco.PessoaA, banco, "A"); using var b = await api.PrepararPessoa(banco.PessoaB, banco, "B");
        var id = Guid.NewGuid(); var config = new { origens = new[] { "nubank" }, capturaAtiva = false };
        Assert.Equal(HttpStatusCode.OK, (await a.PutAsJsonAsync($"/api/assistente/instalacoes/{id}", config)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await b.PutAsJsonAsync($"/api/assistente/instalacoes/{id}", config)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await a.PostAsJsonAsync("/api/assistente/observacoes", Envelope(id, Guid.NewGuid()))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await b.PostAsJsonAsync("/api/assistente/observacoes", Envelope(id, Guid.NewGuid()))).StatusCode);
    }
    [Fact] public async Task CorridaDeReenviosCriaSomenteUmaPendencia()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "A");
        var id = Guid.NewGuid(); var evento = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistente/instalacoes/{id}", new { origens = new[] { "nubank" }, capturaAtiva = true });
        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => client.PostAsJsonAsync("/api/assistente/observacoes", Envelope(id, evento))));
        Assert.Single(results, x => x.StatusCode == HttpStatusCode.Created);
        Assert.All(results, x => Assert.True(x.StatusCode is HttpStatusCode.Created or HttpStatusCode.OK));
    }
    [Theory]
    [InlineData("pacote", "outro.app", 403)]
    [InlineData("dataLocalRecebimento", "2026-10-05", 400)]
    [InlineData("estado", "confirmada", 400)]
    [InlineData("eventoRelacionadoId", "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa", 400)]
    public async Task EnvelopeInvalidoNaoCriaPendencia(string campo, string valor, int esperado)
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "A");
        var id = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistente/instalacoes/{id}", new { origens = new[] { "nubank" }, capturaAtiva = true });
        var json = JsonSerializer.SerializeToNode(Envelope(id, Guid.NewGuid()))!;
        json[campo] = valor;
        Assert.Equal(esperado, (int)(await client.PostAsJsonAsync("/api/assistente/observacoes", json)).StatusCode);
        var lista = await client.GetFromJsonAsync<JsonElement>("/api/assistente/pendencias");
        Assert.Empty(lista.GetProperty("itens").EnumerateArray());
    }
}
