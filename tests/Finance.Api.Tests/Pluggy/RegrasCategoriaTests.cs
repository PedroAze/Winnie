using System.Net;
using System.Net.Http.Json;
using Finance.Api.Tests.Assistente;
using Finance.Domain.Assistente;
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
        var contaAna = await CriarContaAsync(db, fake, banco.PessoaA.Email, "item-ana", "account-ana");
        var contaBia = await CriarContaAsync(db, fake, banco.PessoaB.Email, "item-bia", "account-bia");

        // Mesmo estabelecimento nas duas contas; o classificador não reconhece "LOJA DO ZE".
        var sufixo = "0001";
        fake.Transactions = (account, _) => new(1,
            [new($"{account}-{sufixo}", account, DateTimeOffset.UtcNow, $"LOJA DO ZE {sufixo}", -50m, "BRL", "POSTED", "DEBIT")],
            null);
        await SincronizarAsync(ana, contaAna);
        await SincronizarAsync(bia, contaBia);

        var primeiraDaAna = await db.TransacoesOpenFinance.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.TransactionId == "account-ana-0001");
        Assert.Null(primeiraDaAna.CategoriaPessoal);

        var revisao = await ana.PatchAsJsonAsync(
            $"/api/assistente/open-finance/transacoes/{primeiraDaAna.Id}/revisao",
            new { revisao = "confirmada", categoria = "lazer" });
        Assert.Equal(HttpStatusCode.OK, revisao.StatusCode);

        // Nova compra no mesmo lugar, com número diferente na descrição.
        sufixo = "0002";
        await SincronizarAsync(ana, contaAna);
        await SincronizarAsync(bia, contaBia);

        var categorias = await db.TransacoesOpenFinance.IgnoreQueryFilters().AsNoTracking()
            .ToDictionaryAsync(x => x.TransactionId, x => x.CategoriaPessoal);
        Assert.Equal("Lazer", categorias["account-ana-0001"]);
        Assert.Equal("Lazer", categorias["account-ana-0002"]);
        Assert.Null(categorias["account-bia-0001"]);
        Assert.Null(categorias["account-bia-0002"]);
    }

    private static async Task<ContaOpenFinance> CriarContaAsync(
        Finance.Infrastructure.Assistente.AssistenteDbContext db, PluggyFake fake,
        string email, string itemId, string accountId)
    {
        var pessoa = (await db.Users.SingleAsync(x => x.Email == email)).Id;
        fake.Items.Add(new(itemId, null, "UPDATED", null, pessoa.ToString()));
        var conexao = new ConexaoOpenFinance(Guid.NewGuid(), pessoa, itemId, "Banco", "UPDATED", DateTimeOffset.UtcNow);
        var conta = new ContaOpenFinance(Guid.NewGuid(), pessoa, conexao.Id, accountId, "BANK", null, null, "Conta", null, 0m, "BRL", DateTimeOffset.UtcNow);
        db.ConexoesOpenFinance.Add(conexao);
        db.ContasOpenFinance.Add(conta);
        await db.SaveChangesAsync();
        return conta;
    }

    private static async Task SincronizarAsync(HttpClient cliente, ContaOpenFinance conta)
    {
        var resposta = await cliente.PostAsJsonAsync($"/api/assistente/open-finance/contas/{conta.Id}/transacoes/sincronizar", new { });
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }
}
