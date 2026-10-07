using System.Net;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Finance.Api.Tests;
public class ConcorrenciaHttpTests
{
    private sealed class BarreiraGravacao : SaveChangesInterceptor
    {
        private readonly TaskCompletionSource _leituraConcluida = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _chegadas;
        public int Chegadas => _chegadas;
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            // Ambos os hosts já leram a mesma versão antes de permitir qualquer UPDATE.
            if (!eventData.Context!.ChangeTracker.Entries<Finance.Infrastructure.Persistence.ContaRegistro>().Any(x => x.State == Microsoft.EntityFrameworkCore.EntityState.Modified)) return result;
            var chegada = Interlocked.Increment(ref _chegadas);
            if (chegada == 2) _leituraConcluida.TrySetResult();
            if (chegada <= 2) await _leituraConcluida.Task.WaitAsync(TimeSpan.FromSeconds(15), cancellationToken);
            return result;
        }
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Cenario", "003-US3-AC01")]
    [Trait("Cenario", "003-US3-AC02")]
    public async Task HostsConcorrentesPreservamSaldo(bool saque)
    {
        using var banco = new SqlServerFixture();
        string id;
        using (var preparo = new ApiCenario(banco))
        {
            id = await preparo.Criar();
            if (saque) await ApiCenario.Conta(await preparo.Mover(id, "depositos", "100"), HttpStatusCode.OK, "100.00");
        }
        var barreira = new BarreiraGravacao();
        using (var primeiro = new ApiCenario(banco, services => ApiCenario.Interceptar(services, banco, barreira)))
        using (var segundo = new ApiCenario(banco, services => ApiCenario.Interceptar(services, banco, barreira)))
        {
            var respostas = await Task.WhenAll(
                primeiro.Mover(id, saque ? "saques" : "depositos", saque ? "80" : "10"),
                segundo.Mover(id, saque ? "saques" : "depositos", saque ? "80" : "10"));
            if (saque)
            {
                Assert.Single(respostas, x => x.StatusCode == HttpStatusCode.OK);
                var rejeitada = Assert.Single(respostas, x => x.StatusCode == HttpStatusCode.Conflict);
                await ApiCenario.Erro(rejeitada, HttpStatusCode.Conflict, "saldo_insuficiente");
                Assert.Equal(2, barreira.Chegadas);
            }
            else
            {
                Assert.All(respostas, x => Assert.Equal(HttpStatusCode.OK, x.StatusCode));
                Assert.Equal(3, barreira.Chegadas);
            }
            await primeiro.Consultar(id, "20.00");
            await segundo.Consultar(id, "20.00");
        }
        using var reiniciada = new ApiCenario(banco);
        await reiniciada.Consultar(id, "20.00");
    }
}
