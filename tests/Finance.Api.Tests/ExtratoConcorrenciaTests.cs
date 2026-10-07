using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests;
public class ExtratoConcorrenciaTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DoisHostsNaoDuplicamRegistro(bool saque)
    {
        using var banco = new SqlServerFixture();
        string id;
        using (var api = new ApiCenario(banco)) {
            id = await api.Criar();
            if (saque) await api.Mover(id,"depositos","100");
        }
        var barreira = new BarreiraExtrato();
        using var a = new ApiCenario(banco,s => ApiCenario.Interceptar(s,banco,barreira));
        using var b = new ApiCenario(banco,s => ApiCenario.Interceptar(s,banco,barreira));
        var responses = await Task.WhenAll(a.Mover(id,saque?"saques":"depositos",saque?"80":"10"),b.Mover(id,saque?"saques":"depositos",saque?"80":"10"));
        Assert.Equal(saque ? 1 : 2, responses.Count(x => x.StatusCode == HttpStatusCode.OK));
        if (saque) Assert.Single(responses,x=>x.StatusCode==HttpStatusCode.Conflict);
        await a.Consultar(id,"20.00");
        using var db = banco.Context();
        var rows = await db.Movimentacoes.OrderBy(x => x.Sequencia).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.Equal(new long[] {1,2},rows.Select(x=>x.Sequencia));
        Assert.Equal(saque ? new decimal[] {100,20} : new decimal[] {10,20}, rows.Select(x=>x.SaldoResultanteInteiro));
    }
}
