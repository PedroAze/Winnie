using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests;
public class ListagemEstadoTests
{
    [Fact]
    public async Task LeituraPreservaValoresEEstadoEConsultaPosteriorAtualizaSaldo()
    {
        using var banco=new SqlServerFixture();
        using var api=new ApiCenario(banco);
        var nome="Ána "+new string('ç',5000);
        var id=await api.Criar(nome);
        var max=await api.Criar("Máximo");
        await api.Mover(id,"depositos","0.01");
        await api.Mover(max,"depositos","79228162514264337593543950335");
        var foto=await ListagemTestSupport.Foto(banco);
        var lista=await ListagemTestSupport.Ler(api);
        var rows=lista.GetProperty("contas").EnumerateArray().ToArray();
        Assert.Equal(nome,rows[0].GetProperty("titular").GetString());
        Assert.Equal("0.01",rows[0].GetProperty("saldo").GetString());
        Assert.Equal("79228162514264337593543950335.00",rows[1].GetProperty("saldo").GetString());
        await ListagemTestSupport.Ler(api,"?busca="+Uri.EscapeDataString("ána")+"&verificarId="+id);
        await ListagemTestSupport.Ler(api,"?pagina=2");
        await api.Consultar(id,"0.01",nome);
        await ExtratoHttpTests.Ler(api,$"/api/contas/{id}/extrato");
        Assert.Equal(foto,await ListagemTestSupport.Foto(banco));
        using var outro=new ApiCenario(banco);
        await outro.Mover(id,"depositos","1");
        await api.Consultar(id,"1.01",nome);
    }
    [Fact]
    public async Task CorrupcaoNaLinhaExtraNaoRetornaPaginaParcial()
    {
        using var banco=new SqlServerFixture();
        await ListagemTestSupport.Preparar(banco,21);
        using(var db=banco.Context()) await db.Database.ExecuteSqlRawAsync("UPDATE dbo.Contas SET Titular=N'ZZZ ',SaldoInteiro=0 WHERE Titular=N'Conta 020'");
        using var api=new ApiCenario(banco);
        await ApiCenario.Erro(await api.Client.GetAsync("/api/contas"),HttpStatusCode.InternalServerError,"erro_interno");
    }
    [Fact]
    public async Task IndisponibilidadeNaoViraListaVazia()
    {
        using var api=new ApiCenario(connection:"Server=tcp:127.0.0.1,1;Database=Teste;User ID=teste;Password=SEGREDO_TESTE;Connect Timeout=1;ConnectRetryCount=0;Encrypt=True;TrustServerCertificate=True");
        var r=await api.Client.GetAsync("/api/contas");
        await ApiCenario.Erro(r,HttpStatusCode.ServiceUnavailable,"persistencia_indisponivel");
        Assert.DoesNotContain("SEGREDO_TESTE",await r.Content.ReadAsStringAsync());
    }
}
