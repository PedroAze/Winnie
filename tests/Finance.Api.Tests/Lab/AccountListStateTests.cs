using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests.Lab;
public class AccountListStateTests
{
    [Fact]
    public async Task ReadKeepsValuesAndStateAndALaterQueryUpdatesTheBalance()
    {
        using var fixture=new SqlServerFixture();
        using var api=new LabApiScenario(fixture);
        var name="Ána "+new string('ç',5000);
        var id=await api.Create(name);
        var max=await api.Create("Máximo");
        await api.Move(id,"depositos","0.01");
        await api.Move(max,"depositos","79228162514264337593543950335");
        var snapshot=await AccountListTestSupport.Snapshot(fixture);
        var list=await AccountListTestSupport.Read(api);
        var rows=list.GetProperty("contas").EnumerateArray().ToArray();
        Assert.Equal(name,rows[0].GetProperty("titular").GetString());
        Assert.Equal("0.01",rows[0].GetProperty("saldo").GetString());
        Assert.Equal("79228162514264337593543950335.00",rows[1].GetProperty("saldo").GetString());
        await AccountListTestSupport.Read(api,"?busca="+Uri.EscapeDataString("ána")+"&verificarId="+id);
        await AccountListTestSupport.Read(api,"?pagina=2");
        await api.Find(id,"0.01",name);
        await StatementHttpTests.Read(api,$"/api/contas/{id}/extrato");
        Assert.Equal(snapshot,await AccountListTestSupport.Snapshot(fixture));
        using var other=new LabApiScenario(fixture);
        await other.Move(id,"depositos","1");
        await api.Find(id,"1.01",name);
    }
    [Fact]
    public async Task CorruptionInTheExtraRowDoesNotReturnAPartialPage()
    {
        using var fixture=new SqlServerFixture();
        await AccountListTestSupport.Prepare(fixture,21);
        using(var db=fixture.Context()) await db.Database.ExecuteSqlRawAsync("UPDATE dbo.Accounts SET Holder=N'ZZZ ',BalanceWhole=0 WHERE Holder=N'Conta 020'");
        using var api=new LabApiScenario(fixture);
        await LabApiScenario.Error(await api.Client.GetAsync("/api/contas"),HttpStatusCode.InternalServerError,"erro_interno");
    }
    [Fact]
    public async Task UnavailabilityIsNotAnEmptyList()
    {
        using var api=new LabApiScenario(connection:"Server=tcp:127.0.0.1,1;Database=Teste;User ID=teste;Password=SEGREDO_TESTE;Connect Timeout=1;ConnectRetryCount=0;Encrypt=True;TrustServerCertificate=True");
        var r=await api.Client.GetAsync("/api/contas");
        await LabApiScenario.Error(r,HttpStatusCode.ServiceUnavailable,"persistencia_indisponivel");
        Assert.DoesNotContain("SEGREDO_TESTE",await r.Content.ReadAsStringAsync());
    }
}
