using System.Net;
using Finance.App.Ui.Pages;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.App.Ui.Tests;

public class SignUpTests : BunitContext
{
    private readonly FakeApi api;
    private readonly List<string> bodies = [];

    public SignUpTests()
    {
        api = FakeApi.AddTo(this);
        api.Respond = async request =>
        {
            bodies.Add(await request.Content!.ReadAsStringAsync());
            return new HttpResponseMessage(HttpStatusCode.OK);
        };
    }

    private static string? Status(IRenderedComponent<SignUp> page) => page.FindAll("p.status").SingleOrDefault()?.TextContent;

    [Fact]
    public void ARegistrationSendsTheAccountClearsThePasswordAndSaysWhatToDoNext()
    {
        var page = Render<SignUp>();

        page.Find("#email").Input(" ana@exemplo.com ");
        page.Find("#password").Input("Senha#1");
        page.Find("form").Submit();

        page.WaitForAssertion(() => Assert.Equal(AccountAccessService.Registered, Status(page)));
        Assert.Equal(["/api/assistant/auth/register"], api.Paths);
        Assert.Equal(["{\"email\":\"ana@exemplo.com\",\"password\":\"Senha#1\"}"], bodies);
        Assert.Equal("", page.Find("#password").GetAttribute("value") ?? "");
        Assert.Null(api.Session.Current);
    }

    [Fact]
    public void AMissingEmailPointsAtTheFieldWithoutCallingTheApi()
    {
        var page = Render<SignUp>();

        page.Find("form").Submit();

        Assert.Equal(AccountAccessService.EmailRequired, page.Find("[role=alert]").TextContent);
        Assert.Equal("true", page.Find("#email").GetAttribute("aria-invalid"));
        Assert.False(page.Find("#password").HasAttribute("aria-invalid"));
        JSInterop.VerifyFocusAsyncInvoke();
        Assert.Empty(api.Paths);
    }

    [Theory]
    [InlineData("senha#1")]
    [InlineData("Senha12")]
    [InlineData("Sa#1")]
    public void AWeakPasswordIsExplainedBeforeSending(string password)
    {
        var page = Render<SignUp>();

        page.Find("#email").Input("ana@exemplo.com");
        page.Find("#password").Input(password);
        page.Find("form").Submit();

        Assert.Equal(AccountAccessService.WeakPassword, page.Find("[role=alert]").TextContent);
        Assert.Equal("true", page.Find("#password").GetAttribute("aria-invalid"));
        Assert.Empty(api.Paths);
    }

    [Fact]
    public void ResendingNeedsOnlyTheEmail()
    {
        var page = Render<SignUp>();

        page.Find("button.resend").Click();
        Assert.Equal(AccountAccessService.EmailRequired, page.Find("[role=alert]").TextContent);
        Assert.Empty(api.Paths);

        page.Find("#email").Input("ana@exemplo.com");
        page.Find("button.resend").Click();

        page.WaitForAssertion(() => Assert.Equal(AccountAccessService.ConfirmationResent, Status(page)));
        Assert.Equal(["/api/assistant/auth/resendConfirmationEmail"], api.Paths);
        Assert.False(page.Find("#email").HasAttribute("aria-invalid"));
    }

    [Fact]
    public void ARefusalKeepsWhatWasTypedAndSaysSo()
    {
        // The API answers an email already in use with the same 400 as any other invalid field.
        api.Respond = _ => FakeApi.Status(HttpStatusCode.BadRequest);
        var page = Render<SignUp>();

        page.Find("#email").Input("ana@exemplo.com");
        page.Find("#password").Input("Senha#1");
        page.Find("form").Submit();

        page.WaitForAssertion(() => Assert.Equal(FailureMessage.Of(new ApiFailure(HttpStatusCode.BadRequest)), page.Find("[role=alert]").TextContent));
        Assert.Equal("Senha#1", page.Find("#password").GetAttribute("value"));
    }

    [Fact]
    public void WhileSendingTheFieldsAndBothButtonsAreDisabled()
    {
        var response = new TaskCompletionSource<HttpResponseMessage>();
        api.Respond = _ => response.Task;
        var page = Render<SignUp>();

        page.Find("#email").Input("ana@exemplo.com");
        page.Find("#password").Input("Senha#1");
        page.Find("form").Submit();

        Assert.True(page.Find("#email").HasAttribute("disabled"));
        Assert.True(page.Find("button.resend").HasAttribute("disabled"));
        Assert.Equal("Enviando...", page.Find("button.primary-button").TextContent.Trim());

        response.SetResult(new HttpResponseMessage(HttpStatusCode.OK));
        page.WaitForAssertion(() => Assert.False(page.Find("#email").HasAttribute("disabled")));
    }
}

public class PasswordRecoveryTests : BunitContext
{
    private readonly FakeApi api;
    private readonly List<string> bodies = [];

    public PasswordRecoveryTests()
    {
        api = FakeApi.AddTo(this);
        api.Respond = async request =>
        {
            bodies.Add(await request.Content!.ReadAsStringAsync());
            return new HttpResponseMessage(HttpStatusCode.OK);
        };
    }

    private static string? Status(IRenderedComponent<PasswordRecovery> page) => page.FindAll("p.status").SingleOrDefault()?.TextContent;

    [Fact]
    public void ACodeIsRequestedWithTheEmailAlone()
    {
        var page = Render<PasswordRecovery>();

        page.Find("#email").Input("ana@exemplo.com ");
        page.Find("button.send-code").Click();

        page.WaitForAssertion(() => Assert.Equal(AccountAccessService.CodeRequested, Status(page)));
        Assert.Equal(["/api/assistant/auth/forgotPassword"], api.Paths);
        Assert.Equal(["{\"email\":\"ana@exemplo.com\"}"], bodies);
    }

    [Fact]
    public void SavingAsksForEmailThenCodeThenNewPassword()
    {
        var page = Render<PasswordRecovery>();
        string Alert() => page.Find("[role=alert]").TextContent;

        page.Find("form").Submit();
        Assert.Equal(AccountAccessService.EmailRequired, Alert());

        page.Find("#email").Input("ana@exemplo.com");
        page.Find("form").Submit();
        Assert.Equal(AccountAccessService.CodeRequired, Alert());
        Assert.Equal("true", page.Find("#code").GetAttribute("aria-invalid"));

        page.Find("#code").Input("123456");
        page.Find("form").Submit();
        Assert.Equal(AccountAccessService.NewPasswordRequired, Alert());
        Assert.Equal("true", page.Find("#new-password").GetAttribute("aria-invalid"));

        page.Find("#new-password").Input("fraca");
        page.Find("form").Submit();
        Assert.Equal(AccountAccessService.WeakPassword, Alert());

        Assert.Empty(api.Paths);
    }

    [Fact]
    public void ANewPasswordIsSavedAndTheCodeAndPasswordAreCleared()
    {
        var page = Render<PasswordRecovery>();

        page.Find("#email").Input("ana@exemplo.com");
        page.Find("#code").Input(" 123456 ");
        page.Find("#new-password").Input("Nova#123");
        page.Find("form").Submit();

        page.WaitForAssertion(() => Assert.Equal(AccountAccessService.PasswordChanged, Status(page)));
        Assert.Equal(["{\"email\":\"ana@exemplo.com\",\"resetCode\":\"123456\",\"newPassword\":\"Nova#123\"}"], bodies);
        Assert.Equal("", page.Find("#code").GetAttribute("value") ?? "");
        Assert.Equal("", page.Find("#new-password").GetAttribute("value") ?? "");
        Assert.Equal("ana@exemplo.com", page.Find("#email").GetAttribute("value"));
    }

    [Fact]
    public void AWrongCodeIsAFailureAboutTheFields()
    {
        api.Respond = _ => FakeApi.Status(HttpStatusCode.BadRequest);
        var page = Render<PasswordRecovery>();

        page.Find("#email").Input("ana@exemplo.com");
        page.Find("#code").Input("000000");
        page.Find("#new-password").Input("Nova#123");
        page.Find("form").Submit();

        page.WaitForAssertion(() => Assert.Equal(FailureMessage.Of(new ApiFailure(HttpStatusCode.BadRequest)), page.Find("[role=alert]").TextContent));
    }

    [Fact]
    public void ThereIsNoButtonToClearTheDeviceAccess()
    {
        var page = Render<PasswordRecovery>();

        Assert.DoesNotContain(page.FindAll("button"), button => button.TextContent.Contains("Limpar"));
    }
}

public class LoginLinksTests : BunitContext
{
    public LoginLinksTests()
    {
        FakeApi.AddTo(this);
        Services.GetRequiredService<NavigationManager>().NavigateTo(Routes.Login);
    }

    private string CurrentPath => new Uri(Services.GetRequiredService<NavigationManager>().Uri).AbsolutePath;

    [Theory]
    [InlineData("button.sign-up", Routes.SignUp)]
    [InlineData("button.recover", Routes.PasswordRecovery)]
    public void TheLoginOpensSignUpAndRecovery(string button, string route)
    {
        var login = Render<Login>();

        login.Find(button).Click();

        Assert.Equal(route, CurrentPath);
    }
}
