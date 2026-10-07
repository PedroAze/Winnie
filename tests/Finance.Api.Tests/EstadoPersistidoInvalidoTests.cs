using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace Finance.Api.Tests;
public class EstadoPersistidoInvalidoTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Cenario", "003-EC-03")]
    public async Task NaoCorrigeNemMovimentaEstadoInvalido(bool titular)
    {
        using var banco = new SqlServerFixture();
        using var api = new ApiCenario(banco);
        var id = Guid.Parse(await api.Criar());
        using (var db = banco.Context())
        {
            if (titular) await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE dbo.Contas SET Titular = N' Ana ' WHERE Id = {id}");
            else await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE dbo.Contas SET SaldoInteiro = 792281625142643375935439503, SaldoCentavos = 36 WHERE Id = {id}");
        }
        await ApiCenario.Erro(await api.Client.GetAsync("/api/contas/" + id), HttpStatusCode.InternalServerError, "erro_interno");
        foreach (var op in new[] { "depositos", "saques" })
            await ApiCenario.Erro(await api.Mover(id.ToString(), op, "1"), HttpStatusCode.InternalServerError, "erro_interno");
        using var leitura = banco.Context();
        var row = await leitura.Contas.SingleAsync();
        Assert.Equal(titular ? " Ana " : "Ana", row.Titular);
        Assert.Equal(titular ? 0m : 792281625142643375935439503m, row.SaldoInteiro);
        Assert.Equal(titular ? 0 : 36, row.SaldoCentavos);
    }
    [Theory]
    [InlineData("SaldoInteiro = -1")]
    [InlineData("SaldoCentavos = 100")]
    [InlineData("SaldoInteiro = 79228162514264337593543950335, SaldoCentavos = 1")]
    public async Task ConstraintsRecusamComponentesInvalidos(string atribuicao)
    {
        using var banco = new SqlServerFixture();
        using var api = new ApiCenario(banco);
        var id = await api.Criar();
        using var db = banco.Context();
        // Valores deste SQL são constantes da teoria, nunca entrada externa.
        await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlRawAsync("UPDATE dbo.Contas SET " + atribuicao));
        await api.Consultar(id, "0.00");
    }
}
