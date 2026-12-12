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
        var empty = await Read(api,$"/api/contas/{id}/extrato");
        Assert.Empty(empty.GetProperty("movimentos").EnumerateArray());
        Assert.Equal("0.00",empty.GetProperty("saldoReferencia").GetString());
        Assert.Equal("0.00",empty.GetProperty("saldoPosicao").GetString());
        Assert.Equal(JsonValueKind.Null,empty.GetProperty("posicaoId").ValueKind);
        Assert.False(empty.GetProperty("historicoParcial").GetBoolean());
        await api.Move(id,"depositos","79228162514264337593543950335");
        var e = await Read(api,$"/api/contas/{id}/extrato");
        Assert.Equal("BRL",e.GetProperty("moeda").GetString());
        Assert.Equal(id,e.GetProperty("contaId").GetString());
        Assert.Equal(9,e.EnumerateObject().Count());
        var m = Assert.Single(e.GetProperty("movimentos").EnumerateArray());
        Assert.Equal(5,m.EnumerateObject().Count());
        Assert.Equal("deposito",m.GetProperty("tipo").GetString());
        Assert.Equal("79228162514264337593543950335.00",m.GetProperty("valor").GetString());
        Assert.Equal(m.GetProperty("saldoResultante").GetString(),e.GetProperty("saldoPosicao").GetString());
        Assert.EndsWith("+00:00",m.GetProperty("ocorridaEm").GetString());
        Assert.EndsWith("+00:00",e.GetProperty("inicioAcompanhamento").GetString());
        Assert.Empty((await Read(api,$"/api/contas/{other}/extrato")).GetProperty("movimentos").EnumerateArray());
        await LabApiScenario.Error(await api.Client.GetAsync($"/api/contas/{Guid.NewGuid()}/extrato"),HttpStatusCode.NotFound,"conta_nao_encontrada");
    }
    [Theory]
    [InlineData("?posicao=")]
    [InlineData("?antes=a")]
    [InlineData("?page=1")]
    [InlineData("?posicao=a&antes=b")]
    [InlineData("?posicao=00000000-0000-0000-0000-000000000000&antes=00000000-0000-0000-0000-000000000000")]
    [InlineData("?posicao=a&posicao=b&antes=c")]
    public async Task FormatTakesPrecedenceOverLookup(string query)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Client.GetAsync($"/api/contas/{Guid.NewGuid()}/extrato"+query),HttpStatusCode.BadRequest,"parametro_extrato_invalido");
        await LabApiScenario.Error(await api.Client.GetAsync("/api/contas/invalido/extrato"+query),HttpStatusCode.BadRequest,"identificador_invalido");
    }
}
