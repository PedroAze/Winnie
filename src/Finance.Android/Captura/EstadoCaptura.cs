using Android.Content;
using Android.App;
using Finance.Android.Seguranca;
namespace Finance.Android.Captura;
public static class EstadoCaptura
{
    private static ISharedPreferences Prefs => Application.Context.GetSharedPreferences("captura", FileCreationMode.Private)!;
    public static string Pessoa => Prefs.GetString("pessoa", "")!;
    public static string Instalacao => Prefs.GetString("instalacao_" + Pessoa, "")!;
    public static string Origens => Prefs.GetString("origens_" + Pessoa, "")!;
    public static bool Ativa => Prefs.GetBoolean("ativa", false);
    public static string Erro { get => Prefs.GetString("erro", "")!; set => Prefs.Edit()!.PutString("erro", value)!.Commit(); }
    public static bool Permitida
    {
        get
        {
            var component = new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(FinanceNotificationListener)));
            if (OperatingSystem.IsAndroidVersionAtLeast(27))
                return ((NotificationManager)Application.Context.GetSystemService(Context.NotificationService)!).IsNotificationListenerAccessGranted(component);
            var enabled = global::Android.Provider.Settings.Secure.GetString(Application.Context.ContentResolver, "enabled_notification_listeners") ?? "";
            return enabled.Split(':').Contains(component.FlattenToString());
        }
    }
    public static void Identificar(string pessoa)
    {
        if (Pessoa != pessoa) Pausar();
        var editor = Prefs.Edit()!.PutString("pessoa", pessoa)!;
        if (string.IsNullOrEmpty(Prefs.GetString("instalacao_" + pessoa, ""))) editor.PutString("instalacao_" + pessoa, Guid.NewGuid().ToString());
        editor.Commit();
    }
    public static void Autorizar(string[] origens) { Prefs.Edit()!.PutString("origens_" + Pessoa, string.Join(",", origens))!.PutBoolean("ativa", true)!.Commit(); Erro = ""; }
    public static void Pausar() => Prefs.Edit()!.PutBoolean("ativa", false)!.Commit();
    public static bool PodeCapturar()
    {
        if (!Ativa || string.IsNullOrEmpty(Pessoa) || !Permitida) return false;
        try { return AppServices.Sessao.Atual is not null; } catch { return false; }
    }
    public static readonly IReadOnlyDictionary<string, string> Pacotes = new Dictionary<string, string>
    { ["nubank"] = "com.nu.production", ["itau"] = "com.itau", ["bradesco"] = "com.bradesco" };
}
