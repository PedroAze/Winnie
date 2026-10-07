using System.Net;

namespace Finance.Api.Tests;

public class PrecisaoHttpTests
{
    public static TheoryData<string, string, string> DepositosExatos => new()
    {
        { "0.00", "0.01", "0.01" },
        { "0.99", "0.01", "1.00" },
        { "0.00", "79228162514264337593543950335", "79228162514264337593543950335.00" },
        { "792281625142643375935439503.35", "0.05", "792281625142643375935439503.40" }
    };

    [Theory]
    [MemberData(nameof(DepositosExatos))]
    [Trait("Fronteira", "N01")]
    [Trait("Fronteira", "N02")]
    [Trait("Fronteira", "N04")]
    [Trait("Fronteira", "N11")]
    [Trait("Cenario", "EC-02")]
    public async Task Depositar_FronteirasExatas_PreservamDigitos(string saldo, string valor, string esperado)
    {
        using var banco = new SqlServerFixture();
        using var api = new ApiCenario(banco);
        var id = await api.Criar();
        if (saldo != "0.00")
            await ApiCenario.Conta(await api.Mover(id, "depositos", saldo), HttpStatusCode.OK, saldo);
        await ApiCenario.Conta(await api.Mover(id, "depositos", valor), HttpStatusCode.OK, esperado);
        api.Dispose();
        using var reaberta = new ApiCenario(banco);
        await reaberta.Consultar(id, esperado);
    }

    [Theory]
    [InlineData("79228162514264337593543950335.00", "1", "capacidade_excedida")]
    [InlineData("79228162514264337593543950335.00", "0.01", "capacidade_excedida")]
    [InlineData("792281625142643375935439503.35", "0.01", "precisao_insuficiente")]
    [Trait("Cenario", "US2-AC05")]
    [Trait("Fronteira", "N05")]
    [Trait("Fronteira", "N06")]
    [Trait("Fronteira", "N10")]
    public async Task Depositar_ResultadoInvalido_PreservaEstado(string saldo, string valor, string codigo)
    {
        using var banco = new SqlServerFixture();
        using var api = new ApiCenario(banco);
        var id = await api.Criar();
        await ApiCenario.Conta(await api.Mover(id, "depositos", saldo), HttpStatusCode.OK, saldo);
        await ApiCenario.Erro(await api.Mover(id, "depositos", valor), HttpStatusCode.UnprocessableEntity, codigo);
        api.Dispose();
        using var reaberta = new ApiCenario(banco);
        await reaberta.Consultar(id, saldo);
    }

    [Theory]
    [InlineData("10.00", "0.01", "9.99")]
    [InlineData("79228162514264337593543950335.00", "1", "79228162514264337593543950334.00")]
    [InlineData("79228162514264337593543950335.00", "79228162514264337593543950335", "0.00")]
    [Trait("Fronteira", "N03")]
    [Trait("Fronteira", "N08")]
    [Trait("Fronteira", "N09")]
    public async Task Sacar_FronteirasExatas_PreservamDigitos(string saldo, string valor, string esperado)
    {
        using var banco = new SqlServerFixture();
        using var api = new ApiCenario(banco);
        var id = await api.Criar();
        await ApiCenario.Conta(await api.Mover(id, "depositos", saldo), HttpStatusCode.OK, saldo);
        await ApiCenario.Conta(await api.Mover(id, "saques", valor), HttpStatusCode.OK, esperado);
        api.Dispose();
        using var reaberta = new ApiCenario(banco);
        await reaberta.Consultar(id, esperado);
    }

    [Fact]
    [Trait("Cenario", "US3-AC06")]
    [Trait("Fronteira", "N07")]
    public async Task Sacar_ResultadoInexato_PreservaEstado()
    {
        using var banco = new SqlServerFixture();
        using var api = new ApiCenario(banco);
        var id = await api.Criar();
        const string maximo = "79228162514264337593543950335.00";
        await ApiCenario.Conta(await api.Mover(id, "depositos", maximo), HttpStatusCode.OK, maximo);
        await ApiCenario.Erro(await api.Mover(id, "saques", "0.01"), HttpStatusCode.UnprocessableEntity, "precisao_insuficiente");
        api.Dispose();
        using var reaberta = new ApiCenario(banco);
        await reaberta.Consultar(id, maximo);
    }
    [Theory]
    [InlineData("0", "depositos", "0.01", "0.01", true)]
    [InlineData("0.99", "depositos", "0.01", "1.00", true)]
    [InlineData("10", "saques", "0.01", "9.99", true)]
    [InlineData("0", "depositos", "79228162514264337593543950335", "79228162514264337593543950335", true)]
    [InlineData("79228162514264337593543950335", "depositos", "1", "79228162514264337593543950335", false)]
    [InlineData("79228162514264337593543950335", "depositos", "0.01", "79228162514264337593543950335", false)]
    [InlineData("79228162514264337593543950335", "saques", "0.01", "79228162514264337593543950335", false)]
    [InlineData("79228162514264337593543950335", "saques", "1", "79228162514264337593543950334", true)]
    [InlineData("79228162514264337593543950335", "saques", "79228162514264337593543950335", "0", true)]
    [InlineData("792281625142643375935439503.35", "depositos", "0.01", "792281625142643375935439503.35", false)]
    [InlineData("792281625142643375935439503.35", "depositos", "0.05", "792281625142643375935439503.40", true)]
    [InlineData("0", "depositos", "10.005", "0", false)]
    [InlineData("0", "saques", "10.005", "0", false)]
    [InlineData("100", "depositos", "10.005", "100", false)]
    [InlineData("100", "saques", "10.005", "100", false)]
    [InlineData("100", "saques", "10.000", "90", true)]
    public async Task HistoricoPreservaFronteirasN01AN13(string inicial, string op, string valor, string esperado, bool aceita)
    {
        using var banco = new SqlServerFixture();
        using var api = new ApiCenario(banco);
        var id = await api.Criar();
        if (inicial != "0") Assert.True((await api.Mover(id,"depositos",inicial)).IsSuccessStatusCode);
        using var db = banco.Context();
        var antes = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.CountAsync(db.Movimentacoes);
        Assert.Equal(aceita, (await api.Mover(id,op,valor)).IsSuccessStatusCode);
        var rows = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(db.Movimentacoes.OrderBy(x=>x.Sequencia));
        Assert.Equal(antes+(aceita?1:0), rows.Count);
        var reconstruida=Finance.Domain.Entities.Conta.Restaurar("Ana",0m);
        var cultura=System.Globalization.CultureInfo.InvariantCulture;
        foreach(var r in rows) {
            var v=r.ValorInteiro+r.ValorCentavos/100m;
            if(r.Tipo==1) reconstruida.Depositar(v); else reconstruida.Sacar(v);
            Assert.Equal(reconstruida.Saldo, r.SaldoResultanteInteiro+r.SaldoResultanteCentavos/100m);
        }
        var saldo=decimal.Parse(esperado,cultura);
        Assert.Equal(saldo,reconstruida.Saldo);
        var extrato=await ExtratoHttpTests.Ler(api,$"/api/contas/{id}/extrato");
        Assert.Equal(saldo.ToString("F2",cultura),extrato.GetProperty("saldoPosicao").GetString());
        if(aceita) Assert.Equal(decimal.Parse(valor,cultura).ToString("F2",cultura),extrato.GetProperty("movimentos")[0].GetProperty("valor").GetString());
    }}
