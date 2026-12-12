using Android.Service.Notification;
using Android.Content;
using Android.App;
using Finance.Android.Persistence;
namespace Finance.Android.Capture;
[Service(Name = "br.com.finance.assistente.FinanceNotificationListener", Label = "Assistente financeiro", Permission = "android.permission.BIND_NOTIFICATION_LISTENER_SERVICE", Exported = true)]
[IntentFilter(new[] { "android.service.notification.NotificationListenerService" })]
public sealed class FinanceNotificationListener : NotificationListenerService
{
    private bool connected;
    public override void OnListenerConnected() { base.OnListenerConnected(); connected = true; }
    public override void OnListenerDisconnected() { connected = false; CaptureState.Pause(); base.OnListenerDisconnected(); }
    public override void OnNotificationPosted(StatusBarNotification? sbn)
    {
        if (!connected || sbn is null || !CaptureState.CanCapture()) return;
        var bank = CaptureState.Packages.FirstOrDefault(x => x.Value == sbn.PackageName).Key;
        if (bank is null || !CaptureState.Sources.Split(',').Contains(bank)) return;
        var notification = sbn.Notification;
        if (notification is null || (notification.Flags & NotificationFlags.GroupSummary) != 0) return;
        var title = notification.Extras?.GetCharSequence(Notification.ExtraTitle)?.ToString() ?? "";
        var text = notification.Extras?.GetCharSequence(Notification.ExtraBigText)?.ToString() ?? notification.Extras?.GetCharSequence(Notification.ExtraText)?.ToString() ?? "";
        // Codigos de acesso nao sao registros financeiros. Nao armazenar seu conteudo.
        var normal = (title + " " + text).ToLowerInvariant();
        if (normal.Contains("codigo de acesso") || normal.Contains("c?digo de acesso") || normal.Contains("codigo de verificacao") || normal.Contains("c?digo de verifica??o")) return;
        if (title.Length > 256 || text.Length > 12000) { CaptureState.Error = "Notificacao excedeu o limite; conteudo nao foi truncado nem coletado."; return; }
        try { using var queue = new SqliteQueue(); queue.Receive(bank, sbn.PackageName!, sbn.Key!, sbn.PostTime, title, text); Sync.UploadJobService.Schedule(); }
        catch { CaptureState.Error = "Falha ao guardar notificacao. Confira armazenamento e chave local."; }
    }
    public override void OnNotificationRemoved(StatusBarNotification? sbn)
    {
        if (sbn is null || !CaptureState.CanCapture() || !CaptureState.Packages.Values.Contains(sbn.PackageName)) return;
        try { using var queue = new SqliteQueue(); queue.RemoveOccurrence(sbn.Key!); } catch { CaptureState.Error = "Falha ao encerrar ocorrencia local."; }
    }
}
