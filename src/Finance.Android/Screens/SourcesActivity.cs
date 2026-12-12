using Android.Content;
using Android.Provider;
using Android.Widget;
using Finance.Android.Capture;
using Finance.Android.Persistence;
using Finance.Android.Sync;
namespace Finance.Android.Screens;
[Activity(Name = "br.com.finance.assistente.SourcesActivity", Label = "Captura de notificacoes", Exported = false)]
public sealed class SourcesActivity : ScreenBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state); SetUpScreen("Notificacoes bancarias", "Capture somente notificacoes futuras dos bancos selecionados. Formatos ainda nao homologados vao para revisao manual, sem gerar gastos automaticamente.");
        AddText("O Android concede acesso amplo as notificacoes. O assistente filtra os aplicativos selecionados antes de armazenar. Voce pode pausar a qualquer momento. Nao recupera historico bancario.");
        AddSection("Bancos neste aparelho");
        var checks = new Dictionary<string, CheckBox>();
        foreach (var origin in CaptureState.Packages)
        {
            var installed = true;
            try { PackageManager!.GetApplicationInfo(origin.Value, 0); } catch (global::Android.Content.PM.PackageManager.NameNotFoundException) { installed = false; }
            var check = new CheckBox(this) { Text = origin.Key + (installed ? " - revisao manual" : " - nao instalado"), Enabled = installed, Checked = installed && CaptureState.Sources.Split(',').Contains(origin.Key) };
            checks.Add(origin.Key, check); ContentLayout.AddView(check);
        }
        AddSection("Permissão e captura");
        AddButton("1. Autorizar acesso no Android", () => { StartActivity(new Intent(Settings.ActionNotificationListenerSettings)); Status.Text = "Volte aqui depois de autorizar."; return Task.CompletedTask; });
        AddButton("2. Ativar bancos selecionados", async () =>
        {
            if (!CaptureState.IsAllowed) { Status.Text = "Primeiro autorize o acesso nas configuracoes do Android."; return; }
            var profile = await AppServices.Api.Send(HttpMethod.Get, "profile"); CaptureState.Identify(profile.Data.GetProperty("id").GetString()!);
            var sources = checks.Where(x => x.Value.Checked && x.Value.Enabled).Select(x => x.Key).ToArray();
            if (sources.Length == 0) { Status.Text = "Selecione ao menos um banco instalado."; return; }
            await AppServices.Api.Send(HttpMethod.Put, "installations/" + CaptureState.Installation, new { sources = sources, captureEnabled = true });
            CaptureState.Authorize(sources); UploadJobService.Schedule(); Status.Text = "Captura ativada para notificacoes futuras. Revise os registros enviados na tela de pendencias.";
        }, ButtonStyle.Primary);
        AddButton("Pausar captura e envio", async () =>
        {
            CaptureState.Pause(); Status.Text = "Captura e envio pausados neste aparelho.";
            if (!string.IsNullOrEmpty(CaptureState.Installation)) await AppServices.Api.Send(HttpMethod.Put, "installations/" + CaptureState.Installation, new { sources = CaptureState.Sources.Split(',', StringSplitOptions.RemoveEmptyEntries), captureEnabled = false });
        });
        AddSection("Envio de notificações", "A fila contém itens que ainda precisam chegar ao servidor.");
        AddButton("Consultar fila", () => { using var queue = new SqliteQueue(); Status.Text = "Pendentes neste aparelho: " + queue.CountPending(CaptureState.Person) + ". " + CaptureState.Error; return Task.CompletedTask; });
        AddButton("Enviar pendencias agora", async () => { if (!CaptureState.CanCapture()) { Status.Text = "Envio pausado. Entre e autorize a captura para retomar."; return; } await UploadJobService.Send(); using var queue = new SqliteQueue(); Status.Text = "Pendentes no aparelho: " + queue.CountPending(CaptureState.Person) + ". " + CaptureState.Error; });
        AddButton("Descartar fila local...", () =>
        {
            new AlertDialog.Builder(this).SetTitle("Descartar itens nao enviados?")!.SetMessage("Esta acao apaga os textos locais da pessoa atual. Registros ja enviados permanecem no servidor.")!
                .SetNegativeButton("Cancelar", (_, _) => { })!.SetPositiveButton("Descartar", (_, _) => { using var queue = new SqliteQueue(); queue.Discard(CaptureState.Person); Status.Text = "Fila local descartada."; })!.Show();
            return Task.CompletedTask;
        }, ButtonStyle.Destructive);
    }
    protected override void OnResume() { base.OnResume(); if (!CaptureState.IsAllowed) { CaptureState.Pause(); Status.Text = "Acesso do Android ainda nao autorizado. Captura pausada."; } }
}
