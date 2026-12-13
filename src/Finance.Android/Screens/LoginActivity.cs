using Finance.Mobile.Core.Presentation;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.LoginActivity", Label = "Acesso", Exported = false)]
public class LoginActivity : ScreenBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        SetUpScreen("Assistente financeiro", "Entre para organizar suas entradas e despesas.");
        if (AppServices.Session.RevocationPending)
            Status.Text = "Acesso local encerrado. Revogação no servidor ainda não confirmada.";
        var email = AddEmailField();
        var password = AddField("Senha", true);
        AddButton("Entrar", async () =>
        {
            Capture.CaptureState.Pause();
            var result = await new SignInService(AppServices.Api).SignIn(email.Text, password.Text);
            if (!result.Succeeded)
            {
                ShowFailure(result.Message!, email, password);
                return;
            }
            password.Text = "";
            Open<DashboardActivity>();
            Finish();
        }, ButtonStyle.Primary);
        AddButton("Continuar sessao", () =>
        {
            if (AppServices.Session.Current is null) { Status.Text = "Entre com email e senha."; return Task.CompletedTask; }
            Open<DashboardActivity>(); Finish(); return Task.CompletedTask;
        });
        AddButton("Criar cadastro", () => { Open<SignUpActivity>(); Status.Text = ""; return Task.CompletedTask; });
        AddButton("Esqueci minha senha", () => { Open<PasswordRecoveryActivity>(); Status.Text = ""; return Task.CompletedTask; });
        AddText("Use a senha do assistente. Nunca informe sua senha bancária.");
    }

    // A missing field gets the focus and the inline error, as Required did before SignInService.
    private void ShowFailure(string message, EditText email, EditText password)
    {
        var field = message switch
        {
            SignInService.EmailRequired => email,
            SignInService.PasswordRequired => password,
            _ => null
        };
        if (field is not null)
        {
            field.Error = message;
            field.RequestFocus();
        }
        Status.Text = message;
    }
}
