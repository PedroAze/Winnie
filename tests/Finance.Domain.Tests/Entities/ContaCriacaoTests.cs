using Finance.Domain.Entities;

namespace Finance.Domain.Tests.Entities;

public class ContaCriacaoTests
{
    [Fact]
    [Trait("Cenario", "US1-AC01")]
    public void Construtor_ComNomeValido_IniciaComTitularESaldoZero()
    {
        var conta = new Conta("Ana Silva");

        Assert.Equal("Ana Silva", conta.Titular);
        Assert.Equal(0m, conta.Saldo);
    }

    [Fact]
    [Trait("Cenario", "US1-AC02")]
    public void Construtor_ComTitularNulo_RejeitaArgumento()
    {
        var erro = Assert.Throws<ArgumentNullException>(() => new Conta(null!));

        Assert.Equal("titular", erro.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\r\n")]
    [Trait("Cenario", "US1-AC02")]
    public void Construtor_ComTitularEmBranco_RejeitaArgumento(string titular)
    {
        var erro = Assert.Throws<ArgumentException>(() => new Conta(titular));

        Assert.Equal("titular", erro.ParamName);
    }

    [Theory]
    [InlineData("  Ana Silva  ", "Ana Silva")]
    [InlineData("  Ana  Cláudia  ", "Ana  Cláudia")]
    [InlineData("\tAna  Cláudia\r\n", "Ana  Cláudia")]
    [Trait("Cenario", "US1-AC03")]
    [Trait("Cenario", "US1-AC04")]
    public void Construtor_NormalizaSomenteExtremidades(string informado, string esperado)
    {
        var conta = new Conta(informado);

        Assert.Equal(esperado, conta.Titular);
        Assert.Equal(0m, conta.Saldo);
    }

    [Fact]
    [Trait("Cenario", "US1-AC05")]
    public void Construtor_ComMesmoNome_CriaContasIndependentes()
    {
        var primeira = new Conta("Ana Silva");
        var segunda = new Conta("Ana Silva");

        Assert.NotSame(primeira, segunda);
        Assert.NotEqual(primeira, segunda);
        Assert.Equal(0m, primeira.Saldo);
        Assert.Equal(0m, segunda.Saldo);
    }
}
