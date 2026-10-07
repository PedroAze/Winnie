using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests;
public class ExtratoEstadoInvalidoTests
{
    [Theory]
    [InlineData("UPDATE dbo.Movimentacoes SET Tipo=8")]
    [InlineData("UPDATE dbo.Movimentacoes SET OcorridaEm='0001-01-01T00:00:00+00:00'")]
    [InlineData("UPDATE dbo.Movimentacoes SET ValorInteiro=792281625142643375935439503,ValorCentavos=36")]
    [InlineData("UPDATE dbo.Movimentacoes SET SaldoResultanteInteiro=792281625142643375935439503,SaldoResultanteCentavos=36")]
    [InlineData("DELETE dbo.Movimentacoes")]
    [InlineData("UPDATE dbo.Contas SET SaldoReferenciaCentavos=100")]
    public async Task CorrupcaoNaoViraEntradaInvalida(string sql)
    {
        using var banco=new SqlServerFixture();
        using var api=new ApiCenario(banco);
        var id=await api.Criar();
        await api.Mover(id,"depositos","1");
        using var db=banco.Context();
        await db.Database.ExecuteSqlRawAsync("ALTER TABLE dbo.Movimentacoes NOCHECK CONSTRAINT ALL; ALTER TABLE dbo.Contas NOCHECK CONSTRAINT ALL;");
        await db.Database.ExecuteSqlRawAsync(sql);
        await ApiCenario.Erro(await api.Client.GetAsync($"/api/contas/{id}/extrato"),HttpStatusCode.InternalServerError,"erro_interno");
    }
}
