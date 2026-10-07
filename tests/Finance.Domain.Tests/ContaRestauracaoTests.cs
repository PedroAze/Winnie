using Finance.Domain.Entities;
namespace Finance.Domain.Tests;

public class ContaRestauracaoTests
{
    [Theory]
    [InlineData("0")]
    [InlineData("60.25")]
    [InlineData("79228162514264337593543950335")]
    [InlineData("792281625142643375935439503.4")]
    public void RestauraEstadoValido(string saldo)
    {
        var valor = decimal.Parse(saldo, System.Globalization.CultureInfo.InvariantCulture);
        var conta = Conta.Restaurar("Ana  Cláudia", valor);
        Assert.Equal("Ana  Cláudia", conta.Titular);
        Assert.Equal(valor, conta.Saldo);
        Assert.Equal(0m, new Conta("Ana").Saldo);
    }
    [Fact] public void RejeitaNulo() => Assert.Throws<ArgumentNullException>(() => Conta.Restaurar(null!, 0m));
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" Ana")]
    [InlineData("Ana ")]
    public void RejeitaTitularNaoNormalizado(string titular) =>
        Assert.Throws<ArgumentException>(() => Conta.Restaurar(titular, 0m));
    [Theory]
    [InlineData("-1")]
    [InlineData("0.001")]
    public void RejeitaSaldoInvalido(string saldo) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Conta.Restaurar("Ana",
            decimal.Parse(saldo, System.Globalization.CultureInfo.InvariantCulture)));
}
