using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class AccountAccessTests
{
    [Fact]
    public async Task RegisteringSendsTheTrimmedEmailAndThePasswordAsTyped()
    {
        var api = new RoutedApi().Respond("auth/register", () => new HttpResponseMessage(HttpStatusCode.OK));

        await new AccountAccessService(api.Client).RegisterAsync("  ana@exemplo.com ", " Senha#1 ");

        Assert.Equal(HttpMethod.Post, api.Methods.Single());
        Assert.Equal("{\"email\":\"ana@exemplo.com\",\"password\":\" Senha#1 \"}", api.Bodies.Single());
    }

    [Fact]
    public async Task NoCallCarriesASessionToken()
    {
        // These calls happen before signing in; a stale token on the device must not go with them.
        var api = new RoutedApi()
            .Respond("auth/register", () => new HttpResponseMessage(HttpStatusCode.OK))
            .Respond("auth/resendConfirmationEmail", () => new HttpResponseMessage(HttpStatusCode.OK))
            .Respond("auth/forgotPassword", () => new HttpResponseMessage(HttpStatusCode.OK))
            .Respond("auth/resetPassword", () => new HttpResponseMessage(HttpStatusCode.OK));
        var service = new AccountAccessService(api.Client);

        await service.RegisterAsync("a@b.c", "Senha#1");
        await service.ResendConfirmationAsync("a@b.c");
        await service.RequestResetCodeAsync("a@b.c");
        await service.ResetPasswordAsync("a@b.c", "123", "Senha#1");

        Assert.Equal(4, api.Authorizations.Count);
        Assert.All(api.Authorizations, Assert.Null);
    }

    [Fact]
    public async Task ResendingAndRequestingACodeSendOnlyTheTrimmedEmail()
    {
        var api = new RoutedApi()
            .Respond("auth/resendConfirmationEmail", () => new HttpResponseMessage(HttpStatusCode.OK))
            .Respond("auth/forgotPassword", () => new HttpResponseMessage(HttpStatusCode.OK));
        var service = new AccountAccessService(api.Client);

        await service.ResendConfirmationAsync(" ana@exemplo.com");
        await service.RequestResetCodeAsync("ana@exemplo.com ");

        Assert.Equal(["/api/assistant/auth/resendConfirmationEmail", "/api/assistant/auth/forgotPassword"], api.Calls);
        Assert.All(api.Bodies, body => Assert.Equal("{\"email\":\"ana@exemplo.com\"}", body));
    }

    [Fact]
    public async Task ResettingTrimsTheEmailAndTheCodeButNotTheNewPassword()
    {
        var api = new RoutedApi().Respond("auth/resetPassword", () => new HttpResponseMessage(HttpStatusCode.OK));

        await new AccountAccessService(api.Client).ResetPasswordAsync(" ana@exemplo.com ", " ABC123 ", " Nova#1 ");

        Assert.Equal("{\"email\":\"ana@exemplo.com\",\"resetCode\":\"ABC123\",\"newPassword\":\" Nova#1 \"}", api.Bodies.Single());
    }

    [Fact]
    public async Task ARefusedRequestIsAFailureAboutTheFields()
    {
        var api = new RoutedApi().Fail("auth/resetPassword", HttpStatusCode.BadRequest);

        var failure = await Assert.ThrowsAsync<ApiFailure>(
            () => new AccountAccessService(api.Client).ResetPasswordAsync("a@b.c", "errado", "Nova#1"));

        Assert.Equal(HttpStatusCode.BadRequest, failure.Status);
    }

    [Theory]
    [InlineData(null, "Senha#1", AccessField.Email)]
    [InlineData("  ", "Senha#1", AccessField.Email)]
    [InlineData("a@b.c", "", AccessField.Password)]
    [InlineData("", "", AccessField.Email)]
    public void SignUpAsksForTheFirstMissingField(string? email, string? password, AccessField expected) =>
        Assert.Equal(expected, AccountAccessService.CheckSignUp(email, password)?.Field);

    [Fact]
    public void SignUpMessagesMatchTheOldScreen()
    {
        Assert.Equal(new AccessProblem(AccessField.Email, "Informe seu email."), AccountAccessService.CheckSignUp("", "x"));
        Assert.Equal(new AccessProblem(AccessField.Password, "Informe uma senha."), AccountAccessService.CheckSignUp("a@b.c", " "));
        Assert.Null(AccountAccessService.CheckSignUp("a@b.c", "x"));
    }

    [Fact]
    public void ResetAsksForEmailThenCodeThenNewPassword()
    {
        Assert.Equal(AccessField.Email, AccountAccessService.CheckReset("", "", "")?.Field);
        Assert.Equal(new AccessProblem(AccessField.Code, "Informe o código recebido."), AccountAccessService.CheckReset("a@b.c", " ", ""));
        Assert.Equal(new AccessProblem(AccessField.Password, "Informe a nova senha."), AccountAccessService.CheckReset("a@b.c", "123", null));
        Assert.Null(AccountAccessService.CheckReset("a@b.c", "123", "x"));
    }

    [Fact]
    public void AnEmailIsAllThatResendingNeeds()
    {
        Assert.Equal(AccessField.Email, AccountAccessService.CheckEmail("\t")?.Field);
        Assert.Null(AccountAccessService.CheckEmail("a@b.c"));
    }

    [Theory]
    [InlineData("Senha#1")]
    [InlineData("aB3!xy")]
    [InlineData("Senha1é")] // Identity counts an accented letter as a symbol
    [InlineData("Ab1 cd")]  // and a space too
    public void PasswordsTheApiAcceptsPass(string password) =>
        Assert.Null(AccountAccessService.CheckPasswordRule(password));

    [Theory]
    [InlineData(null)]
    [InlineData("aB3!x")]    // 5 characters
    [InlineData("senha#1")]  // no uppercase
    [InlineData("SENHA#1")]  // no lowercase
    [InlineData("Senha#a")]  // no digit
    [InlineData("Senha12")]  // no symbol
    [InlineData("Ésenha1!")] // É is not an uppercase letter for Identity
    public void PasswordsTheApiRefusesAreCaughtBeforeSending(string? password) =>
        Assert.Equal(AccountAccessService.WeakPassword, AccountAccessService.CheckPasswordRule(password));
}
