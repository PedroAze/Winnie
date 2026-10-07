namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.AcessoActivity", Label = "Acesso", Exported = false)]
public class AcessoActivity : TelaBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        Montar("Assistente financeiro", "Entre para organizar suas entradas e despesas.");
        if (AppServices.Sessao.RevogacaoPendente)
            Status.Text = "Acesso local encerrado. Revogação no servidor ainda não confirmada.";
        var email = CampoEmail();
        var senha = Campo("Senha", true);
        Botao("Entrar", async () =>
        {
            if (!Obrigatorio(email, "Informe seu email.") || !Obrigatorio(senha, "Informe sua senha.")) return;
            Captura.EstadoCaptura.Pausar();
            await AppServices.Api.Entrar(email.Text!.Trim(), senha.Text!);
            senha.Text = "";
            Abrir<DashboardActivity>();
            Finish();
        }, EstiloBotao.Principal);
        Botao("Continuar sessao", () =>
        {
            if (AppServices.Sessao.Atual is null) { Status.Text = "Entre com email e senha."; return Task.CompletedTask; }
            Abrir<DashboardActivity>(); Finish(); return Task.CompletedTask;
        });
        Botao("Criar cadastro", () => { Abrir<CadastroActivity>(); Status.Text = ""; return Task.CompletedTask; });
        Botao("Esqueci minha senha", () => { Abrir<RecuperacaoActivity>(); Status.Text = ""; return Task.CompletedTask; });
        Texto("Use a senha do assistente. Nunca informe sua senha bancária.");
    }
}
