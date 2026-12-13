using Finance.App.Ui;

namespace Finance.App.Storage;

/// <summary>
/// Display settings in the phone's app preferences. Not secret, so not in SecureStorage.
/// The key is separate from the old app's: the two apps are different packages and cannot share it.
/// </summary>
public sealed class PreferencesDisplaySettings(IPreferences preferences) : IDisplaySettings
{
    private const string HideValuesKey = "display.hideValues";

    public bool HideValues
    {
        get => preferences.Get(HideValuesKey, false);
        set => preferences.Set(HideValuesKey, value);
    }
}
