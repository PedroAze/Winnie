using System.Net;
namespace Finance.Api.Tests;
public class IsolamentoHostTests
{
    [Fact]
    [Trait("Cenario", "003-US1-AC01")]
    public async Task ReiniciarHost_PreservaContas()
    {
        using var banco = new SqlServerFixture();
        string id;
        using (var primeiro = new ApiCenario(banco))
            id = await primeiro.Criar("  Ana  Cláudia  ");
        using var segundo = new ApiCenario(banco);
        await segundo.Consultar(id, "0.00", "Ana  Cláudia");
    }
    [Fact]
    [Trait("Cenario", "003-US1-AC05")]
    public async Task HostsCompartilhamSomenteOMesmoBanco()
    {
        using var banco = new SqlServerFixture();
        using var primeiro = new ApiCenario(banco);
        using var segundo = new ApiCenario(banco);
        var id = await primeiro.Criar();
        await segundo.Consultar(id, "0.00");
        using var isolado = new ApiCenario();
        await ApiCenario.Erro(await isolado.Client.GetAsync("/api/contas/" + id),
            HttpStatusCode.NotFound, "conta_nao_encontrada");
    }
}
