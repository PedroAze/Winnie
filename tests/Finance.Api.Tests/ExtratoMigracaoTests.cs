using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Data.SqlClient;
namespace Finance.Api.Tests;
public class ExtratoMigracaoTests
{
    [Fact]
    public async Task MigrarPreservaReferenciaSemInventarMovimentos()
    {
        using var banco = new SqlServerFixture("20261002021738_CriarContas");
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
        using (var connection = new SqlConnection(banco.ConnectionString))
        {
            await connection.OpenAsync();
            for (int i = 0; i < ids.Length; i++)
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = "INSERT dbo.Contas(Id,Titular,SaldoInteiro,SaldoCentavos) VALUES (@id,N'Ana',@saldo,0)";
                cmd.Parameters.AddWithValue("@id", ids[i]);
                var value = cmd.Parameters.Add("@saldo", System.Data.SqlDbType.Decimal);
                value.Precision = 29; value.Scale = 0;
                value.Value = i == 0 ? 0m : i == 1 ? 60m : decimal.MaxValue;
                await cmd.ExecuteNonQueryAsync();
            }
        }
        using (var db = banco.Context()) await db.Database.MigrateAsync();
        using (var connection = new SqlConnection(banco.ConnectionString))
        {
            await connection.OpenAsync();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM dbo.Contas WHERE SaldoReferenciaInteiro=SaldoInteiro AND SaldoReferenciaCentavos=SaldoCentavos AND HistoricoParcial=1 AND UltimaSequencia=0";
            Assert.Equal(3, (int)(await cmd.ExecuteScalarAsync())!);
            cmd.CommandText = "SELECT COUNT(*) FROM dbo.Movimentacoes";
            Assert.Equal(0, (int)(await cmd.ExecuteScalarAsync())!);
            cmd.CommandText = "SELECT COUNT(DISTINCT InicioAcompanhamento) FROM dbo.Contas";
            Assert.Equal(1, (int)(await cmd.ExecuteScalarAsync())!);
        }
        using var api = new ApiCenario(banco);
        var url=$"/api/contas/{ids[1]}/extrato";
        var vazio=await ExtratoHttpTests.Ler(api,url);
        Assert.True(vazio.GetProperty("historicoParcial").GetBoolean());
        Assert.Equal("60.00",vazio.GetProperty("saldoReferencia").GetString());
        Assert.Empty(vazio.GetProperty("movimentos").EnumerateArray());
        await api.Consultar(ids[1].ToString(),"60.00");
        await api.Consultar(ids[2].ToString(),decimal.MaxValue.ToString(System.Globalization.CultureInfo.InvariantCulture)+".00");
        Assert.True((await api.Mover(ids[1].ToString(),"depositos","10")).IsSuccessStatusCode);
        var antes=await ExtratoHttpTests.Ler(api,url);
        Assert.Equal("70.00",antes.GetProperty("saldoPosicao").GetString());
        Assert.Single(antes.GetProperty("movimentos").EnumerateArray());
        using(var db=banco.Context()) await db.Database.MigrateAsync();
        var depois=await ExtratoHttpTests.Ler(api,url);
        Assert.Equal(antes.ToString(),depois.ToString());
        Assert.Equal(vazio.GetProperty("inicioAcompanhamento").GetString(),depois.GetProperty("inicioAcompanhamento").GetString());
        Assert.Equal("60.00",depois.GetProperty("saldoReferencia").GetString());
        var nova=await api.Criar();
        Assert.False((await ExtratoHttpTests.Ler(api,$"/api/contas/{nova}/extrato")).GetProperty("historicoParcial").GetBoolean());    }
}
