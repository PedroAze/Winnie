using Android.Content;
using Android.App;
using Finance.Android.Security;
namespace Finance.Android.Capture;
public static class CaptureState
{
    private static ISharedPreferences Prefs => Application.Context.GetSharedPreferences("captura", FileCreationMode.Private)!;
    public static string Person => Prefs.GetString("pessoa", "")!;
    public static string Installation => Prefs.GetString("instalacao_" + Person, "")!;
    public static string Sources => Prefs.GetString("origens_" + Person, "")!;
    public static bool IsActive => Prefs.GetBoolean("ativa", false);
    public static string Error { get => Prefs.GetString("erro", "")!; set => Prefs.Edit()!.PutString("erro", value)!.Commit(); }
    public static bool IsAllowed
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
    public static void Identify(string person)
    {
        if (Person != person) Pause();
        var editor = Prefs.Edit()!.PutString("pessoa", person)!;
        if (string.IsNullOrEmpty(Prefs.GetString("instalacao_" + person, ""))) editor.PutString("instalacao_" + person, Guid.NewGuid().ToString());
        editor.Commit();
    }
    public static void Authorize(string[] sources) { Prefs.Edit()!.PutString("origens_" + Person, string.Join(",", sources))!.PutBoolean("ativa", true)!.Commit(); Error = ""; }
    public static void Pause() => Prefs.Edit()!.PutBoolean("ativa", false)!.Commit();
    public static bool CanCapture()
    {
        if (!IsActive || string.IsNullOrEmpty(Person) || !IsAllowed) return false;
        try { return AppServices.Session.Current is not null; } catch { return false; }
    }
    public static readonly IReadOnlyDictionary<string, string> Packages = new Dictionary<string, string>
    { ["nubank"] = "com.nu.production", ["itau"] = "com.itau", ["bradesco"] = "com.bradesco" };
}
