using Finance.Mobile.Core.Api;
using Finance.Android.Preferencias;
namespace Finance.Android.Telas;
[Activity(Name = "br.com.finance.assistente.PerfilActivity", Label = "Meu perfil", Exported = false)]
public sealed class PerfilActivity : TelaBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state); Montar("Meu perfil", "Seus registros ficam separados dos de outras pessoas.");
        Secao("Identificação");
        var nome = Campo("Como voce quer ser chamado?");
        _ = CarregarPerfil(nome);
        Botao("Consultar perfil", async () => { var r = await AppServices.Api.Enviar(HttpMethod.Get, "perfil"); nome.Text = r.Dados.GetProperty("nomeExibicao").GetString(); Status.Text = "Perfil carregado."; });
        Botao("Salvar perfil", async () => { await AppServices.Api.Enviar(HttpMethod.Put, "perfil", new { nomeExibicao = nome.Text }); Status.Text = "Perfil salvo."; }, EstiloBotao.Principal);
        Secao("Registros", "As transações entram diretamente pelas conexões Open Finance.");
        Botao("Revisar pendências", () => { Abrir<RevisaoActivity>(); Status.Text = ""; return Task.CompletedTask; });
        Botao("Gerenciar regras de categoria", () => { Abrir<RegrasCategoriaActivity>(); return Task.CompletedTask; });
        Botao("Capturar notificações bancárias", () => { Abrir<OrigensActivity>(); return Task.CompletedTask; }, EstiloBotao.Principal);
        Secao("Open Finance", "Conecte uma instituição pelo fluxo seguro do Pluggy.");
        Botao("Conectar banco", () => { Abrir<ConectarOpenFinanceActivity>(); Status.Text = ""; return Task.CompletedTask; }, EstiloBotao.Principal);
        Botao("Ver conexões e transações", () => { Abrir<OpenFinanceActivity>(); Status.Text = ""; return Task.CompletedTask; });
        Secao("Sessão");
        Botao("Sair", async () =>
        {
            Captura.EstadoCaptura.Pausar();
            nome.Text = "";
            new DisplayPreferencesStore(this).Limpar();
            var revogacao = AppServices.Api.Sair();
            Acesso();
            await revogacao;
        }, EstiloBotao.Destrutivo);
        Texto("Ao sair sem internet, o acesso local e encerrado. A revogacao das sessoes no servidor depende de conexao.");
    }

    private async Task CarregarPerfil(EditText nome)
    {
        try
        {
            var response = await AppServices.Api.Enviar(HttpMethod.Get, "perfil");
            nome.Text = response.Dados.GetProperty("nomeExibicao").GetString();
            Status.Text = "Perfil carregado.";
        }
        catch (Exception exception) when (exception is Finance.Mobile.Core.Api.FalhaApi
            or HttpRequestException
            or TaskCanceledException)
        {
            Status.Text = "Não foi possível carregar o perfil. Tente novamente.";
        }
    }
}
