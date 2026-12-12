using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests.Lab;
public class StatementInvalidStateTests
{
    [Theory]
    [InlineData("UPDATE dbo.Movimentacoes SET Tipo=8")]
    [InlineData("UPDATE dbo.Movimentacoes SET OcorridaEm='0001-01-01T00:00:00+00:00'")]
    [InlineData("UPDATE dbo.Movimentacoes SET ValorInteiro=792281625142643375935439503,ValorCentavos=36")]
    [InlineData("UPDATE dbo.Movimentacoes SET SaldoResultanteInteiro=792281625142643375935439503,SaldoResultanteCentavos=36")]
    [InlineData("DELETE dbo.Movimentacoes")]
    [InlineData("UPDATE dbo.Contas SET SaldoReferenciaCentavos=100")]
    public async Task CorruptionDoesNotBecomeInvalidInput(string sql)
    {
        using var fixture=new SqlServerFixture();
        using var api=new LabApiScenario(fixture);
        var id=await api.Create();
        await api.Move(id,"depositos","1");
        using var db=fixture.Context();
        await db.Database.ExecuteSqlRawAsync("ALTER TABLE dbo.Movimentacoes NOCHECK CONSTRAINT ALL; ALTER TABLE dbo.Contas NOCHECK CONSTRAINT ALL;");
        await db.Database.ExecuteSqlRawAsync(sql);
        await LabApiScenario.Error(await api.Client.GetAsync($"/api/contas/{id}/extrato"),HttpStatusCode.InternalServerError,"erro_interno");
    }
}
