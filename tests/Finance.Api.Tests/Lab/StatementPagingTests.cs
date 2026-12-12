using System.Net;
using Microsoft.Extensions.DependencyInjection;
namespace Finance.Api.Tests.Lab;
public class StatementPagingTests
{
    [Fact]
    public async Task PositionStaysStableEvenWithANewMovementAndAClockGoingBack()
    {
        var clock = new StatementClock();
        using var api = new LabApiScenario(services:s=>s.AddSingleton<TimeProvider>(clock));
        var id = await api.Create();
        for (var i=0;i<25;i++) Assert.True((await api.Move(id,"depositos","1")).IsSuccessStatusCode);
        var url=$"/api/contas/{id}/extrato";
        var first=await StatementHttpTests.Read(api,url);
        var items=first.GetProperty("movimentos").EnumerateArray().ToArray();
        Assert.Equal(20,items.Length);
        Assert.Equal("25.00",first.GetProperty("saldoPosicao").GetString());
        Assert.Equal("6.00",items.Last().GetProperty("saldoResultante").GetString());
        clock.Now=clock.Now.AddDays(-1);
        await api.Move(id,"depositos","1");
        var next=first.GetProperty("proximaPagina").GetString()!;
        var second=await StatementHttpTests.Read(api,next);
        var trailing=second.GetProperty("movimentos").EnumerateArray().ToArray();
        Assert.Equal(5,trailing.Length);
        Assert.Equal("25.00",second.GetProperty("saldoPosicao").GetString());
        Assert.Equal(first.GetProperty("posicaoId").GetString(),second.GetProperty("posicaoId").GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null,second.GetProperty("proximaPagina").ValueKind);
        Assert.Equal(25,items.Concat(trailing).Select(x=>x.GetProperty("id").GetString()).Distinct().Count());
        Assert.Equal(second.ToString(),(await StatementHttpTests.Read(api,next)).ToString());
        var newOne=await StatementHttpTests.Read(api,url);
        Assert.Equal("26.00",newOne.GetProperty("saldoPosicao").GetString());
        var newest=newOne.GetProperty("movimentos")[0];
        Assert.True(DateTimeOffset.Parse(newest.GetProperty("ocorridaEm").GetString()!) < DateTimeOffset.Parse(items[0].GetProperty("ocorridaEm").GetString()!));
        var otherAccount=await api.Create();
        await api.Move(otherAccount,"depositos","1");
        var another=await StatementHttpTests.Read(api,$"/api/contas/{otherAccount}/extrato");
        var otherPosition=another.GetProperty("posicaoId").GetString();
        foreach(var pair in new[] {
            (otherPosition,otherPosition), (Guid.NewGuid().ToString(),items[0].GetProperty("id").GetString()),
            (trailing.Last().GetProperty("id").GetString(),items[0].GetProperty("id").GetString())
        })
            await LabApiScenario.Error(await api.Client.GetAsync(url+$"?posicao={pair.Item1}&antes={pair.Item2}"),HttpStatusCode.BadRequest,"continuacao_extrato_invalida");
    }
}
