using System.Data.Common;
using System.Net;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Api.Tests;
public class FalhasPersistenciaTests
{
    private sealed class FalhaCommit(bool depois) : DbTransactionInterceptor
    {
        public int Ocorrencias;
        public override ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction,
            TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        {
            if (!depois) { Interlocked.Increment(ref Ocorrencias); throw new IOException("Falha de teste antes do commit."); }
            return ValueTask.FromResult(result);
        }
        public override Task TransactionCommittedAsync(DbTransaction transaction,
            TransactionEndEventData eventData, CancellationToken cancellationToken = default)
        {
            if (depois) { Interlocked.Increment(ref Ocorrencias); throw new IOException("Falha de teste depois do commit."); }
            return Task.CompletedTask;
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [Trait("Cenario", "003-US2-AC05")]
    [Trait("Cenario", "003-EC-02")]
    public async Task FalhaNaoRepeteGravacao(bool depois, bool movimento)
    {
        using var banco = new SqlServerFixture();
        string? id = null;
        if (movimento)
        {
            using var normal = new ApiCenario(banco);
            id = await normal.Criar();
        }
        var interceptor = new FalhaCommit(depois);
        using (var api = new ApiCenario(banco, services =>
            ApiCenario.Interceptar(services, banco, interceptor)))
        {
            var response = movimento
                ? await api.Mover(id!, "depositos", "10")
                : await api.Post("/api/contas", "{\"titular\":\"Ana\"}");
            await ApiCenario.Erro(response, HttpStatusCode.InternalServerError, "erro_interno");
        }
        Assert.Equal(1, interceptor.Ocorrencias);
        using var db = banco.Context();
        var rows = await db.Contas.AsNoTracking().ToListAsync();
        Assert.Equal(movimento || depois ? 1 : 0, rows.Count);
        if (rows.Count > 0)
        {
            Assert.Equal(movimento && depois ? 10m : 0m, rows[0].SaldoInteiro);
            Assert.Equal(0, rows[0].SaldoCentavos);
            using var consulta = new ApiCenario(banco);
            await consulta.Consultar(rows[0].Id.ToString(), movimento && depois ? "10.00" : "0.00");
        }
    }
}
