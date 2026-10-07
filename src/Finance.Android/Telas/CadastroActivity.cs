namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.CadastroActivity", Label = "Criar cadastro", Exported = false)]
public sealed class CadastroActivity : TelaBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        Montar("Criar seu acesso", "Cadastre um email e confirme a mensagem recebida antes de entrar.");
        var email = CampoEmail();
        Texto("Senha do assistente: pelo menos 6 caracteres, com maiúscula, minúscula, número e símbolo.");
        var senha = Campo("Senha", true);
        Botao("Cadastrar", async () =>
        {
            if (!Obrigatorio(email, "Informe seu email.") || !Obrigatorio(senha, "Informe uma senha.")) return;
            await AppServices.Api.Enviar(HttpMethod.Post, "auth/register", new { email = email.Text!.Trim(), password = senha.Text }, false);
            senha.Text = "";
            Status.Text = "Cadastro enviado. Confirme o email na caixa local do PC (Mailpit) e volte para entrar.";
        }, EstiloBotao.Principal);
        Botao("Reenviar confirmacao", async () =>
        {
            if (!Obrigatorio(email, "Informe seu email.")) return;
            await AppServices.Api.Enviar(HttpMethod.Post, "auth/resendConfirmationEmail", new { email = email.Text!.Trim() }, false);
            Status.Text = "Se houver confirmação pendente, confira a caixa de email no PC.";
        });
        Botao("Voltar para entrar", () => { senha.Text = ""; Finish(); return Task.CompletedTask; });
    }
}
