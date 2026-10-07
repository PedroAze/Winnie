using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Finance.Api.Tests;
public class ConcorrenciaPersistenciaTests
{
    private sealed class ConflitoContinuo(SqlServerFixture banco) : SaveChangesInterceptor
    {
        public int Tentativas;
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref Tentativas);
            using var concorrente = banco.Context();
            await concorrente.Database.ExecuteSqlRawAsync("UPDATE dbo.Contas SET Titular = Titular", cancellationToken);
            return result;
        }
    }
    [Fact]
    [Trait("Cenario", "003-US3-AC03")]
    [Trait("Cenario", "003-US3-AC04")]
    public async Task RepeticaoIntencionalNaoDeduplicaNemAfetaHomonimo()
    {
        using var banco = new SqlServerFixture();
        string id, outro;
        using (var primeiro = new ApiCenario(banco))
        using (var segundo = new ApiCenario(banco))
        {
            id = await primeiro.Criar();
            outro = await segundo.Criar();
            await ApiCenario.Conta(await primeiro.Mover(id, "depositos", "10"), HttpStatusCode.OK, "10.00");
            await ApiCenario.Conta(await segundo.Mover(id, "depositos", "10"), HttpStatusCode.OK, "20.00");
            await segundo.Consultar(outro, "0.00");
            await primeiro.Consultar(id, "20.00");
        }
        using var reiniciada = new ApiCenario(banco);
        await reiniciada.Consultar(id, "20.00");
        await reiniciada.Consultar(outro, "0.00");
    }
    [Fact]
    [Trait("Cenario", "003-EC-04")]
    public async Task CincoConflitosComprovadosGeramFalhaOperacional()
    {
        using var banco = new SqlServerFixture();
        string id;
        using (var preparo = new ApiCenario(banco)) id = await preparo.Criar();
        var conflitos = new ConflitoContinuo(banco);
        using (var api = new ApiCenario(banco, services => ApiCenario.Interceptar(services, banco, conflitos)))
            await ApiCenario.Erro(await api.Mover(id, "depositos", "10"),
                HttpStatusCode.ServiceUnavailable, "concorrencia_persistente");
        Assert.Equal(5, conflitos.Tentativas);
        using var consulta = new ApiCenario(banco);
        await consulta.Consultar(id, "0.00");
    }
}
