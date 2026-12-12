using Android.Content;

namespace Finance.Android.Preferences;

public sealed class DisplayPreferencesStore
{
    private const string FileName = "winnie_display_preferences";
    private const string HideValuesKey = "ocultarValores";
    private const string ThemeKey = "tema";
    private const string LastSectionKey = "ultimaSecao";

    private readonly ISharedPreferences _preferences;

    public DisplayPreferencesStore(Context context)
    {
        _preferences = context.GetSharedPreferences(FileName, FileCreationMode.Private)
            ?? throw new InvalidOperationException("Não foi possível abrir as preferências visuais.");
    }

    public bool HideValues => _preferences.GetBoolean(HideValuesKey, false);
    public string Theme => _preferences.GetString(ThemeKey, "escuro") ?? "escuro";
    public string LastSection => _preferences.GetString(LastSectionKey, "overview") ?? "overview";

    public void SaveHideValues(bool amount) =>
        _preferences.Edit()?.PutBoolean(HideValuesKey, amount)?.Apply();

    public void SaveTheme(string theme)
    {
        if (string.IsNullOrWhiteSpace(theme))
            throw new ArgumentException("O tema deve ser informado.", nameof(theme));
        _preferences.Edit()?.PutString(ThemeKey, theme)?.Apply();
    }

    public void SaveLastSection(string section)
    {
        if (string.IsNullOrWhiteSpace(section))
            throw new ArgumentException("A seção deve ser informada.", nameof(section));
        _preferences.Edit()?.PutString(LastSectionKey, section)?.Apply();
    }

    public void Clear()
    {
        _preferences.Edit()?.Clear()?.Apply();
    }
}
