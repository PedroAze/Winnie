using System.Net;

namespace Finance.Api.Tests;

public class ContaConsultaHttpTests
{
    [Fact]
    [Trait("Cenario", "US1-AC03")]
    public async Task Consultar_OutroClienteNoMesmoHost_EncontraConta()
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        using var outro = api.Factory.CreateClient();
        await ApiCenario.Conta(await outro.GetAsync("/api/contas/" + id.ToUpperInvariant()),
            HttpStatusCode.OK, "0.00");
    }

    [Fact]
    [Trait("Cenario", "US1-AC05")]
    public async Task Consultar_Inexistente_NaoCriaConta()
    {
        using var api = new ApiCenario();
        var path = "/api/contas/" + Guid.NewGuid().ToString("D");
        await ApiCenario.Erro(await api.Client.GetAsync(path), HttpStatusCode.NotFound, "conta_nao_encontrada");
        await ApiCenario.Erro(await api.Client.GetAsync(path), HttpStatusCode.NotFound, "conta_nao_encontrada");
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("98c081ed1f2543dcae81928b2c07b1ee")]
    [InlineData("{98c081ed-1f25-43dc-ae81-928b2c07b1ee}")]
    [Trait("Cenario", "US1-AC06")]
    public async Task Consultar_IdentificadorInvalido_Rejeita(string id)
    {
        using var api = new ApiCenario();
        await ApiCenario.Erro(await api.Client.GetAsync("/api/contas/" + id),
            HttpStatusCode.BadRequest, "identificador_invalido");
    }
}
