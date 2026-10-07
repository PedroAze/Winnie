using Finance.Android.Preferencias;

namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.PreferenciasActivity", Label = "Preferências", Exported = false)]
public sealed class PreferenciasActivity : TelaBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        Montar("Preferências", "Personalize a leitura do seu dashboard.");

        var store = new DisplayPreferencesStore(this);
        Secao("Privacidade");
        var ocultar = new Switch(this)
        {
            Text = "Ocultar valores financeiros",
            Checked = store.OcultarValores,
            TextSize = 16
        };
        ocultar.SetMinHeight(Dp(56));
        Conteudo.AddView(ocultar);
        ocultar.CheckedChange += (_, args) => store.SalvarOcultarValores(args.IsChecked);

        Secao("Aparência");
        Texto("O tema escuro será aplicado às telas principais.").SetTextColor(global::Android.Graphics.Color.Rgb(72, 89, 98));
        Botao("Usar tema escuro", () =>
        {
            store.SalvarTema("escuro");
            Status.Text = "Tema escuro selecionado.";
            return Task.CompletedTask;
        }, EstiloBotao.Principal);
        Secao("Sessão");
        Botao("Encerrar sessão neste aparelho", () =>
        {
            store.Limpar();
            Captura.EstadoCaptura.Pausar();
            var revogacao = AppServices.Api.Sair();
            Acesso();
            _ = revogacao;
            return Task.CompletedTask;
        }, EstiloBotao.Destrutivo);
        Botao("Voltar ao overview", () => { Abrir<DashboardActivity>(); Finish(); return Task.CompletedTask; });
    }
}
