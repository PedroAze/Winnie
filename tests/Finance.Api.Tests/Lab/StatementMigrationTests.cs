using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Data.SqlClient;
namespace Finance.Api.Tests.Lab;
public class StatementMigrationTests
{
    [Fact]
    public async Task MigrateKeepsTheReferenceWithoutInventingMovements()
    {
        using var fixture = new SqlServerFixture("20261002021738_CriarContas");
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
        using (var connection = new SqlConnection(fixture.ConnectionString))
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
        using (var db = fixture.Context()) await db.Database.MigrateAsync();
        using (var connection = new SqlConnection(fixture.ConnectionString))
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
        using var api = new LabApiScenario(fixture);
        var url=$"/api/contas/{ids[1]}/extrato";
        var empty=await StatementHttpTests.Read(api,url);
        Assert.True(empty.GetProperty("historicoParcial").GetBoolean());
        Assert.Equal("60.00",empty.GetProperty("saldoReferencia").GetString());
        Assert.Empty(empty.GetProperty("movimentos").EnumerateArray());
        await api.Find(ids[1].ToString(),"60.00");
        await api.Find(ids[2].ToString(),decimal.MaxValue.ToString(System.Globalization.CultureInfo.InvariantCulture)+".00");
        Assert.True((await api.Move(ids[1].ToString(),"depositos","10")).IsSuccessStatusCode);
        var before=await StatementHttpTests.Read(api,url);
        Assert.Equal("70.00",before.GetProperty("saldoPosicao").GetString());
        Assert.Single(before.GetProperty("movimentos").EnumerateArray());
        using(var db=fixture.Context()) await db.Database.MigrateAsync();
        var after=await StatementHttpTests.Read(api,url);
        Assert.Equal(before.ToString(),after.ToString());
        Assert.Equal(empty.GetProperty("inicioAcompanhamento").GetString(),after.GetProperty("inicioAcompanhamento").GetString());
        Assert.Equal("60.00",after.GetProperty("saldoReferencia").GetString());
        var newOne=await api.Create();
        Assert.False((await StatementHttpTests.Read(api,$"/api/contas/{newOne}/extrato")).GetProperty("historicoParcial").GetBoolean());    }
}
