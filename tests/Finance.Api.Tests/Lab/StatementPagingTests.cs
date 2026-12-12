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
        for (var i=0;i<25;i++) Assert.True((await api.Move(id,"deposits","1")).IsSuccessStatusCode);
        var url=$"/api/accounts/{id}/statement";
        var first=await StatementHttpTests.Read(api,url);
        var items=first.GetProperty("movements").EnumerateArray().ToArray();
        Assert.Equal(20,items.Length);
        Assert.Equal("25.00",first.GetProperty("positionBalance").GetString());
        Assert.Equal("6.00",items.Last().GetProperty("resultingBalance").GetString());
        clock.Now=clock.Now.AddDays(-1);
        await api.Move(id,"deposits","1");
        var next=first.GetProperty("nextPage").GetString()!;
        var second=await StatementHttpTests.Read(api,next);
        var trailing=second.GetProperty("movements").EnumerateArray().ToArray();
        Assert.Equal(5,trailing.Length);
        Assert.Equal("25.00",second.GetProperty("positionBalance").GetString());
        Assert.Equal(first.GetProperty("positionId").GetString(),second.GetProperty("positionId").GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null,second.GetProperty("nextPage").ValueKind);
        Assert.Equal(25,items.Concat(trailing).Select(x=>x.GetProperty("id").GetString()).Distinct().Count());
        Assert.Equal(second.ToString(),(await StatementHttpTests.Read(api,next)).ToString());
        var newOne=await StatementHttpTests.Read(api,url);
        Assert.Equal("26.00",newOne.GetProperty("positionBalance").GetString());
        var newest=newOne.GetProperty("movements")[0];
        Assert.True(DateTimeOffset.Parse(newest.GetProperty("occurredAt").GetString()!) < DateTimeOffset.Parse(items[0].GetProperty("occurredAt").GetString()!));
        var otherAccount=await api.Create();
        await api.Move(otherAccount,"deposits","1");
        var another=await StatementHttpTests.Read(api,$"/api/accounts/{otherAccount}/statement");
        var otherPosition=another.GetProperty("positionId").GetString();
        foreach(var pair in new[] {
            (otherPosition,otherPosition), (Guid.NewGuid().ToString(),items[0].GetProperty("id").GetString()),
            (trailing.Last().GetProperty("id").GetString(),items[0].GetProperty("id").GetString())
        })
            await LabApiScenario.Error(await api.Client.GetAsync(url+$"?position={pair.Item1}&before={pair.Item2}"),HttpStatusCode.BadRequest,"invalid_statement_continuation");
    }
}
