using System.Net;
using System.Net.Http.Json;
using Finance.Api.Tests.Assistente;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Pluggy;

public sealed class RegrasCategoriaTests
{
    [Fact]
    public async Task CategoriaEscolhidaNaRevisaoViraRegraSoParaQuemEnsinou()
    {
        using var banco = new AssistenteFixture();
        var fake = new PluggyFake();
        using var api = new ApiAssistenteCenario(banco, services =>
        {
            services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
        });
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        using var bia = await api.PrepararPessoa(banco.PessoaB, banco, "Bia");
        await using var db = banco.Context();
        var contaAna = await ContasOpenFinanceDeTeste.CriarAsync(db, fake, banco.PessoaA.Email, "item-ana", "account-ana");
        var contaBia = await ContasOpenFinanceDeTeste.CriarAsync(db, fake, banco.PessoaB.Email, "item-bia", "account-bia");

        // Mesmo estabelecimento nas duas contas; o classificador não reconhece "LOJA DO ZE".
        var sufixo = "0001";
        fake.Transactions = (account, _) => new(1,
            [new($"{account}-{sufixo}", account, DateTimeOffset.UtcNow, $"LOJA DO ZE {sufixo}", -50m, "BRL", "POSTED", "DEBIT")],
            null);
        await ContasOpenFinanceDeTeste.SincronizarAsync(ana, contaAna);
        await ContasOpenFinanceDeTeste.SincronizarAsync(bia, contaBia);

        var primeiraDaAna = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.ProviderTransactionId == "account-ana-0001");
        Assert.Null(primeiraDaAna.PersonalCategory);

        var revisao = await ana.PatchAsJsonAsync(
            $"/api/assistente/open-finance/transacoes/{primeiraDaAna.Id}/revisao",
            new { revisao = "confirmada", categoria = "lazer" });
        Assert.Equal(HttpStatusCode.OK, revisao.StatusCode);

        // Nova compra no mesmo lugar, com número diferente na descrição.
        sufixo = "0002";
        await ContasOpenFinanceDeTeste.SincronizarAsync(ana, contaAna);
        await ContasOpenFinanceDeTeste.SincronizarAsync(bia, contaBia);

        var categorias = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking()
            .ToDictionaryAsync(x => x.ProviderTransactionId, x => x.PersonalCategory);
        Assert.Equal("Lazer", categorias["account-ana-0001"]);
        Assert.Equal("Lazer", categorias["account-ana-0002"]);
        Assert.Null(categorias["account-bia-0001"]);
        Assert.Null(categorias["account-bia-0002"]);
    }

    // Com só o intermediário na descrição, uma regra juntaria todos os vendedores dele:
    // categorizar uma compra no Mercado Pago categorizaria todas as outras.
    [Theory]
    [InlineData("MERCADO PAGO", false)]
    [InlineData("PIX ENVIADO MERCADO PAGO", false)]
    [InlineData("MERCADOPAGO*PADARIAZE", true)]
    public async Task SoAprendeRegraQuandoADescricaoMostraOVendedor(string estabelecimento, bool aprende)
    {
        using var banco = new AssistenteFixture();
        var fake = new PluggyFake();
        using var api = new ApiAssistenteCenario(banco, services =>
        {
            services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
        });
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        await using var db = banco.Context();
        var conta = await ContasOpenFinanceDeTeste.CriarAsync(db, fake, banco.PessoaA.Email, "item-ana", "account-ana");

        var sufixo = "0001";
        fake.Transactions = (account, _) => new(1,
            [new($"{account}-{sufixo}", account, DateTimeOffset.UtcNow, $"{estabelecimento} {sufixo}", -50m, "BRL", "POSTED", "DEBIT")],
            null);
        await ContasOpenFinanceDeTeste.SincronizarAsync(ana, conta);
        var primeira = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.ProviderTransactionId == "account-ana-0001");

        var revisao = await ana.PatchAsJsonAsync(
            $"/api/assistente/open-finance/transacoes/{primeira.Id}/revisao",
            new { revisao = "confirmada", categoria = "lazer" });
        Assert.Equal(HttpStatusCode.OK, revisao.StatusCode);

        sufixo = "0002";
        await ContasOpenFinanceDeTeste.SincronizarAsync(ana, conta);

        var segunda = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.ProviderTransactionId == "account-ana-0002");
        Assert.Equal(aprende ? "Lazer" : null, segunda.PersonalCategory);
        Assert.Equal(aprende ? 1 : 0, await db.MerchantCategoryRules.IgnoreQueryFilters().CountAsync());
    }

    [Fact]
    public async Task ExcluirRegraInexistenteRespondeNoFormatoPadraoDeProblema()
    {
        using var banco = new AssistenteFixture();
        using var api = new ApiAssistenteCenario(banco);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");

        var resposta = await ana.DeleteAsync($"/api/assistente/open-finance/historico/regras-categoria/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        var problema = System.Text.Json.JsonDocument.Parse(await resposta.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal("nao_encontrado", problema.GetProperty("codigo").GetString());
    }
}
