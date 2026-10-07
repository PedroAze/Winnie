using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests;
public class ContaPersistenciaCriacaoTests
{
    [Fact]
    [Trait("Cenario", "003-US1-AC02")]
    public async Task HomonimosEUnicodePersistemSemTruncar()
    {
        using var banco = new SqlServerFixture();
        var titular = "Ána  " + new string('ç', 5000);
        string primeiro, segundo;
        using (var api = new ApiCenario(banco))
        {
            primeiro = await api.Criar(titular);
            segundo = await api.Criar(titular);
            Assert.NotEqual(primeiro, segundo);
            using var db = banco.Context();
            var row = await db.Contas.SingleAsync(x => x.Id == Guid.Parse(primeiro));
            Assert.Equal(0m, row.SaldoReferenciaInteiro);
            Assert.Equal(0, row.SaldoReferenciaCentavos);
            Assert.False(row.HistoricoParcial);
            Assert.Equal(0, row.UltimaSequencia);
            Assert.NotEqual(default, row.InicioAcompanhamento);
            Assert.Equal(TimeSpan.Zero, row.InicioAcompanhamento.Offset);
        }
        using var reaberta = new ApiCenario(banco);
        await reaberta.Consultar(primeiro, "0.00", titular);
        await reaberta.Consultar(segundo, "0.00", titular);
    }
    [Fact]
    [Trait("Cenario", "003-US1-AC03")]
    [Trait("Cenario", "003-US1-AC04")]
    public async Task RejeicaoENaoEncontradaNaoCriamLinhas()
    {
        using var banco = new SqlServerFixture();
        using (var api = new ApiCenario(banco))
        {
            await ApiCenario.Erro(await api.Post("/api/contas", "{\"titular\":\"   \"}"),
                HttpStatusCode.BadRequest, "titular_invalido");
            await ApiCenario.Erro(await api.Client.GetAsync("/api/contas/" + Guid.NewGuid()),
                HttpStatusCode.NotFound, "conta_nao_encontrada");
        }
        using var db = banco.Context();
        Assert.Equal(0, await db.Contas.CountAsync());
    }
}
