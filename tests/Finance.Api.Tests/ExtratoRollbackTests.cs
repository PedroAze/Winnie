using System.Net;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Finance.Api.Tests;
public class ExtratoRollbackTests
{
    private sealed class Conflito : SaveChangesInterceptor
    {
        public int Chamadas;
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData e, InterceptionResult<int> result, CancellationToken ct=default)
        { Chamadas++; throw new DbUpdateConcurrencyException("Conflito simulado antes da escrita"); }
    }
    private sealed class FalhaRollback : DbTransactionInterceptor
    {
        public override ValueTask<InterceptionResult> TransactionRollingBackAsync(DbTransaction t, TransactionEventData e,
            InterceptionResult result, CancellationToken ct=default) => throw new IOException("Rollback sem confirmação");
    }
    [Fact]
    public async Task RollbackFalhoNaoPermiteRetry()
    {
        using var banco=new SqlServerFixture();
        string id;
        using(var normal=new ApiCenario(banco)) id=await normal.Criar();
        var conflito=new Conflito();
        using(var api=new ApiCenario(banco,s=>ApiCenario.Interceptar(s,banco,conflito,new FalhaRollback())))
            await ApiCenario.Erro(await api.Mover(id,"depositos","10"),HttpStatusCode.InternalServerError,"erro_interno");
        Assert.Equal(1,conflito.Chamadas);
        using var db=banco.Context();
        Assert.Equal(0m,(await db.Contas.SingleAsync()).SaldoInteiro);
        Assert.Equal(0,await db.Movimentacoes.CountAsync());
    }
}
