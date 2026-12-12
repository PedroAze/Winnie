using Finance.Api.Assistant;

namespace Finance.Api.Tests.Assistant;

public sealed class PaymentIntermediaryTests
{
    [Theory]
    [InlineData("MERCADO PAGO")]
    [InlineData("MERCADOPAGO 1234")]
    [InlineData("PIX ENVIADO MERCADO PAGO")]
    [InlineData("Mercado Livre")]
    [InlineData("PAG*")]
    public void OnlyTheIntermediaryHidesTheSeller(string description)
        => Assert.True(PaymentIntermediaries.HidesTheSeller(description));

    [Theory]
    [InlineData("MERCADOPAGO*PADARIAZE")]  // the seller follows the intermediary
    [InlineData("PICPAY*JOAO")]
    [InlineData("LOJA DO ZE")]             // no intermediary
    [InlineData("SUPERMERCADO EXTRA")]     // "mercado" alone is not an intermediary
    [InlineData("PIX ENVIADO")]            // generic, but no intermediary: the length rule decides
    public void VisibleSellerHidesNothing(string description)
        => Assert.False(PaymentIntermediaries.HidesTheSeller(description));

    [Fact]
    public void RuleKeyIsNullForIntermediaryAndDescriptionWithoutLetters()
    {
        Assert.Null(PersonalCategories.RuleKey("MERCADO PAGO 0001"));
        Assert.Null(PersonalCategories.RuleKey("99 1234"));
        Assert.Equal("MERCADOPAGOPADARIAZE", PersonalCategories.RuleKey("MERCADOPAGO*PADARIAZE 0001"));
    }
}
