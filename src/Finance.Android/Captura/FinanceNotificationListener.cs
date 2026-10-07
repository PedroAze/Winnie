using Android.Service.Notification;
using Android.Content;
using Android.App;
using Finance.Android.Persistencia;
namespace Finance.Android.Captura;
[Service(Name = "br.com.finance.assistente.FinanceNotificationListener", Label = "Assistente financeiro", Permission = "android.permission.BIND_NOTIFICATION_LISTENER_SERVICE", Exported = true)]
[IntentFilter(new[] { "android.service.notification.NotificationListenerService" })]
public sealed class FinanceNotificationListener : NotificationListenerService
{
    private bool conectado;
    public override void OnListenerConnected() { base.OnListenerConnected(); conectado = true; }
    public override void OnListenerDisconnected() { conectado = false; EstadoCaptura.Pausar(); base.OnListenerDisconnected(); }
    public override void OnNotificationPosted(StatusBarNotification? sbn)
    {
        if (!conectado || sbn is null || !EstadoCaptura.PodeCapturar()) return;
        var banco = EstadoCaptura.Pacotes.FirstOrDefault(x => x.Value == sbn.PackageName).Key;
        if (banco is null || !EstadoCaptura.Origens.Split(',').Contains(banco)) return;
        var notification = sbn.Notification;
        if (notification is null || (notification.Flags & NotificationFlags.GroupSummary) != 0) return;
        var titulo = notification.Extras?.GetCharSequence(Notification.ExtraTitle)?.ToString() ?? "";
        var texto = notification.Extras?.GetCharSequence(Notification.ExtraBigText)?.ToString() ?? notification.Extras?.GetCharSequence(Notification.ExtraText)?.ToString() ?? "";
        // Codigos de acesso nao sao registros financeiros. Nao armazenar seu conteudo.
        var normal = (titulo + " " + texto).ToLowerInvariant();
        if (normal.Contains("codigo de acesso") || normal.Contains("c?digo de acesso") || normal.Contains("codigo de verificacao") || normal.Contains("c?digo de verifica??o")) return;
        if (titulo.Length > 256 || texto.Length > 12000) { EstadoCaptura.Erro = "Notificacao excedeu o limite; conteudo nao foi truncado nem coletado."; return; }
        try { using var fila = new FilaSqlite(); fila.Receber(banco, sbn.PackageName!, sbn.Key!, sbn.PostTime, titulo, texto); Sincronizacao.EnvioJobService.Agendar(); }
        catch { EstadoCaptura.Erro = "Falha ao guardar notificacao. Confira armazenamento e chave local."; }
    }
    public override void OnNotificationRemoved(StatusBarNotification? sbn)
    {
        if (sbn is null || !EstadoCaptura.PodeCapturar() || !EstadoCaptura.Pacotes.Values.Contains(sbn.PackageName)) return;
        try { using var fila = new FilaSqlite(); fila.RemoverOcorrencia(sbn.Key!); } catch { EstadoCaptura.Erro = "Falha ao encerrar ocorrencia local."; }
    }
}
