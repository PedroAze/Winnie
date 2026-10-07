using System.Net;
namespace Finance.Api.Tests;
public class ContaPersistenciaMovimentoTests
{
    [Fact]
    [Trait("Cenario", "003-US2-AC01")]
    [Trait("Cenario", "003-US2-AC03")]
    public async Task MovimentosConfirmadosSobrevivemAoReinicio()
    {
        using var banco = new SqlServerFixture();
        string id;
        using (var api = new ApiCenario(banco))
        {
            id = await api.Criar();
            await ApiCenario.Conta(await api.Mover(id, "depositos", "100"), HttpStatusCode.OK, "100.00");
            await ApiCenario.Conta(await api.Mover(id, "depositos", "25.50"), HttpStatusCode.OK, "125.50");
            await ApiCenario.Erro(await api.Mover(id, "saques", "200"), HttpStatusCode.Conflict, "saldo_insuficiente");
            await ApiCenario.Conta(await api.Mover(id, "saques", "40"), HttpStatusCode.OK, "85.50");
        }
        using (var api = new ApiCenario(banco))
        {
            await api.Consultar(id, "85.50");
            await ApiCenario.Conta(await api.Mover(id, "saques", "85.50"), HttpStatusCode.OK, "0.00");
        }
        using var reaberta = new ApiCenario(banco);
        await reaberta.Consultar(id, "0.00");
    }

    public static IEnumerable<object[]> Rejeicoes =>
        from saldo in new[] { "0.00", "100.00" }
        from operacao in new[] { "depositos", "saques" }
        from valor in new[] { "0", "-10", "0.001", "10.005" }
        select new object[] { saldo, operacao, valor };

    [Theory]
    [MemberData(nameof(Rejeicoes))]
    [Trait("Cenario", "003-US2-AC02")]
    [Trait("Fronteira", "N12")]
    public async Task RejeicaoPreservaEstadoPersistido(string saldo, string operacao, string valor)
    {
        using var banco = new SqlServerFixture();
        string id;
        using (var api = new ApiCenario(banco))
        {
            id = await api.Criar();
            if (saldo != "0.00") await ApiCenario.Conta(await api.Mover(id, "depositos", saldo), HttpStatusCode.OK, saldo);
            await ApiCenario.Erro(await api.Mover(id, operacao, valor), HttpStatusCode.BadRequest, "valor_invalido");
        }
        using var reaberta = new ApiCenario(banco);
        await reaberta.Consultar(id, saldo);
    }
    [Fact]
    [Trait("Fronteira", "N13")]
    public async Task ZerosFracionariosNaoMudamValor()
    {
        using var banco = new SqlServerFixture();
        string id;
        using (var api = new ApiCenario(banco))
        {
            id = await api.Criar();
            await ApiCenario.Conta(await api.Mover(id, "depositos", "100"), HttpStatusCode.OK, "100.00");
            await ApiCenario.Conta(await api.Mover(id, "saques", "10.000"), HttpStatusCode.OK, "90.00");
        }
        using var reaberta = new ApiCenario(banco);
        await reaberta.Consultar(id, "90.00");
    }
}
