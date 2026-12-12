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
    private const string Base = "/api/assistente";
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

        var pessoaId = (await Registrar("GET /perfil", ana.GetAsync(Base + "/perfil"))).GetProperty("id").GetGuid();
        await Registrar("PUT /perfil", ana.PutAsJsonAsync(Base + "/perfil", new { nomeExibicao = "Ana" }));

        await PercorrerCapturaERevisaoAsync(ana);
        await PercorrerOpenFinanceAsync(ana, pluggy, pessoaId);
        await Registrar("problema (404)", ana.GetAsync($"{Base}/pendencias/{Guid.NewGuid()}"), HttpStatusCode.NotFound);

        CompararComRetratoGravado(_retrato.ToString());
    }

    private async Task PercorrerCapturaERevisaoAsync(HttpClient ana)
    {
        await Registrar("GET /origens", ana.GetAsync(Base + "/origens"));
        var instalacao = Guid.NewGuid();
        await Registrar("PUT /instalacoes/{id}", ana.PutAsJsonAsync($"{Base}/instalacoes/{instalacao}",
            new { origens = new[] { "nubank" }, capturaAtiva = true }));

        await Registrar("POST /observacoes", ana.PostAsJsonAsync(Base + "/observacoes", Envelope(instalacao)), HttpStatusCode.Created);
        var pendencias = await Registrar("GET /pendencias", ana.GetAsync(Base + "/pendencias"));
        var pendenciaId = pendencias.GetProperty("itens")[0].GetProperty("id").GetString();

        var detalhe = await ana.GetAsync($"{Base}/pendencias/{pendenciaId}");
        await Registrar("GET /pendencias/{id}", Task.FromResult(detalhe));
        var confirmacao = await EnviarComVersao(ana, HttpMethod.Post, $"{Base}/pendencias/{pendenciaId}/confirmacao", detalhe.Headers.ETag!,
            new { valor = "12.34", moeda = "BRL", tipo = "saida", data = "2026-10-03", categoria = "alimentacao" });
        var movimentoId = (await Registrar("POST /pendencias/{id}/confirmacao", Task.FromResult(confirmacao))).GetProperty("id").GetString();

        var movimento = await ana.GetAsync($"{Base}/movimentacoes/{movimentoId}");
        await Registrar("GET /movimentacoes/{id}", Task.FromResult(movimento));
        await Registrar("PUT /movimentacoes/{id}", EnviarComVersao(ana, HttpMethod.Put, $"{Base}/movimentacoes/{movimentoId}", movimento.Headers.ETag!,
            new { valor = "20.00", moeda = "BRL", tipo = "saida", data = "2026-10-02", categoria = "alimentacao", fonte = "Mercado" }));
    }

    private async Task PercorrerOpenFinanceAsync(HttpClient ana, PluggyFake pluggy, Guid pessoaId)
    {
        pluggy.Items.Add(new("item-1", new PluggyConnector("Banco Teste"), "UPDATED", new DateTimeOffset(2026, 9, 30, 0, 0, 0, TimeSpan.Zero), pessoaId.ToString()));
        pluggy.Accounts.Add(new("acc-conta", "BANK", "CHECKING_ACCOUNT", "12345-6", "Conta Corrente", null, 1000m, "item-1", "BRL"));
        pluggy.Accounts.Add(new("acc-cartao", "CREDIT", "CREDIT_CARD", "9876", "Cartao", "Cartao Gold", -80m, "item-1", "BRL"));

        await Registrar("POST /open-finance/connect-token", ana.PostAsJsonAsync(OpenFinance + "/connect-token", new { }));
        var conexaoId = (await Registrar("POST /open-finance/conexoes",
            ana.PostAsJsonAsync(OpenFinance + "/conexoes", new { itemId = "item-1" }))).GetProperty("id").GetGuid();
        await Registrar("GET /open-finance/conexoes", ana.GetAsync(OpenFinance + "/conexoes"));
        await Registrar("GET /open-finance/conexoes-salvas", ana.GetAsync(OpenFinance + "/conexoes-salvas"));
        await Registrar("GET /open-finance/conexoes-locais", ana.GetAsync(OpenFinance + "/conexoes-locais"));

        await Registrar("POST /open-finance/conexoes/{id}/contas/sincronizar",
            ana.PostAsJsonAsync($"{OpenFinance}/conexoes/{conexaoId}/contas/sincronizar", new { }));
        var contas = await Registrar("GET /open-finance/conexoes/{id}/contas", ana.GetAsync($"{OpenFinance}/conexoes/{conexaoId}/contas"));
        var contaIds = contas.GetProperty("contas").EnumerateArray()
            .ToDictionary(x => x.GetProperty("accountId").GetString()!, x => x.GetProperty("id").GetGuid());

        await Registrar("POST /open-finance/contas/{id}/transacoes/sincronizar",
            ana.PostAsJsonAsync($"{OpenFinance}/contas/{contaIds["acc-cartao"]}/transacoes/sincronizar", new { }));
        await ana.PostAsJsonAsync($"{OpenFinance}/contas/{contaIds["acc-conta"]}/transacoes/sincronizar", new { });
        var transacoes = await Registrar("GET /open-finance/contas/{id}/transacoes",
            ana.GetAsync($"{OpenFinance}/contas/{contaIds["acc-conta"]}/transacoes"));
        var pixId = transacoes.GetProperty("transacoes").EnumerateArray()
            .Single(x => x.GetProperty("transactionId").GetString() == "t-pix").GetProperty("id").GetGuid();

        await Registrar("PATCH /open-finance/transacoes/{id}/revisao", ana.PatchAsJsonAsync(
            $"{OpenFinance}/transacoes/{pixId}/revisao", new { revisao = "confirmada", categoria = "Lazer", descricaoPessoal = "Show" }));

        await PercorrerHistoricoAsync(ana);
        await PercorrerCategoriasAsync(ana);

        await Registrar("POST /open-finance/historico/conciliacao", ana.PostAsJsonAsync(OpenFinance + "/historico/conciliacao", new { }));
        await Registrar("DELETE /open-finance/conexoes/{id}", ana.DeleteAsync($"{OpenFinance}/conexoes/{conexaoId}"), HttpStatusCode.NoContent);
    }

    private async Task PercorrerHistoricoAsync(HttpClient ana)
    {
        const string periodo = "dataInicial=2026-09-01&dataFinal=2026-09-30";
        await Registrar("GET /open-finance/historico/opcoes-filtro", ana.GetAsync(OpenFinance + "/historico/opcoes-filtro"));
        await Registrar("GET /open-finance/historico/transacoes", ana.GetAsync($"{OpenFinance}/historico/transacoes?{periodo}"));
        await Registrar("GET /open-finance/historico/resumo-categorias", ana.GetAsync($"{OpenFinance}/historico/resumo-categorias?{periodo}"));
        await Registrar("GET /open-finance/historico/resumo-mensal", ana.GetAsync(OpenFinance + "/historico/resumo-mensal"));
    }

    private async Task PercorrerCategoriasAsync(HttpClient ana)
    {
        await Registrar("POST /open-finance/historico/categorias/sugerir", ana.PostAsJsonAsync(OpenFinance + "/historico/categorias/sugerir", new { }));
        await Registrar("POST /open-finance/historico/estabelecimentos/enriquecer",
            ana.PostAsJsonAsync(OpenFinance + "/historico/estabelecimentos/enriquecer", new { }));
        await Registrar("GET /open-finance/historico/regras-categoria", ana.GetAsync(OpenFinance + "/historico/regras-categoria"));
        await Registrar("POST /open-finance/historico/regras-categoria/reaplicar",
            ana.PostAsJsonAsync(OpenFinance + "/historico/regras-categoria/reaplicar", new { }));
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
        instalacaoId = instalacao, eventoId = Guid.NewGuid(), banco = "nubank", pacote = "com.nu.production",
        chaveNotificacao = "synthetic-key", postTime = 1L, primeiroRecebimento = "2026-10-03T09:00:00-03:00",
        dataLocalRecebimento = "2026-10-03", titulo = "Teste sintetico", texto = "Compra sintetica"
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
