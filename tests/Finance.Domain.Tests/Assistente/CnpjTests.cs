using Finance.Domain.Assistente;

namespace Finance.Domain.Tests.Assistente;

public sealed class CnpjTests
{
    [Theory]
    [InlineData("Compra CNPJ 19.131.243/0001-97", "19131243000197")]
    [InlineData("sem identificador", null)]
    [InlineData("00.000.000/0000-00", null)]
    [InlineData("19.131.243/0001-98", null)]
    public void ExtrairValido_ValidaDigitos(string texto, string? esperado)
        => Assert.Equal(esperado, Cnpj.ExtrairValido(texto));
}
