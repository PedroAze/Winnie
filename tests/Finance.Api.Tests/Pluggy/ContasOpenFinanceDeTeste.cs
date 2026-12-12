using System.Net;
using System.Net.Http.Json;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Tests.Pluggy;

/// <summary>Conexão e conta Open Finance gravadas direto no banco, com o item registrado no Pluggy falso.</summary>
internal static class ContasOpenFinanceDeTeste
{
    public static async Task<OpenFinanceAccount> CriarAsync(
        AssistenteDbContext db, PluggyFake fake, string email, string itemId, string accountId)
    {
        var pessoa = (await db.Users.SingleAsync(x => x.Email == email)).Id;
        fake.Items.Add(new(itemId, null, "UPDATED", null, pessoa.ToString()));
        var conexao = new OpenFinanceConnection(Guid.NewGuid(), pessoa, itemId, "Banco", "UPDATED", DateTimeOffset.UtcNow);
        var conta = new OpenFinanceAccount(Guid.NewGuid(), pessoa, conexao.Id, accountId, "BANK", null, null, "Conta", null, 0m, "BRL", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(conexao);
        db.OpenFinanceAccounts.Add(conta);
        await db.SaveChangesAsync();
        return conta;
    }

    public static async Task SincronizarAsync(HttpClient cliente, OpenFinanceAccount conta)
    {
        var resposta = await cliente.PostAsJsonAsync($"/api/assistente/open-finance/contas/{conta.Id}/transacoes/sincronizar", new { });
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }
}
