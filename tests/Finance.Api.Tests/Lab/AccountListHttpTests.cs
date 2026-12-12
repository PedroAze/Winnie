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
        Assert.Empty(empty.GetProperty("accounts").EnumerateArray());
        Assert.Equal("",empty.GetProperty("search").GetString());
        Assert.Equal(1,empty.GetProperty("page").GetInt32());
        Assert.Equal(JsonValueKind.Null,empty.GetProperty("verification").ValueKind);
        Assert.Equal(JsonValueKind.Null,empty.GetProperty("nextPage").ValueKind);
        var pedro=await api.Create("Pedro");
        var ana=await api.Create("Ana");
        await api.Move(ana,"deposits","60");
        await api.Move(pedro,"deposits","150");
        var list=await AccountListTestSupport.Read(api);
        Assert.Equal(5,list.EnumerateObject().Count());
        var rows=list.GetProperty("accounts").EnumerateArray().ToArray();
        Assert.Equal(new[]{"Ana","Pedro"},rows.Select(x=>x.GetProperty("holder").GetString()));
        Assert.Equal(new[]{"60.00","150.00"},rows.Select(x=>x.GetProperty("balance").GetString()));
        Assert.Equal(new[]{ana,pedro},rows.Select(x=>x.GetProperty("id").GetString()));
        Assert.All(rows,x=>{Assert.Equal("BRL",x.GetProperty("currency").GetString());Assert.Equal(4,x.EnumerateObject().Count());});
    }
}
