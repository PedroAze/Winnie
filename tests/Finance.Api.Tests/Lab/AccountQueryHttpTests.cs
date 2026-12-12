using System.Net;

namespace Finance.Api.Tests.Lab;

public class AccountQueryHttpTests
{
    [Fact]
    [Trait("Cenario", "US1-AC03")]
    public async Task AnotherClientOnTheSameHostFindsTheAccount()
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        using var other = api.Factory.CreateClient();
        await LabApiScenario.Account(await other.GetAsync("/api/contas/" + id.ToUpperInvariant()),
            HttpStatusCode.OK, "0.00");
    }

    [Fact]
    [Trait("Cenario", "US1-AC05")]
    public async Task FindingAMissingAccountDoesNotCreateIt()
    {
        using var api = new LabApiScenario();
        var path = "/api/contas/" + Guid.NewGuid().ToString("D");
        await LabApiScenario.Error(await api.Client.GetAsync(path), HttpStatusCode.NotFound, "conta_nao_encontrada");
        await LabApiScenario.Error(await api.Client.GetAsync(path), HttpStatusCode.NotFound, "conta_nao_encontrada");
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("98c081ed1f2543dcae81928b2c07b1ee")]
    [InlineData("{98c081ed-1f25-43dc-ae81-928b2c07b1ee}")]
    [Trait("Cenario", "US1-AC06")]
    public async Task FindRejectsAnInvalidId(string id)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Client.GetAsync("/api/contas/" + id),
            HttpStatusCode.BadRequest, "identificador_invalido");
    }
}
