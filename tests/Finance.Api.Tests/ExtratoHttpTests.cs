using System.Net;
using System.Text.Json;
namespace Finance.Api.Tests;
public class ExtratoHttpTests
{
    internal static async Task<JsonElement> Ler(ApiCenario api, string url)
    {
        var r = await api.Client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        using var json = JsonDocument.Parse(await r.Content.ReadAsStringAsync());
        return json.RootElement.Clone();
    }
    [Fact]
    public async Task VazioHomonimosEFormatoExato()
    {
        using var api = new ApiCenario();
        var id = await api.Criar(); var outro = await api.Criar();
        var vazio = await Ler(api,$"/api/contas/{id}/extrato");
        Assert.Empty(vazio.GetProperty("movimentos").EnumerateArray());
        Assert.Equal("0.00",vazio.GetProperty("saldoReferencia").GetString());
        Assert.Equal("0.00",vazio.GetProperty("saldoPosicao").GetString());
        Assert.Equal(JsonValueKind.Null,vazio.GetProperty("posicaoId").ValueKind);
        Assert.False(vazio.GetProperty("historicoParcial").GetBoolean());
        await api.Mover(id,"depositos","79228162514264337593543950335");
        var e = await Ler(api,$"/api/contas/{id}/extrato");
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
        Assert.Empty((await Ler(api,$"/api/contas/{outro}/extrato")).GetProperty("movimentos").EnumerateArray());
        await ApiCenario.Erro(await api.Client.GetAsync($"/api/contas/{Guid.NewGuid()}/extrato"),HttpStatusCode.NotFound,"conta_nao_encontrada");
    }
    [Theory]
    [InlineData("?posicao=")]
    [InlineData("?antes=a")]
    [InlineData("?page=1")]
    [InlineData("?posicao=a&antes=b")]
    [InlineData("?posicao=00000000-0000-0000-0000-000000000000&antes=00000000-0000-0000-0000-000000000000")]
    [InlineData("?posicao=a&posicao=b&antes=c")]
    public async Task FormatoPrecedeBusca(string query)
    {
        using var api = new ApiCenario();
        await ApiCenario.Erro(await api.Client.GetAsync($"/api/contas/{Guid.NewGuid()}/extrato"+query),HttpStatusCode.BadRequest,"parametro_extrato_invalido");
        await ApiCenario.Erro(await api.Client.GetAsync("/api/contas/invalido/extrato"+query),HttpStatusCode.BadRequest,"identificador_invalido");
    }
}
