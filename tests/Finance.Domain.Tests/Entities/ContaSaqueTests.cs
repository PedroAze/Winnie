using Finance.Domain.Entities;
using Finance.Domain.Exceptions;

namespace Finance.Domain.Tests.Entities;

public class ContaSaqueTests
{
    public static TheoryData<decimal, decimal, decimal> SaquesValidos => new()
    {
        { 100m, 40m, 60m },
        { 100m, 100m, 0m },
        { 25.50m, 0.01m, 25.49m },
        { 100m, 10.000m, 90m },
        { 1_000_000_000m, 1_000_000_000m, 0m }
    };

    [Theory]
    [MemberData(nameof(SaquesValidos))]
    [Trait("Cenario", "US3-AC01")]
    [Trait("Cenario", "US3-AC02")]
    [Trait("Cenario", "US3-AC06")]
    [Trait("Cenario", "US3-AC09")]
    [Trait("Cenario", "US3-AC10")]
    [Trait("Fronteira", "N13")]
    public void Sacar_ComValorDisponivel_DescontaExatamente(decimal saldo, decimal valor, decimal esperado)
    {
        var conta = new Conta("Ana");
        conta.Depositar(saldo);
        conta.Sacar(valor);
        Assert.Equal(esperado, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }

    public static TheoryData<decimal, decimal> ValoresInvalidos
    {
        get
        {
            var casos = new TheoryData<decimal, decimal>();
            foreach (var saldo in new[] { 0m, 100m })
            foreach (var valor in new[] { 0m, -0.00m, -10m, -0.01m, 0.001m, 10.005m })
                casos.Add(saldo, valor);
            return casos;
        }
    }

    [Theory]
    [MemberData(nameof(ValoresInvalidos))]
    [Trait("Cenario", "US3-AC05")]
    [Trait("Cenario", "US3-AC08")]
    [Trait("Fronteira", "N12")]
    public void Sacar_ComValorInvalido_RejeitaArgumentoAntesDoSaldo(decimal saldo, decimal valor)
    {
        var conta = new Conta("Ana");
        if (saldo > 0m)
            conta.Depositar(saldo);
        var erro = Assert.Throws<ArgumentOutOfRangeException>(() => conta.Sacar(valor));
        Assert.Equal("valor", erro.ParamName);
        Assert.Equal(saldo, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }

    public static TheoryData<decimal, decimal> SaldosInsuficientes => new()
    {
        { 100m, 100.01m }, { 0m, 0.01m }
    };

    [Theory]
    [MemberData(nameof(SaldosInsuficientes))]
    [Trait("Cenario", "US3-AC03")]
    [Trait("Cenario", "US3-AC04")]
    public void Sacar_AcimaDoSaldo_RejeitaSemAlterarEstado(decimal saldo, decimal valor)
    {
        var conta = new Conta("Ana");
        if (saldo > 0m)
            conta.Depositar(saldo);
        Assert.Throws<SaldoInsuficienteException>(() => conta.Sacar(valor));
        Assert.Equal(saldo, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }

    [Fact]
    [Trait("Cenario", "US3-AC07")]
    public void Sacar_AposRejeicao_UsaSaldoPreservado()
    {
        var conta = new Conta("Ana");
        conta.Depositar(100m);
        Assert.Equal(100m, conta.Saldo);
        conta.Depositar(25.50m);
        Assert.Throws<SaldoInsuficienteException>(() => conta.Sacar(200m));
        Assert.Equal(125.50m, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
        conta.Sacar(40m);
        Assert.Equal(85.50m, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }
}