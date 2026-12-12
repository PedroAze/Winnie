using Finance.Domain.Assistente;

namespace Finance.Domain.Tests.Assistente;

public sealed class InvestmentDescriptionTests
{
    [Theory]
    [InlineData("APLIC RDB")]
    [InlineData("RESGATE RDB")]
    [InlineData("Aplicação CDB")]
    [InlineData("Resgate poupança")]
    [InlineData("Transferência para cofrinhos")]
    [InlineData("Guardado na caixinha")]
    public void RecognizesMovingMoneyIntoOrOutOfInvestments(string description)
        => Assert.True(InvestmentDescription.DescribesInvestmentMovement(description));

    [Theory]
    [InlineData("PAGAMENTO APLICATIVO TRANSPORTE")] // "APLIC" only as a whole word
    [InlineData("RENDIMENTO")]                      // interest is real income...
    [InlineData("RENDIMENTO APLIC RDB")]            // ...even when it names the investment
    [InlineData("PIX ENVIADO ACME INVESTIMENTO")]   // may be a payment to a company
    [InlineData("SUPERMERCADO")]
    [InlineData("")]
    [InlineData(null)]
    public void IgnoresDescriptionsThatAreNotMoneyChangingPlaces(string? description)
        => Assert.False(InvestmentDescription.DescribesInvestmentMovement(description));
}
