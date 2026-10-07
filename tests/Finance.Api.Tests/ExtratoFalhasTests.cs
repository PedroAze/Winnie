using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests;
public class ExtratoFalhasTests
{
    [Theory]
    [InlineData("entre")]
    [InlineData("insert")]
    [InlineData("antes")]
    [InlineData("depois")]
    public async Task SaldoERegistroTemMesmoResultadoDuravel(string ponto)
    {
        using var banco = new SqlServerFixture();
        string id;
        using (var normal = new ApiCenario(banco)) id = await normal.Criar();
        if (ponto == "insert") {
            using var db = banco.Context();
            await db.Database.ExecuteSqlRawAsync("CREATE TRIGGER dbo.FalharInsert ON dbo.Movimentacoes AFTER INSERT AS THROW 51000, 'Teste INSERT', 1;");
        }
        var falha = new FalhaExtrato(ponto);
        var segundo = new FalhaSegundoSave();
        using (var api = new ApiCenario(banco,s => ApiCenario.Interceptar(s,banco,
            ponto == "entre" ? segundo : falha)))
            await ApiCenario.Erro(await api.Mover(id,"depositos","10"),HttpStatusCode.InternalServerError,"erro_interno");
        using var leitura = banco.Context();
        var conta = await leitura.Contas.SingleAsync();
        Assert.Equal(ponto == "depois" ? 10m : 0m, conta.SaldoInteiro);
        Assert.Equal(ponto == "depois" ? 1 : 0, conta.UltimaSequencia);
        Assert.Equal(ponto == "depois" ? 1 : 0, await leitura.Movimentacoes.CountAsync());
        if (ponto is "antes" or "depois") Assert.Equal(1,falha.Ocorrencias);
        if (ponto == "entre") Assert.Equal(2,segundo.Chamadas);
    }
    [Fact]
    public async Task SequenciaEsgotadaNaoEOverflowMonetario()
    {
        using var banco = new SqlServerFixture();
        using var api = new ApiCenario(banco);
        var id = await api.Criar();
        using var db = banco.Context();
        await db.Database.ExecuteSqlRawAsync("UPDATE dbo.Contas SET UltimaSequencia=9223372036854775807");
        await ApiCenario.Erro(await api.Mover(id,"depositos","1"),HttpStatusCode.InternalServerError,"erro_interno");
        await api.Consultar(id,"0.00");
        Assert.Equal(0,await db.Movimentacoes.CountAsync());
    }
}
