using Android.Content;
using Android.Provider;
using Android.Widget;
using Finance.Android.Captura;
using Finance.Android.Persistencia;
using Finance.Android.Sincronizacao;
namespace Finance.Android.Telas;
[Activity(Name = "br.com.finance.assistente.OrigensActivity", Label = "Captura de notificacoes", Exported = false)]
public sealed class OrigensActivity : TelaBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state); Montar("Notificacoes bancarias", "Capture somente notificacoes futuras dos bancos selecionados. Formatos ainda nao homologados vao para revisao manual, sem gerar gastos automaticamente.");
        Texto("O Android concede acesso amplo as notificacoes. O assistente filtra os aplicativos selecionados antes de armazenar. Voce pode pausar a qualquer momento. Nao recupera historico bancario.");
        Secao("Bancos neste aparelho");
        var checks = new Dictionary<string, CheckBox>();
        foreach (var origem in EstadoCaptura.Pacotes)
        {
            var installed = true;
            try { PackageManager!.GetApplicationInfo(origem.Value, 0); } catch (global::Android.Content.PM.PackageManager.NameNotFoundException) { installed = false; }
            var check = new CheckBox(this) { Text = origem.Key + (installed ? " - revisao manual" : " - nao instalado"), Enabled = installed, Checked = installed && EstadoCaptura.Origens.Split(',').Contains(origem.Key) };
            checks.Add(origem.Key, check); Conteudo.AddView(check);
        }
        Secao("Permissão e captura");
        Botao("1. Autorizar acesso no Android", () => { StartActivity(new Intent(Settings.ActionNotificationListenerSettings)); Status.Text = "Volte aqui depois de autorizar."; return Task.CompletedTask; });
        Botao("2. Ativar bancos selecionados", async () =>
        {
            if (!EstadoCaptura.Permitida) { Status.Text = "Primeiro autorize o acesso nas configuracoes do Android."; return; }
            var perfil = await AppServices.Api.Enviar(HttpMethod.Get, "profile"); EstadoCaptura.Identificar(perfil.Dados.GetProperty("id").GetString()!);
            var origens = checks.Where(x => x.Value.Checked && x.Value.Enabled).Select(x => x.Key).ToArray();
            if (origens.Length == 0) { Status.Text = "Selecione ao menos um banco instalado."; return; }
            await AppServices.Api.Enviar(HttpMethod.Put, "installations/" + EstadoCaptura.Instalacao, new { sources = origens, captureEnabled = true });
            EstadoCaptura.Autorizar(origens); EnvioJobService.Agendar(); Status.Text = "Captura ativada para notificacoes futuras. Revise os registros enviados na tela de pendencias.";
        }, EstiloBotao.Principal);
        Botao("Pausar captura e envio", async () =>
        {
            EstadoCaptura.Pausar(); Status.Text = "Captura e envio pausados neste aparelho.";
            if (!string.IsNullOrEmpty(EstadoCaptura.Instalacao)) await AppServices.Api.Enviar(HttpMethod.Put, "installations/" + EstadoCaptura.Instalacao, new { sources = EstadoCaptura.Origens.Split(',', StringSplitOptions.RemoveEmptyEntries), captureEnabled = false });
        });
        Secao("Envio de notificações", "A fila contém itens que ainda precisam chegar ao servidor.");
        Botao("Consultar fila", () => { using var fila = new FilaSqlite(); Status.Text = "Pendentes neste aparelho: " + fila.Contar(EstadoCaptura.Pessoa) + ". " + EstadoCaptura.Erro; return Task.CompletedTask; });
        Botao("Enviar pendencias agora", async () => { if (!EstadoCaptura.PodeCapturar()) { Status.Text = "Envio pausado. Entre e autorize a captura para retomar."; return; } await EnvioJobService.Enviar(); using var fila = new FilaSqlite(); Status.Text = "Pendentes no aparelho: " + fila.Contar(EstadoCaptura.Pessoa) + ". " + EstadoCaptura.Erro; });
        Botao("Descartar fila local...", () =>
        {
            new AlertDialog.Builder(this).SetTitle("Descartar itens nao enviados?")!.SetMessage("Esta acao apaga os textos locais da pessoa atual. Registros ja enviados permanecem no servidor.")!
                .SetNegativeButton("Cancelar", (_, _) => { })!.SetPositiveButton("Descartar", (_, _) => { using var fila = new FilaSqlite(); fila.Descartar(EstadoCaptura.Pessoa); Status.Text = "Fila local descartada."; })!.Show();
            return Task.CompletedTask;
        }, EstiloBotao.Destrutivo);
    }
    protected override void OnResume() { base.OnResume(); if (!EstadoCaptura.Permitida) { EstadoCaptura.Pausar(); Status.Text = "Acesso do Android ainda nao autorizado. Captura pausada."; } }
}
