using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.Domain.Assistant;
using Finance.Api.Tests.Assistente;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Tests.Assistente;

public sealed class HistoricoTransacoesTests
{
    [Fact]
    public async Task Historico_PaginaEFiltraSemExporDadosDeOutraPessoa()
    {
        using var banco = new AssistenteFixture();
        using var api = new ApiAssistenteCenario(banco);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        using var bia = await api.PrepararPessoa(banco.PessoaB, banco, "Bia");
        await using var db = banco.Context();
        var pessoaA = (await db.Users.SingleAsync(x => x.Email == banco.PessoaA.Email)).Id;
        var pessoaB = (await db.Users.SingleAsync(x => x.Email == banco.PessoaB.Email)).Id;
        var contaA = AdicionarConta(db, pessoaA, "Banco A", "Conta A");
        var contaB = AdicionarConta(db, pessoaB, "Banco B", "Conta B");
        var inicio = new DateTimeOffset(2026, 10, 1, 12, 0, 0, TimeSpan.Zero);
        for (var i = 0; i < 30; i++)
            db.OpenFinanceTransactions.Add(new OpenFinanceTransaction(Guid.NewGuid(), pessoaA, contaA.Id, "a-" + i,
                inicio.AddMinutes(i), i % 2 == 0 ? "Mercado" : "Salário", i % 2 == 0 ? -10m : 100m,
                "BRL", "POSTED", "CARD", inicio));
        db.OpenFinanceTransactions.Add(new OpenFinanceTransaction(Guid.NewGuid(), pessoaB, contaB.Id, "b-1",
            inicio, "Segredo da Bia", -100m, "BRL", "POSTED", "CARD", inicio));
        await db.SaveChangesAsync();

        var primeira = await ana.GetAsync("/api/assistente/open-finance/historico/transacoes?dataInicial=2026-10-01&dataFinal=2026-10-31");
        Assert.Equal(HttpStatusCode.OK, primeira.StatusCode);
        using var json = JsonDocument.Parse(await primeira.Content.ReadAsStringAsync());
        Assert.Equal(30, json.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(25, json.RootElement.GetProperty("transacoes").GetArrayLength());
        Assert.True(json.RootElement.GetProperty("temProximaPagina").GetBoolean());
        Assert.DoesNotContain("Segredo da Bia", await primeira.Content.ReadAsStringAsync());

        var segunda = await ana.GetFromJsonAsync<JsonElement>("/api/assistente/open-finance/historico/transacoes?pagina=2&dataInicial=2026-10-01&dataFinal=2026-10-31&sentido=saida&busca=mercado");
        Assert.Equal(15, segunda.GetProperty("total").GetInt32());
        Assert.All(segunda.GetProperty("transacoes").EnumerateArray(), x => Assert.True(x.GetProperty("valor").GetDecimal() < 0m));
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistente/open-finance/historico/transacoes?contaId={contaA.Id}")).StatusCode);
    }

    [Fact]
    public async Task Historico_RejeitaIntervaloEPaginaInvalidos()
    {
        using var banco = new AssistenteFixture();
        using var api = new ApiAssistenteCenario(banco);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await ana.GetAsync("/api/assistente/open-finance/historico/transacoes?pagina=0")).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await ana.GetAsync("/api/assistente/open-finance/historico/transacoes?dataInicial=2026-10-10&dataFinal=2026-10-01")).StatusCode);
    }

    [Fact]
    public async Task ResumoCategorias_SeparaFonteExcluiTransferenciaEIsolaPessoa()
    {
        using var banco = new AssistenteFixture();
        using var api = new ApiAssistenteCenario(banco);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        using var bia = await api.PrepararPessoa(banco.PessoaB, banco, "Bia");
        await using var db = banco.Context();
        var pessoaA = (await db.Users.SingleAsync(x => x.Email == banco.PessoaA.Email)).Id;
        var pessoaB = (await db.Users.SingleAsync(x => x.Email == banco.PessoaB.Email)).Id;
        var contaA = AdicionarConta(db, pessoaA, "Banco A", "Conta A");
        var cartaoA = AdicionarConta(db, pessoaA, "Banco A", "Cartão A", "CREDIT");
        var contaB = AdicionarConta(db, pessoaB, "Banco B", "Conta B");
        var data = new DateTimeOffset(2026, 10, 2, 12, 0, 0, TimeSpan.Zero);
        db.OpenFinanceTransactions.AddRange(
            NovaTransacao(pessoaA, contaA.Id, "mercado", -100m, data, "Alimentação"),
            NovaTransacao(pessoaA, contaA.Id, "transferencia", -80m, data, "Outros", "TRANSFER"),
            NovaTransacao(pessoaA, cartaoA.Id, "cinema", -50m, data, "Lazer"),
            NovaTransacao(pessoaB, contaB.Id, "segredo", -999m, data, "Saúde"));
        await db.SaveChangesAsync();

        var resposta = await ana.GetFromJsonAsync<JsonElement>("/api/assistente/open-finance/historico/resumo-categorias?fonte=contas&dataInicial=2026-10-01&dataFinal=2026-10-31");
        Assert.Equal("BRL", resposta.GetProperty("moeda").GetString());
        Assert.Equal(100m, resposta.GetProperty("total").GetDecimal());
        var categoria = Assert.Single(resposta.GetProperty("categorias").EnumerateArray());
        Assert.Equal("Alimentação", categoria.GetProperty("categoria").GetString());
        Assert.Equal(100m, categoria.GetProperty("valor").GetDecimal());
        Assert.Equal(100m, categoria.GetProperty("percentual").GetDecimal());

        var cartoes = await ana.GetFromJsonAsync<JsonElement>("/api/assistente/open-finance/historico/resumo-categorias?fonte=cartoes&dataInicial=2026-10-01&dataFinal=2026-10-31");
        Assert.Equal(50m, cartoes.GetProperty("total").GetDecimal());
        Assert.Equal("Lazer", Assert.Single(cartoes.GetProperty("categorias").EnumerateArray()).GetProperty("categoria").GetString());
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistente/open-finance/historico/resumo-categorias?contaId={contaA.Id}")).StatusCode);
    }

    private static OpenFinanceTransaction NovaTransacao(Guid pessoa, Guid conta, string identificador, decimal valor,
        DateTimeOffset data, string categoria, string? tipo = "CARD")
    {
        var transacao = new OpenFinanceTransaction(Guid.NewGuid(), pessoa, conta, identificador, data,
            identificador, valor, "BRL", "POSTED", tipo, data);
        transacao.ApplyReview("confirmada", categoria, null, false);
        return transacao;
    }

    private static OpenFinanceAccount AdicionarConta(Finance.Infrastructure.Assistente.AssistenteDbContext db, Guid pessoa, string banco, string nome, string tipo = "BANK")
    {
        var conexao = new OpenFinanceConnection(Guid.NewGuid(), pessoa, Guid.NewGuid().ToString("N"), banco, "UPDATED", DateTimeOffset.UtcNow);
        var conta = new OpenFinanceAccount(Guid.NewGuid(), pessoa, conexao.Id, Guid.NewGuid().ToString("N"), tipo, null, "1234", nome, null, 0m, "BRL", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(conexao); db.OpenFinanceAccounts.Add(conta);
        return conta;
    }
}
