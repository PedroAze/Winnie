using Finance.Mobile.Core.Presentation;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.SignUpActivity", Label = "Criar cadastro", Exported = false)]
public sealed class SignUpActivity : ScreenBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        var access = new AccountAccessService(AppServices.Api);
        SetUpScreen("Criar seu acesso", "Cadastre um email e confirme a mensagem recebida antes de entrar.");
        var email = AddEmailField();
        AddText(AccountAccessService.PasswordRule);
        var password = AddField("Senha", true);
        AddButton("Cadastrar", async () =>
        {
            if (!Required(email, AccountAccessService.EmailRequired) || !Required(password, AccountAccessService.PasswordRequired)) return;
            await access.RegisterAsync(email.Text!, password.Text!);
            password.Text = "";
            Status.Text = AccountAccessService.Registered;
        }, ButtonStyle.Primary);
        AddButton("Reenviar confirmacao", async () =>
        {
            if (!Required(email, AccountAccessService.EmailRequired)) return;
            await access.ResendConfirmationAsync(email.Text!);
            Status.Text = AccountAccessService.ConfirmationResent;
        });
        AddButton("Voltar para entrar", () => { password.Text = ""; Finish(); return Task.CompletedTask; });
    }
}
