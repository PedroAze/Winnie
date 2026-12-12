namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.SignUpActivity", Label = "Criar cadastro", Exported = false)]
public sealed class SignUpActivity : ScreenBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        SetUpScreen("Criar seu acesso", "Cadastre um email e confirme a mensagem recebida antes de entrar.");
        var email = AddEmailField();
        AddText("Senha do assistente: pelo menos 6 caracteres, com maiúscula, minúscula, número e símbolo.");
        var password = AddField("Senha", true);
        AddButton("Cadastrar", async () =>
        {
            if (!Required(email, "Informe seu email.") || !Required(password, "Informe uma senha.")) return;
            await AppServices.Api.Send(HttpMethod.Post, "auth/register", new { email = email.Text!.Trim(), password = password.Text }, false);
            password.Text = "";
            Status.Text = "Cadastro enviado. Confirme o email na caixa local do PC (Mailpit) e volte para entrar.";
        }, ButtonStyle.Primary);
        AddButton("Reenviar confirmacao", async () =>
        {
            if (!Required(email, "Informe seu email.")) return;
            await AppServices.Api.Send(HttpMethod.Post, "auth/resendConfirmationEmail", new { email = email.Text!.Trim() }, false);
            Status.Text = "Se houver confirmação pendente, confira a caixa de email no PC.";
        });
        AddButton("Voltar para entrar", () => { password.Text = ""; Finish(); return Task.CompletedTask; });
    }
}
