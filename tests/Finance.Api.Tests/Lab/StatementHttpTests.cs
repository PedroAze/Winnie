using System.Net;
using System.Text.Json;
namespace Finance.Api.Tests.Lab;
public class StatementHttpTests
{
    internal static async Task<JsonElement> Read(LabApiScenario api, string url)
    {
        var r = await api.Client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        using var json = JsonDocument.Parse(await r.Content.ReadAsStringAsync());
        return json.RootElement.Clone();
    }
    [Fact]
    public async Task EmptyNamesakesAndExactFormat()
    {
        using var api = new LabApiScenario();
        var id = await api.Create(); var other = await api.Create();
        var empty = await Read(api,$"/api/accounts/{id}/statement");
        Assert.Empty(empty.GetProperty("movements").EnumerateArray());
        Assert.Equal("0.00",empty.GetProperty("referenceBalance").GetString());
        Assert.Equal("0.00",empty.GetProperty("positionBalance").GetString());
        Assert.Equal(JsonValueKind.Null,empty.GetProperty("positionId").ValueKind);
        Assert.False(empty.GetProperty("partialHistory").GetBoolean());
        await api.Move(id,"deposits","79228162514264337593543950335");
        var e = await Read(api,$"/api/accounts/{id}/statement");
        Assert.Equal("BRL",e.GetProperty("currency").GetString());
        Assert.Equal(id,e.GetProperty("accountId").GetString());
        Assert.Equal(9,e.EnumerateObject().Count());
        var m = Assert.Single(e.GetProperty("movements").EnumerateArray());
        Assert.Equal(5,m.EnumerateObject().Count());
        Assert.Equal("deposit",m.GetProperty("type").GetString());
        Assert.Equal("79228162514264337593543950335.00",m.GetProperty("amount").GetString());
        Assert.Equal(m.GetProperty("resultingBalance").GetString(),e.GetProperty("positionBalance").GetString());
        Assert.EndsWith("+00:00",m.GetProperty("occurredAt").GetString());
        Assert.EndsWith("+00:00",e.GetProperty("trackingStartedAt").GetString());
        Assert.Empty((await Read(api,$"/api/accounts/{other}/statement")).GetProperty("movements").EnumerateArray());
        await LabApiScenario.Error(await api.Client.GetAsync($"/api/accounts/{Guid.NewGuid()}/statement"),HttpStatusCode.NotFound,"account_not_found");
    }
    [Theory]
    [InlineData("?position=")]
    [InlineData("?before=a")]
    [InlineData("?page=1")]
    [InlineData("?position=a&before=b")]
    [InlineData("?position=00000000-0000-0000-0000-000000000000&before=00000000-0000-0000-0000-000000000000")]
    [InlineData("?position=a&position=b&before=c")]
    public async Task FormatTakesPrecedenceOverLookup(string query)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Client.GetAsync($"/api/accounts/{Guid.NewGuid()}/statement"+query),HttpStatusCode.BadRequest,"invalid_statement_parameter");
        await LabApiScenario.Error(await api.Client.GetAsync("/api/accounts/invalido/statement"+query),HttpStatusCode.BadRequest,"invalid_id");
    }
}
