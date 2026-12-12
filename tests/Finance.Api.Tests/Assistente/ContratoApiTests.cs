using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Finance.Api.Tests.Pluggy;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Assistente;

/// <summary>
/// Retrato do contrato JSON com o app: percorre as rotas do assistente e grava, para cada
/// resposta, os caminhos dos campos (ex.: <c>transacoes[].conta.numeroMascarado</c>).
/// </summary>
/// <remarks>
/// Os nomes do JSON muitas vezes vêm do nome de uma variável ou propriedade C#
/// (<c>new { importadas }</c>), então um rename muda o contrato sem erro de compilação.
/// Um refactor interno não pode mudar este arquivo. Uma mudança de contrato de propósito
/// regrava o arquivo (CONTRATO_ATUALIZAR=1) e o diff mostra exatamente o que o app vai ver.
/// </remarks>
public sealed class ContratoApiTests
{
    private const string Base = "/api/assistant";
    private const string OpenFinance = Base + "/open-finance";
    private readonly StringBuilder _retrato = new();

    [Fact]
    public async Task Respostas_mantem_os_campos_que_o_app_le()
    {
        using var banco = new AssistenteFixture();
        var pluggy = new PluggyFake { Transactions = Extrato };
        using var api = new ApiAssistenteCenario(banco, services =>
        {
            services.RemoveAll<IPluggyClient>();
            services.AddSingleton<IPluggyClient>(pluggy);
        });
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");

        var pessoaId = (await Registrar("GET /profile", ana.GetAsync(Base + "/profile"))).GetProperty("id").GetGuid();
        await Registrar("PUT /profile", ana.PutAsJsonAsync(Base + "/profile", new { displayName = "Ana" }));

        await PercorrerCapturaERevisaoAsync(ana);
        await PercorrerOpenFinanceAsync(ana, pluggy, pessoaId);
        await Registrar("problema (404)", ana.GetAsync($"{Base}/pending-reviews/{Guid.NewGuid()}"), HttpStatusCode.NotFound);

        CompararComRetratoGravado(_retrato.ToString());
    }

    private async Task PercorrerCapturaERevisaoAsync(HttpClient ana)
    {
        await Registrar("GET /sources", ana.GetAsync(Base + "/sources"));
        var instalacao = Guid.NewGuid();
        await Registrar("PUT /installations/{id}", ana.PutAsJsonAsync($"{Base}/installations/{instalacao}",
            new { sources = new[] { "nubank" }, captureEnabled = true }));

        await Registrar("POST /notifications", ana.PostAsJsonAsync(Base + "/notifications", Envelope(instalacao)), HttpStatusCode.Created);
        var pendencias = await Registrar("GET /pending-reviews", ana.GetAsync(Base + "/pending-reviews"));
        var pendenciaId = pendencias.GetProperty("items")[0].GetProperty("id").GetString();

        var detalhe = await ana.GetAsync($"{Base}/pending-reviews/{pendenciaId}");
        await Registrar("GET /pending-reviews/{id}", Task.FromResult(detalhe));
        var confirmacao = await EnviarComVersao(ana, HttpMethod.Post, $"{Base}/pending-reviews/{pendenciaId}/confirmation", detalhe.Headers.ETag!,
            new { amount = "12.34", currency = "BRL", type = "outflow", date = "2026-10-03", category = "food" });
        var movimentoId = (await Registrar("POST /pending-reviews/{id}/confirmation", Task.FromResult(confirmacao))).GetProperty("id").GetString();

        var movimento = await ana.GetAsync($"{Base}/transactions/{movimentoId}");
        await Registrar("GET /transactions/{id}", Task.FromResult(movimento));
        await Registrar("PUT /transactions/{id}", EnviarComVersao(ana, HttpMethod.Put, $"{Base}/transactions/{movimentoId}", movimento.Headers.ETag!,
            new { amount = "20.00", currency = "BRL", type = "outflow", date = "2026-10-02", category = "food", source = "Mercado" }));
    }

    private async Task PercorrerOpenFinanceAsync(HttpClient ana, PluggyFake pluggy, Guid pessoaId)
    {
        pluggy.Items.Add(new("item-1", new PluggyConnector("Banco Teste"), "UPDATED", new DateTimeOffset(2026, 9, 30, 0, 0, 0, TimeSpan.Zero), pessoaId.ToString()));
        pluggy.Accounts.Add(new("acc-conta", "BANK", "CHECKING_ACCOUNT", "12345-6", "Conta Corrente", null, 1000m, "item-1", "BRL"));
        pluggy.Accounts.Add(new("acc-cartao", "CREDIT", "CREDIT_CARD", "9876", "Cartao", "Cartao Gold", -80m, "item-1", "BRL"));

        await Registrar("POST /open-finance/connect-token", ana.PostAsJsonAsync(OpenFinance + "/connect-token", new { }));
        var conexaoId = (await Registrar("POST /open-finance/connections",
            ana.PostAsJsonAsync(OpenFinance + "/connections", new { itemId = "item-1" }))).GetProperty("id").GetGuid();
        await Registrar("GET /open-finance/connections", ana.GetAsync(OpenFinance + "/connections"));
        await Registrar("GET /open-finance/saved-connections", ana.GetAsync(OpenFinance + "/saved-connections"));
        await Registrar("GET /open-finance/local-connections", ana.GetAsync(OpenFinance + "/local-connections"));

        await Registrar("POST /open-finance/connections/{id}/accounts/sync",
            ana.PostAsJsonAsync($"{OpenFinance}/connections/{conexaoId}/accounts/sync", new { }));
        var contas = await Registrar("GET /open-finance/connections/{id}/accounts", ana.GetAsync($"{OpenFinance}/connections/{conexaoId}/accounts"));
        var contaIds = contas.GetProperty("accounts").EnumerateArray()
            .ToDictionary(x => x.GetProperty("accountId").GetString()!, x => x.GetProperty("id").GetGuid());

        await Registrar("POST /open-finance/accounts/{id}/transactions/sync",
            ana.PostAsJsonAsync($"{OpenFinance}/accounts/{contaIds["acc-cartao"]}/transactions/sync", new { }));
        await ana.PostAsJsonAsync($"{OpenFinance}/accounts/{contaIds["acc-conta"]}/transactions/sync", new { });
        var transacoes = await Registrar("GET /open-finance/accounts/{id}/transactions",
            ana.GetAsync($"{OpenFinance}/accounts/{contaIds["acc-conta"]}/transactions"));
        var pixId = transacoes.GetProperty("transactions").EnumerateArray()
            .Single(x => x.GetProperty("transactionId").GetString() == "t-pix").GetProperty("id").GetGuid();

        await Registrar("PATCH /open-finance/transactions/{id}/review", ana.PatchAsJsonAsync(
            $"{OpenFinance}/transactions/{pixId}/review", new { review = "confirmed", category = "leisure", personalDescription = "Show" }));

        await PercorrerHistoricoAsync(ana);
        await PercorrerCategoriasAsync(ana);

        await Registrar("POST /open-finance/history/reconciliation", ana.PostAsJsonAsync(OpenFinance + "/history/reconciliation", new { }));
        await Registrar("DELETE /open-finance/connections/{id}", ana.DeleteAsync($"{OpenFinance}/connections/{conexaoId}"), HttpStatusCode.NoContent);
    }

    private async Task PercorrerHistoricoAsync(HttpClient ana)
    {
        const string periodo = "startDate=2026-09-01&endDate=2026-09-30";
        await Registrar("GET /open-finance/history/filter-options", ana.GetAsync(OpenFinance + "/history/filter-options"));
        await Registrar("GET /open-finance/history/transactions", ana.GetAsync($"{OpenFinance}/history/transactions?{periodo}"));
        await Registrar("GET /open-finance/history/category-summary", ana.GetAsync($"{OpenFinance}/history/category-summary?{periodo}"));
        await Registrar("GET /open-finance/history/monthly-summary", ana.GetAsync(OpenFinance + "/history/monthly-summary"));
    }

    private async Task PercorrerCategoriasAsync(HttpClient ana)
    {
        await Registrar("POST /open-finance/history/categories/suggest", ana.PostAsJsonAsync(OpenFinance + "/history/categories/suggest", new { }));
        await Registrar("POST /open-finance/history/merchants/enrich",
            ana.PostAsJsonAsync(OpenFinance + "/history/merchants/enrich", new { }));
        await Registrar("GET /open-finance/history/category-rules", ana.GetAsync(OpenFinance + "/history/category-rules"));
        await Registrar("POST /open-finance/history/category-rules/reapply",
            ana.PostAsJsonAsync(OpenFinance + "/history/category-rules/reapply", new { }));
    }

    // Descrições sem CNPJ: o enriquecimento não chama a BrasilAPI de verdade.
    private static PluggyTransactionsResponse Extrato(string accountId, string? cursor)
    {
        (string Id, int Dia, string Descricao, decimal Valor, string Tipo)[] linhas = accountId == "acc-conta"
            ? [("t-salario", 1, "SALARIO EMPRESA", 1000m, "CREDIT"), ("t-pix", 5, "PIX ENVIADO SHOW", -100m, "DEBIT"),
               ("t-fatura", 10, "PAGAMENTO FATURA CARTAO", -300m, "DEBIT"), ("t-aplicacao", 12, "APLICACAO RDB", -50m, "DEBIT")]
            : [("c-mercado", 6, "MERCADO CENTRAL", 80m, "DEBIT"), ("c-pagamento", 10, "PAGAMENTO RECEBIDO", -300m, "CREDIT")];
        var itens = linhas.Select(x => new PluggyTransaction(x.Id, accountId, new DateTimeOffset(2026, 9, x.Dia, 12, 0, 0, TimeSpan.Zero),
            x.Descricao, x.Valor, "BRL", "POSTED", x.Tipo)).ToList();
        return new(itens.Count, itens, null);
    }

    private static object Envelope(Guid instalacao) => new
    {
        installationId = instalacao, eventId = Guid.NewGuid(), bank = "nubank", package = "com.nu.production",
        notificationKey = "synthetic-key", postTime = 1L, firstReceivedAt = "2026-10-03T09:00:00-03:00",
        localReceivedDate = "2026-10-03", title = "Teste sintetico", text = "Compra sintetica"
    };

    private static Task<HttpResponseMessage> EnviarComVersao(HttpClient client, HttpMethod metodo, string rota, EntityTagHeaderValue versao, object corpo)
    {
        var request = new HttpRequestMessage(metodo, rota) { Content = JsonContent.Create(corpo) };
        request.Headers.IfMatch.Add(versao);
        return client.SendAsync(request);
    }

    private async Task<JsonElement> Registrar(string rota, Task<HttpResponseMessage> chamada, HttpStatusCode esperado = HttpStatusCode.OK)
    {
        using var resposta = await chamada;
        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.True(resposta.StatusCode == esperado, $"{rota}: esperado {(int)esperado}, veio {(int)resposta.StatusCode}. {corpo}");

        _retrato.AppendLine($"{rota} -> {(int)resposta.StatusCode}");
        if (corpo.Length == 0) return default;
        var json = JsonDocument.Parse(corpo).RootElement.Clone();
        var caminhos = new SortedSet<string>(StringComparer.Ordinal);
        ColetarCaminhos(json, "", caminhos);
        foreach (var caminho in caminhos) _retrato.AppendLine("  " + caminho);
        return json;
    }

    private static void ColetarCaminhos(JsonElement elemento, string caminho, SortedSet<string> caminhos)
    {
        if (elemento.ValueKind == JsonValueKind.Object)
        {
            foreach (var propriedade in elemento.EnumerateObject())
            {
                var filho = caminho.Length == 0 ? propriedade.Name : caminho + "." + propriedade.Name;
                caminhos.Add(filho);
                ColetarCaminhos(propriedade.Value, filho, caminhos);
            }
        }
        else if (elemento.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in elemento.EnumerateArray()) ColetarCaminhos(item, caminho + "[]", caminhos);
        }
    }

    private static void CompararComRetratoGravado(string atual, [CallerFilePath] string arquivoDoTeste = "")
    {
        var gravado = Path.Combine(Path.GetDirectoryName(arquivoDoTeste)!, "ContratoApi.txt");
        if (Environment.GetEnvironmentVariable("CONTRATO_ATUALIZAR") == "1") File.WriteAllText(gravado, atual);
        Assert.True(File.Exists(gravado), "Gere o retrato com CONTRATO_ATUALIZAR=1 e revise o arquivo antes de commitar.");
        Assert.Equal(File.ReadAllText(gravado).ReplaceLineEndings(), atual.ReplaceLineEndings());
    }
}
