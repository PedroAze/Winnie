using Finance.Domain.Entities;

namespace Finance.Domain.Tests.Entities;

public class ContaDepositoTests
{
    public static TheoryData<decimal> ValoresValidos => new()
    {
        100m, 10.000m, 1_000_000_000m
    };

    [Theory]
    [MemberData(nameof(ValoresValidos))]
    [Trait("Cenario", "US2-AC01")]
    [Trait("Cenario", "US2-AC07")]
    [Trait("Cenario", "US2-AC09")]
    public void Depositar_ComValorValido_AumentaSaldo(decimal valor)
    {
        var conta = new Conta("Ana");
        conta.Depositar(valor);
        Assert.Equal(valor, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }

    [Fact]
    [Trait("Cenario", "US2-AC02")]
    public void Depositar_VariasVezes_AcumulaSaldo()
    {
        var conta = new Conta("Ana");
        conta.Depositar(100m);
        conta.Depositar(25.50m);
        Assert.Equal(125.50m, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }

    [Fact]
    [Trait("Cenario", "US2-AC04")]
    public void Depositar_Decimos_PreservaExatidao()
    {
        var conta = new Conta("Ana");
        conta.Depositar(0.10m);
        conta.Depositar(0.20m);
        Assert.Equal(0.30m, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }

    [Fact]
    [Trait("Cenario", "US2-AC08")]
    public void Depositar_EmContaHomonima_NaoAlteraOutraConta()
    {
        var conta = new Conta("Ana Silva");
        var outra = new Conta("Ana Silva");
        conta.Depositar(50m);
        Assert.Equal(50m, conta.Saldo);
        Assert.Equal(0m, outra.Saldo);
        Assert.Equal("Ana Silva", conta.Titular);
        Assert.Equal("Ana Silva", outra.Titular);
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
    [Trait("Cenario", "US2-AC03")]
    [Trait("Cenario", "US2-AC05")]
    [Trait("Fronteira", "N12")]
    public void Depositar_ComValorInvalido_RejeitaSemAlterarEstado(decimal saldo, decimal valor)
    {
        var conta = new Conta("Ana");
        if (saldo > 0m)
            conta.Depositar(saldo);
        var erro = Assert.Throws<ArgumentOutOfRangeException>(() => conta.Depositar(valor));
        Assert.Equal("valor", erro.ParamName);
        Assert.Equal(saldo, conta.Saldo);
        Assert.Equal("Ana", conta.Titular);
    }
}