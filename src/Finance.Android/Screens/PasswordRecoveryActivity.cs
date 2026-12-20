using Finance.Mobile.Core.Presentation;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.PasswordRecoveryActivity", Label = "Recuperar acesso", Exported = false)]
public sealed class PasswordRecoveryActivity : ScreenBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        var access = new AccountAccessService(AppServices.Api);
        SetUpScreen("Recuperar acesso", "Solicite um código por email e depois escolha uma nova senha.");
        var email = AddEmailField();
        AddButton("Enviar codigo", async () =>
        {
            if (!Required(email, AccountAccessService.EmailRequired)) return;
            await access.RequestResetCodeAsync(email.Text!);
            Status.Text = AccountAccessService.CodeRequested;
        });
        AddSection("Já recebeu o código?");
        var code = AddField("Codigo de recuperacao recebido por email");
        AddText(AccountAccessService.NewPasswordRule);
        var newPasswordField = AddField("Nova senha", true);
        AddButton("Salvar nova senha", async () =>
        {
            if (!Required(email, AccountAccessService.EmailRequired) || !Required(code, AccountAccessService.CodeRequired)
                || !Required(newPasswordField, AccountAccessService.NewPasswordRequired)) return;
            await access.ResetPasswordAsync(email.Text!, code.Text!, newPasswordField.Text!);
            code.Text = ""; newPasswordField.Text = "";
            Status.Text = AccountAccessService.PasswordChanged;
        }, ButtonStyle.Primary);
        AddButton("Voltar para entrar", () => { code.Text = ""; newPasswordField.Text = ""; Finish(); return Task.CompletedTask; });
        AddSection("Recuperação deste aparelho");
        AddButton("Limpar acesso deste aparelho", () =>
        {
            new AlertDialog.Builder(this).SetTitle("Remover acesso local?")!
                .SetMessage("Isso não exclui seu cadastro nem revoga sessões no servidor.")!
                .SetNegativeButton("Cancelar", (_, _) => { })!
                .SetPositiveButton("Remover", (_, _) =>
                {
                    Capture.CaptureState.Pause();
                    new Security.ProtectedCredentials(Application.Context).Clear();
                    Status.Text = "Acesso local removido. Entre novamente.";
                })!.Show();
            Status.Text = "Confirme a remoção na janela aberta.";
            return Task.CompletedTask;
        }, ButtonStyle.Destructive);
    }
}
