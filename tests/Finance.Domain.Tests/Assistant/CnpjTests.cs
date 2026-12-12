using Finance.Domain.Assistant;

namespace Finance.Domain.Tests.Assistant;

public sealed class CnpjTests
{
    [Theory]
    [InlineData("Compra CNPJ 19.131.243/0001-97", "19131243000197")]
    [InlineData("sem identificador", null)]
    [InlineData("00.000.000/0000-00", null)]
    [InlineData("19.131.243/0001-98", null)]
    public void Extracts_only_a_cnpj_with_valid_check_digits(string text, string? expected)
        => Assert.Equal(expected, Cnpj.ExtractValid(text));
}
