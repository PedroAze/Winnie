using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests;
public class ExtratoRegistroTests
{
    [Fact]
    public async Task RegistraApenasConfirmadosEPreservaAposReinicio()
    {
        using var banco = new SqlServerFixture();
        string id;
        using (var api = new ApiCenario(banco))
        {
            id = await api.Criar();
            await ApiCenario.Conta(await api.Mover(id, "depositos", "100"), HttpStatusCode.OK, "100.00");
            await ApiCenario.Conta(await api.Mover(id, "saques", "40"), HttpStatusCode.OK, "60.00");
            await ApiCenario.Erro(await api.Mover(id, "saques", "100"), HttpStatusCode.Conflict, "saldo_insuficiente");
            foreach (var op in new[] { "depositos", "saques" })
                foreach (var valor in new[] { "0", "-1", "10.005" })
                    await ApiCenario.Erro(await api.Mover(id, op, valor), HttpStatusCode.BadRequest, "valor_invalido");
        }
        using var db = banco.Context();
        var rows = await db.Movimentacoes.AsNoTracking().OrderBy(x => x.Sequencia).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.Equal(new byte[] { 1, 2 }, rows.Select(x => x.Tipo));
        Assert.Equal(new decimal[] { 100, 40 }, rows.Select(x => x.ValorInteiro));
        Assert.Equal(new decimal[] { 100, 60 }, rows.Select(x => x.SaldoResultanteInteiro));
        Assert.All(rows, x => { Assert.NotEqual(Guid.Empty,x.Id); Assert.NotEqual(default,x.OcorridaEm); Assert.Equal(TimeSpan.Zero,x.OcorridaEm.Offset); });
        using var reiniciada = new ApiCenario(banco);
        await reiniciada.Consultar(id, "60.00");
        var depois = await db.Movimentacoes.AsNoTracking().OrderBy(x => x.Sequencia).ToListAsync();
        Assert.Equal(rows.Select(x => (x.Id,x.OcorridaEm,x.Sequencia)), depois.Select(x => (x.Id,x.OcorridaEm,x.Sequencia)));
        await reiniciada.Mover(id,"depositos","10");
        await reiniciada.Mover(id,"depositos","10");
        Assert.Equal(4, await db.Movimentacoes.CountAsync());
        Assert.Equal(4, await db.Movimentacoes.Select(x => x.Id).Distinct().CountAsync());
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await reiniciada.Client.DeleteAsync("/api/contas/"+id)).StatusCode);
        Assert.Equal(4, await db.Movimentacoes.CountAsync());
    }
}
