using Finance.Mobile.Core.Capture;

namespace Finance.Mobile.Core.Tests;

public class AccessCodeFilterTests
{
    [Theory]
    [InlineData("Banco", "Seu codigo de acesso e 123456")]
    [InlineData("Codigo de verificacao", "Use 654321 para entrar")]
    public void UnaccentedAccessCodeIsRecognized(string title, string text) =>
        Assert.True(AccessCodeFilter.IsAccessCode(title, text));

    // Regression: the accented phrases were saved as "c?digo" and "verifica??o" since the first
    // commit, so a real bank notification ("código de acesso") was captured and sent to the API.
    [Theory]
    [InlineData("Banco", "Seu código de acesso é 123456")]
    [InlineData("Código de verificação", "Use 654321 para entrar")]
    [InlineData("SEU CÓDIGO DE ACESSO", "123456")]
    [InlineData("Banco", "Código de verificação:  654321")]
    [InlineData("Banco", "Seu código  de\nacesso é 123456")]
    public void AccentedOrSpacedAccessCodeIsRecognized(string title, string text) =>
        Assert.True(AccessCodeFilter.IsAccessCode(title, text));

    [Fact]
    public void PhraseSplitBetweenTitleAndTextIsRecognized() =>
        Assert.True(AccessCodeFilter.IsAccessCode("Seu código", "de acesso é 123456"));

    [Theory]
    [InlineData("Compra aprovada", "Compra de R$ 52,90 em MERCADO no cartão final 1234")]
    [InlineData("Pix recebido", "Você recebeu R$ 100,00 de Maria")]
    [InlineData("", "")]
    public void FinancialNotificationIsNotAnAccessCode(string title, string text) =>
        Assert.False(AccessCodeFilter.IsAccessCode(title, text));
}
