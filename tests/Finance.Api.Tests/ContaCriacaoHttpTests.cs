using System.Net;

namespace Finance.Api.Tests;

public class ContaCriacaoHttpTests
{
    [Fact]
    [Trait("Cenario", "US1-AC01")]
    public async Task Criar_NormalizaTitularERetornaLocalizacao()
    {
        using var api = new ApiCenario();
        var id = await api.Criar("  Ana  Cláudia  ");
        await api.Consultar(id, "0.00", "Ana  Cláudia");
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"titular\":null}")]
    [InlineData("{\"titular\":42}")]
    [InlineData("{\"titular\":\"\"}")]
    [InlineData("{\"titular\":\"   \"}")]
    [InlineData("{\"titular\":\"\\t\\r\\n\"}")]
    [Trait("Cenario", "US1-AC02")]
    public async Task Criar_TitularInvalido_Rejeita(string json)
    {
        using var api = new ApiCenario();
        var response = await api.Post("/api/contas", json);
        await ApiCenario.Erro(response, HttpStatusCode.BadRequest, "titular_invalido");
        Assert.Null(response.Headers.Location);
    }

    [Fact]
    [Trait("Cenario", "US1-AC04")]
    public async Task Criar_Homonimos_GeraIdentificadoresDistintos()
    {
        using var api = new ApiCenario();
        var primeiro = await api.Criar();
        var segundo = await api.Criar();
        Assert.NotEqual(primeiro, segundo);
        await api.Consultar(primeiro, "0.00");
        await api.Consultar(segundo, "0.00");
    }
}
