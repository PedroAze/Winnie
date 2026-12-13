using Finance.Mobile.Core.Capture;

namespace Finance.Mobile.Core.Tests;

public class AccessCodeFilterTests
{
    [Theory]
    [InlineData("Banco", "Seu codigo de acesso e 123456")]
    [InlineData("Codigo de verificacao", "Use 654321 para entrar")]
    public void UnaccentedAccessCodeIsRecognized(string title, string text) =>
        Assert.True(AccessCodeFilter.IsAccessCode(title, text));

    [Theory]
    [InlineData("Compra aprovada", "Compra de R$ 52,90 em MERCADO no cartão final 1234")]
    [InlineData("Pix recebido", "Você recebeu R$ 100,00 de Maria")]
    [InlineData("", "")]
    public void FinancialNotificationIsNotAnAccessCode(string title, string text) =>
        Assert.False(AccessCodeFilter.IsAccessCode(title, text));
}
