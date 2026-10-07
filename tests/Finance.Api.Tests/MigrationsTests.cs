using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests;
public class MigrationsTests
{
    [Fact]
    [Trait("Cenario", "003-US4-AC02")]
    public async Task ReaplicarMigrationsPreservaTodasAsContas()
    {
        using var banco = new SqlServerFixture();
        using var api = new ApiCenario(banco);
        var a = await api.Criar("Ana");
        var b = await api.Criar("Bia");
        await ApiCenario.Conta(await api.Mover(a, "depositos", "60.25"), HttpStatusCode.OK, "60.25");
        using (var db = banco.Context())
        {
            var before = await db.Contas.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
            var history = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
            Assert.Equal(2, history.Length);
            await db.Database.MigrateAsync();
            var after = await db.Contas.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
            Assert.Equal(before.Select(x => (x.Id,x.Titular,x.SaldoInteiro,x.SaldoCentavos,Convert.ToHexString(x.Versao))),
                after.Select(x => (x.Id,x.Titular,x.SaldoInteiro,x.SaldoCentavos,Convert.ToHexString(x.Versao))));
            Assert.Equal(history, (await db.Database.GetAppliedMigrationsAsync()).ToArray());
        }
        using var reaberta = new ApiCenario(banco);
        await reaberta.Consultar(a, "60.25");
        await reaberta.Consultar(b, "0.00", "Bia");
    }
}
