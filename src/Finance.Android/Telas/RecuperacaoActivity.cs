namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.RecuperacaoActivity", Label = "Recuperar acesso", Exported = false)]
public sealed class RecuperacaoActivity : TelaBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        Montar("Recuperar acesso", "Solicite um código por email e depois escolha uma nova senha.");
        var email = CampoEmail();
        Botao("Enviar codigo", async () =>
        {
            if (!Obrigatorio(email, "Informe seu email.")) return;
            await AppServices.Api.Enviar(HttpMethod.Post, "auth/forgotPassword", new { email = email.Text!.Trim() }, false);
            Status.Text = "Se o cadastro permitir, o código será enviado. Confira a caixa local do PC (Mailpit).";
        });
        Secao("Já recebeu o código?");
        var codigo = Campo("Codigo de recuperacao recebido por email");
        Texto("Nova senha: pelo menos 6 caracteres, com maiúscula, minúscula, número e símbolo.");
        var nova = Campo("Nova senha", true);
        Botao("Salvar nova senha", async () =>
        {
            if (!Obrigatorio(email, "Informe seu email.") || !Obrigatorio(codigo, "Informe o código recebido.")
                || !Obrigatorio(nova, "Informe a nova senha.")) return;
            await AppServices.Api.Enviar(HttpMethod.Post, "auth/resetPassword", new { email = email.Text!.Trim(), resetCode = codigo.Text!.Trim(), newPassword = nova.Text }, false);
            codigo.Text = ""; nova.Text = "";
            Status.Text = "Senha alterada. Volte para entrar com a nova senha.";
        }, EstiloBotao.Principal);
        Botao("Voltar para entrar", () => { codigo.Text = ""; nova.Text = ""; Finish(); return Task.CompletedTask; });
        Secao("Recuperação deste aparelho");
        Botao("Limpar acesso deste aparelho", () =>
        {
            new AlertDialog.Builder(this).SetTitle("Remover acesso local?")!
                .SetMessage("Isso não exclui seu cadastro nem revoga sessões no servidor.")!
                .SetNegativeButton("Cancelar", (_, _) => { })!
                .SetPositiveButton("Remover", (_, _) =>
                {
                    Captura.EstadoCaptura.Pausar();
                    new Seguranca.CredenciaisProtegidas(Application.Context).Limpar();
                    Status.Text = "Acesso local removido. Entre novamente.";
                })!.Show();
            Status.Text = "Confirme a remoção na janela aberta.";
            return Task.CompletedTask;
        }, EstiloBotao.Destrutivo);
    }
}
