using System.Net;
using System.Text.Json;
namespace Finance.Api.Tests.Lab;
public class AccountListHttpTests
{
    [Fact]
    public async Task EmptyCreationAndExactEnvelope()
    {
        using var api=new LabApiScenario();
        var empty=await AccountListTestSupport.Read(api);
        Assert.Empty(empty.GetProperty("contas").EnumerateArray());
        Assert.Equal("",empty.GetProperty("busca").GetString());
        Assert.Equal(1,empty.GetProperty("pagina").GetInt32());
        Assert.Equal(JsonValueKind.Null,empty.GetProperty("verificacao").ValueKind);
        Assert.Equal(JsonValueKind.Null,empty.GetProperty("proximaPagina").ValueKind);
        var pedro=await api.Create("Pedro");
        var ana=await api.Create("Ana");
        await api.Move(ana,"depositos","60");
        await api.Move(pedro,"depositos","150");
        var list=await AccountListTestSupport.Read(api);
        Assert.Equal(5,list.EnumerateObject().Count());
        var rows=list.GetProperty("contas").EnumerateArray().ToArray();
        Assert.Equal(new[]{"Ana","Pedro"},rows.Select(x=>x.GetProperty("titular").GetString()));
        Assert.Equal(new[]{"60.00","150.00"},rows.Select(x=>x.GetProperty("saldo").GetString()));
        Assert.Equal(new[]{ana,pedro},rows.Select(x=>x.GetProperty("id").GetString()));
        Assert.All(rows,x=>{Assert.Equal("BRL",x.GetProperty("moeda").GetString());Assert.Equal(4,x.EnumerateObject().Count());});
    }
}
