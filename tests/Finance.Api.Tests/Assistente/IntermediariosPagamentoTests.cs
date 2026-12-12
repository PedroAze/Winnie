using Finance.Api.Assistant;

namespace Finance.Api.Tests.Assistente;

public sealed class IntermediariosPagamentoTests
{
    [Theory]
    [InlineData("MERCADO PAGO")]
    [InlineData("MERCADOPAGO 1234")]
    [InlineData("PIX ENVIADO MERCADO PAGO")]
    [InlineData("Mercado Livre")]
    [InlineData("PAG*")]
    public void SoOIntermediarioEscondeOVendedor(string descricao)
        => Assert.True(PaymentIntermediaries.HidesTheSeller(descricao));

    [Theory]
    [InlineData("MERCADOPAGO*PADARIAZE")]  // o vendedor aparece depois do intermediário
    [InlineData("PICPAY*JOAO")]
    [InlineData("LOJA DO ZE")]             // sem intermediário
    [InlineData("SUPERMERCADO EXTRA")]     // "mercado" sozinho não é intermediário
    [InlineData("PIX ENVIADO")]            // genérico, mas sem intermediário: fica com a regra de tamanho
    public void VendedorVisivelNaoEscondeNada(string descricao)
        => Assert.False(PaymentIntermediaries.HidesTheSeller(descricao));

    [Fact]
    public void ChaveDeRegraEhNulaParaIntermediarioEDescricaoSemLetras()
    {
        Assert.Null(PersonalCategories.RuleKey("MERCADO PAGO 0001"));
        Assert.Null(PersonalCategories.RuleKey("99 1234"));
        Assert.Equal("MERCADOPAGOPADARIAZE", PersonalCategories.RuleKey("MERCADOPAGO*PADARIAZE 0001"));
    }
}
