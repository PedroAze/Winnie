using System.Net;

namespace Finance.Api.Tests;

public class ContaMovimentacaoHttpTests
{
    [Fact]
    [Trait("Cenario", "US2-AC01")]
    public async Task Depositar_AcumulaESaldoPodeSerConsultado()
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        await ApiCenario.Conta(await api.Mover(id, "depositos", "100.00"), HttpStatusCode.OK, "100.00");
        await api.Consultar(id, "100.00");
        await ApiCenario.Conta(await api.Mover(id, "depositos", "25.50"), HttpStatusCode.OK, "125.50");
        await api.Consultar(id, "125.50");
    }

    public static TheoryData<string, string> DepositosInvalidos => new()
    {
        { "0.00", "0" }, { "0.00", "-10" }, { "0.00", "0.001" }, { "0.00", "10.005" },
        { "100.00", "0" }, { "100.00", "-10" }, { "100.00", "0.001" }, { "100.00", "10.005" }
    };

    [Theory]
    [MemberData(nameof(DepositosInvalidos))]
    [Trait("Cenario", "US2-AC02")]
    [Trait("Fronteira", "N12")]
    public async Task Depositar_Invalido_PreservaEstado(string saldo, string valor)
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        if (saldo != "0.00")
            await ApiCenario.Conta(await api.Mover(id, "depositos", saldo), HttpStatusCode.OK, saldo);
        await ApiCenario.Erro(await api.Mover(id, "depositos", valor), HttpStatusCode.BadRequest, "valor_invalido");
        await api.Consultar(id, saldo);
    }

    [Fact]
    [Trait("Cenario", "US2-AC03")]
    public async Task Depositar_DecimaisEZerosFinais_SaoExatos()
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        await ApiCenario.Conta(await api.Mover(id, "depositos", "0.10"), HttpStatusCode.OK, "0.10");
        await ApiCenario.Conta(await api.Mover(id, "depositos", "0.20"), HttpStatusCode.OK, "0.30");
        var outro = await api.Criar();
        await ApiCenario.Conta(await api.Mover(outro, "depositos", "00010.000"), HttpStatusCode.OK, "10.00");
    }

    [Fact]
    [Trait("Cenario", "US2-AC04")]
    public async Task Depositar_EmHomonimo_NaoAlteraOutraConta()
    {
        using var api = new ApiCenario();
        var primeiro = await api.Criar();
        var segundo = await api.Criar();
        await ApiCenario.Conta(await api.Mover(primeiro, "depositos", "50.00"), HttpStatusCode.OK, "50.00");
        await api.Consultar(segundo, "0.00");
    }

    [Fact]
    [Trait("Cenario", "US2-AC06")]
    public async Task Depositar_Inexistente_NaoCriaConta()
    {
        using var api = new ApiCenario();
        var id = Guid.NewGuid().ToString("D");
        await ApiCenario.Erro(await api.Mover(id, "depositos", "10"), HttpStatusCode.NotFound, "conta_nao_encontrada");
        await ApiCenario.Erro(await api.Client.GetAsync("/api/contas/" + id), HttpStatusCode.NotFound, "conta_nao_encontrada");
    }

    [Fact]
    [Trait("Cenario", "EC-05")]
    public async Task Depositar_DuasSolicitacoesIguais_SaoDuasOperacoes()
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        await ApiCenario.Conta(await api.Mover(id, "depositos", "10"), HttpStatusCode.OK, "10.00");
        await ApiCenario.Conta(await api.Mover(id, "depositos", "10"), HttpStatusCode.OK, "20.00");
        await api.Consultar(id, "20.00");
    }

    [Fact]
    [Trait("Cenario", "US3-AC01")]
    public async Task Sacar_ParcialETotal_AtualizaSaldo()
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        await ApiCenario.Conta(await api.Mover(id, "depositos", "100"), HttpStatusCode.OK, "100.00");
        await ApiCenario.Conta(await api.Mover(id, "saques", "40"), HttpStatusCode.OK, "60.00");
        await api.Consultar(id, "60.00");
        await ApiCenario.Conta(await api.Mover(id, "saques", "60"), HttpStatusCode.OK, "0.00");
        await api.Consultar(id, "0.00");
    }

    [Theory]
    [InlineData("0.00", "0.01")]
    [InlineData("100.00", "100.01")]
    [Trait("Cenario", "US3-AC02")]
    public async Task Sacar_SaldoInsuficiente_PreservaEstado(string saldo, string valor)
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        if (saldo != "0.00")
            await ApiCenario.Conta(await api.Mover(id, "depositos", saldo), HttpStatusCode.OK, saldo);
        await ApiCenario.Erro(await api.Mover(id, "saques", valor), HttpStatusCode.Conflict, "saldo_insuficiente");
        await api.Consultar(id, saldo);
    }

    [Theory]
    [MemberData(nameof(DepositosInvalidos))]
    [Trait("Cenario", "US3-AC03")]
    [Trait("Fronteira", "N12")]
    public async Task Sacar_Invalido_PrecedeDisponibilidade(string saldo, string valor)
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        if (saldo != "0.00")
            await ApiCenario.Conta(await api.Mover(id, "depositos", saldo), HttpStatusCode.OK, saldo);
        await ApiCenario.Erro(await api.Mover(id, "saques", valor), HttpStatusCode.BadRequest, "valor_invalido");
        await api.Consultar(id, saldo);
    }

    [Fact]
    [Trait("Cenario", "US3-AC04")]
    public async Task Sacar_AposRejeicao_UsaSaldoPreservado()
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        await ApiCenario.Conta(await api.Mover(id, "depositos", "100"), HttpStatusCode.OK, "100.00");
        await ApiCenario.Conta(await api.Mover(id, "depositos", "25.50"), HttpStatusCode.OK, "125.50");
        await ApiCenario.Erro(await api.Mover(id, "saques", "200"), HttpStatusCode.Conflict, "saldo_insuficiente");
        await api.Consultar(id, "125.50");
        await ApiCenario.Conta(await api.Mover(id, "saques", "40"), HttpStatusCode.OK, "85.50");
        await api.Consultar(id, "85.50");
    }

    [Theory]
    [InlineData("100.00", "10.000", "90.00")]
    [InlineData("25.50", "0.01", "25.49")]
    [Trait("Cenario", "US3-AC05")]
    [Trait("Fronteira", "N13")]
    public async Task Sacar_CentavosEZerosFinais_SaoExatos(string saldo, string valor, string esperado)
    {
        using var api = new ApiCenario();
        var id = await api.Criar();
        await ApiCenario.Conta(await api.Mover(id, "depositos", saldo), HttpStatusCode.OK, saldo);
        await ApiCenario.Conta(await api.Mover(id, "saques", valor), HttpStatusCode.OK, esperado);
        await api.Consultar(id, esperado);
    }

    [Fact]
    [Trait("Cenario", "US3-AC07")]
    public async Task Sacar_Inexistente_NaoAfetaOutraConta()
    {
        using var api = new ApiCenario();
        var existente = await api.Criar();
        var inexistente = Guid.NewGuid().ToString("D");
        await ApiCenario.Erro(await api.Mover(inexistente, "saques", "10"), HttpStatusCode.NotFound, "conta_nao_encontrada");
        await ApiCenario.Erro(await api.Client.GetAsync("/api/contas/" + inexistente), HttpStatusCode.NotFound, "conta_nao_encontrada");
        await api.Consultar(existente, "0.00");
    }
}
