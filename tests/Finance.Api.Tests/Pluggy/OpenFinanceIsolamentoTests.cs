using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.Api.Tests.Assistente;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Pluggy;

public sealed class OpenFinanceIsolamentoTests
{
    [Fact]
    public async Task BloqueiaCadastroAlheioLegadoEIndisponibilidadeSemGravar()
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
        var a = (await db.Users.SingleAsync(x => x.Email == banco.PessoaA.Email)).Id;
        var b = (await db.Users.SingleAsync(x => x.Email == banco.PessoaB.Email)).Id;
        fake.Items.Add(new("item-a", new("Banco teste"), "UPDATED", null, a.ToString()));
        fake.Items.Add(new("sem-dono", null, "UPDATED", null));
        const string rota = "/api/assistant/open-finance/connections";
        Assert.Equal(HttpStatusCode.Forbidden, (await bia.PostAsJsonAsync(rota, new { itemId = "item-a" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await ana.PostAsJsonAsync(rota, new { itemId = "sem-dono" })).StatusCode);
        fake.Unavailable = true;
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await ana.PostAsJsonAsync(rota, new { itemId = "item-a" })).StatusCode);
        Assert.Empty(await db.OpenFinanceConnections.IgnoreQueryFilters().ToListAsync());
        fake.Unavailable = false;
        var criada = await ana.PostAsJsonAsync(rota, new { itemId = "item-a" });
        Assert.Equal(HttpStatusCode.OK, criada.StatusCode);
        var id = (await criada.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"{rota}/{id}/accounts")).StatusCode);
        Assert.Equal(0, (await bia.GetFromJsonAsync<JsonElement>(rota)).GetProperty("total").GetInt32());

        // Simula vínculo incorreto gravado por uma versão antiga.
        var legado = new OpenFinanceConnection(Guid.NewGuid(), b, "item-a", "Banco teste", "UPDATED", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(legado);
        await db.SaveChangesAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await bia.GetAsync($"{rota}/{legado.Id}/accounts")).StatusCode);
        Assert.Equal(0, (await bia.GetFromJsonAsync<JsonElement>("/api/assistant/open-finance/saved-connections")).GetArrayLength());
    }

    [Fact]
    public async Task ImportaDepoisDaVigesimaPaginaEReverteQuandoProvedorFalha()
    {
        using var banco = new AssistenteFixture();
        var fake = new PluggyFake();
        using var api = new ApiAssistenteCenario(banco, services =>
        {
            services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
        });
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        await using var db = banco.Context();
        var pessoa = (await db.Users.SingleAsync(x => x.Email == banco.PessoaA.Email)).Id;
        fake.Items.Add(new("item", null, "UPDATED", null, pessoa.ToString()));
        var conexao = new OpenFinanceConnection(Guid.NewGuid(), pessoa, "item", "Banco", "UPDATED", DateTimeOffset.UtcNow);
        var conta = new OpenFinanceAccount(Guid.NewGuid(), pessoa, conexao.Id, "account", "BANK", null, null, "Conta", null, 10m, "BRL", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(conexao); db.OpenFinanceAccounts.Add(conta); await db.SaveChangesAsync();
        var falhar = false;
        fake.Transactions = (account, cursor) =>
        {
            var page = cursor is null ? 0 : int.Parse(cursor);
            if (falhar && page == 1) throw new PluggyDependencyException("Falha na segunda página");
            return new(25, [new($"t-{page}", account, DateTimeOffset.UtcNow, "Sintética", falhar ? 999m : page + 1m, "BRL", "POSTED", "CREDIT")], page < 24 ? (page + 1).ToString() : null);
        };
        var rota = $"/api/assistant/open-finance/accounts/{conta.Id}/transactions/sync";
        Assert.Equal(HttpStatusCode.OK, (await ana.PostAsJsonAsync(rota, new { })).StatusCode);
        Assert.Equal(25, await db.OpenFinanceTransactions.IgnoreQueryFilters().CountAsync());
        Assert.Equal(HttpStatusCode.OK, (await ana.PostAsJsonAsync(rota, new { })).StatusCode);
        Assert.Equal(25, await db.OpenFinanceTransactions.IgnoreQueryFilters().CountAsync());
        falhar = true;
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await ana.PostAsJsonAsync(rota, new { })).StatusCode);
        var primeira = await db.OpenFinanceTransactions.IgnoreQueryFilters().AsNoTracking().SingleAsync(x => x.ProviderTransactionId == "t-0");
        Assert.Equal(1m, primeira.Amount);
    }
}
