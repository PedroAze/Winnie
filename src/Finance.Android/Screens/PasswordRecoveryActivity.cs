namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.PasswordRecoveryActivity", Label = "Recuperar acesso", Exported = false)]
public sealed class PasswordRecoveryActivity : ScreenBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        SetUpScreen("Recuperar acesso", "Solicite um código por email e depois escolha uma nova senha.");
        var email = AddEmailField();
        AddButton("Enviar codigo", async () =>
        {
            if (!Required(email, "Informe seu email.")) return;
            await AppServices.Api.Send(HttpMethod.Post, "auth/forgotPassword", new { email = email.Text!.Trim() }, false);
            Status.Text = "Se o cadastro permitir, o código será enviado. Confira a caixa local do PC (Mailpit).";
        });
        AddSection("Já recebeu o código?");
        var code = AddField("Codigo de recuperacao recebido por email");
        AddText("Nova senha: pelo menos 6 caracteres, com maiúscula, minúscula, número e símbolo.");
        var newPasswordField = AddField("Nova senha", true);
        AddButton("Salvar nova senha", async () =>
        {
            if (!Required(email, "Informe seu email.") || !Required(code, "Informe o código recebido.")
                || !Required(newPasswordField, "Informe a nova senha.")) return;
            await AppServices.Api.Send(HttpMethod.Post, "auth/resetPassword", new { email = email.Text!.Trim(), resetCode = code.Text!.Trim(), newPassword = newPasswordField.Text }, false);
            code.Text = ""; newPasswordField.Text = "";
            Status.Text = "Senha alterada. Volte para entrar com a nova senha.";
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
