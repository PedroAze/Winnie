using System.Net;
using System.Text.Json;
namespace Finance.Api.Tests;
public class ListagemHttpTests
{
    [Fact]
    public async Task VazioCriacaoEEnvelopeExato()
    {
        using var api=new ApiCenario();
        var vazio=await ListagemTestSupport.Ler(api);
        Assert.Empty(vazio.GetProperty("contas").EnumerateArray());
        Assert.Equal("",vazio.GetProperty("busca").GetString());
        Assert.Equal(1,vazio.GetProperty("pagina").GetInt32());
        Assert.Equal(JsonValueKind.Null,vazio.GetProperty("verificacao").ValueKind);
        Assert.Equal(JsonValueKind.Null,vazio.GetProperty("proximaPagina").ValueKind);
        var pedro=await api.Criar("Pedro");
        var ana=await api.Criar("Ana");
        await api.Mover(ana,"depositos","60");
        await api.Mover(pedro,"depositos","150");
        var lista=await ListagemTestSupport.Ler(api);
        Assert.Equal(5,lista.EnumerateObject().Count());
        var rows=lista.GetProperty("contas").EnumerateArray().ToArray();
        Assert.Equal(new[]{"Ana","Pedro"},rows.Select(x=>x.GetProperty("titular").GetString()));
        Assert.Equal(new[]{"60.00","150.00"},rows.Select(x=>x.GetProperty("saldo").GetString()));
        Assert.Equal(new[]{ana,pedro},rows.Select(x=>x.GetProperty("id").GetString()));
        Assert.All(rows,x=>{Assert.Equal("BRL",x.GetProperty("moeda").GetString());Assert.Equal(4,x.EnumerateObject().Count());});
    }
}
