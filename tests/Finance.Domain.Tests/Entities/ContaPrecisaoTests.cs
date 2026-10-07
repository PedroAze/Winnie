using Finance.Domain.Entities;
using Finance.Domain.Exceptions;

namespace Finance.Domain.Tests.Entities;

public class ContaPrecisaoTests
{
    public static TheoryData<decimal, decimal, decimal> DepositosExatos => new()
    {
        { 0m, 0.01m, 0.01m },
        { 0.99m, 0.01m, 1m },
        { 0m, decimal.MaxValue, decimal.MaxValue },
        { 792281625142643375935439503.35m, 0.05m, 792281625142643375935439503.40m }
    };

    [Theory]
    [MemberData(nameof(DepositosExatos))]
    [Trait("Fronteira", "N01")]
    [Trait("Fronteira", "N02")]
    [Trait("Fronteira", "N04")]
    [Trait("Fronteira", "N11")]
    public void Depositar_NasFronteirasRepresentaveis_PreservaResultadoExato(
        decimal saldo, decimal valor, decimal esperado)
    {
        var conta = new Conta("Ana");
        if (saldo > 0m)
            conta.Depositar(saldo);
        conta.Depositar(valor);
        Assert.Equal(esperado, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }

    public static TheoryData<decimal> ValoresQueExcedemCapacidade => new() { 1m, 0.01m };

    [Theory]
    [MemberData(nameof(ValoresQueExcedemCapacidade))]
    [Trait("Cenario", "US2-AC06")]
    [Trait("Fronteira", "N05")]
    [Trait("Fronteira", "N06")]
    public void Depositar_AcimaDaCapacidade_RejeitaSemAlterarEstado(decimal valor)
    {
        var conta = new Conta("Ana");
        conta.Depositar(decimal.MaxValue);
        Assert.Throws<OverflowException>(() => conta.Depositar(valor));
        Assert.Equal(decimal.MaxValue, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }

    [Fact]
    [Trait("Fronteira", "N10")]
    public void Depositar_ComResultadoInexato_RejeitaSemAlterarEstado()
    {
        var conta = new Conta("Ana");
        conta.Depositar(792281625142643375935439503.35m);
        Assert.Throws<PrecisaoMonetariaException>(() => conta.Depositar(0.01m));
        Assert.Equal(792281625142643375935439503.35m, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }
    public static TheoryData<decimal, decimal, decimal> SaquesExatos => new()
    {
        { 10m, 0.01m, 9.99m },
        { decimal.MaxValue, 1m, 79228162514264337593543950334m },
        { decimal.MaxValue, decimal.MaxValue, 0m }
    };

    [Theory]
    [MemberData(nameof(SaquesExatos))]
    [Trait("Fronteira", "N03")]
    [Trait("Fronteira", "N08")]
    [Trait("Fronteira", "N09")]
    public void Sacar_NasFronteirasRepresentaveis_PreservaResultadoExato(
        decimal saldo, decimal valor, decimal esperado)
    {
        var conta = new Conta("Ana");
        conta.Depositar(saldo);
        conta.Sacar(valor);
        Assert.Equal(esperado, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }

    [Fact]
    [Trait("Fronteira", "N07")]
    public void Sacar_ComResultadoInexato_RejeitaSemAlterarEstado()
    {
        var conta = new Conta("Ana");
        conta.Depositar(decimal.MaxValue);
        Assert.Throws<PrecisaoMonetariaException>(() => conta.Sacar(0.01m));
        Assert.Equal(decimal.MaxValue, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }
}