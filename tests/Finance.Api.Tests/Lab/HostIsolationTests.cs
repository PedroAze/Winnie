using System.Net;
namespace Finance.Api.Tests.Lab;
public class HostIsolationTests
{
    [Fact]
    [Trait("Cenario", "003-US1-AC01")]
    public async Task RestartingTheHostKeepsAccounts()
    {
        using var fixture = new SqlServerFixture();
        string id;
        using (var first = new LabApiScenario(fixture))
            id = await first.Create("  Ana  Cláudia  ");
        using var second = new LabApiScenario(fixture);
        await second.Find(id, "0.00", "Ana  Cláudia");
    }
    [Fact]
    [Trait("Cenario", "003-US1-AC05")]
    public async Task HostsShareOnlyTheSameDatabase()
    {
        using var fixture = new SqlServerFixture();
        using var first = new LabApiScenario(fixture);
        using var second = new LabApiScenario(fixture);
        var id = await first.Create();
        await second.Find(id, "0.00");
        using var isolated = new LabApiScenario();
        await LabApiScenario.Error(await isolated.Client.GetAsync("/api/contas/" + id),
            HttpStatusCode.NotFound, "conta_nao_encontrada");
    }
}
