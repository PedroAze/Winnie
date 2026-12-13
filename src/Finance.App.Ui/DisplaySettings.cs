namespace Finance.App.Ui;

/// <summary>
/// Display choices kept between app openings. The UI library only knows this interface; the MAUI
/// host saves it on the phone and the tests keep it in memory.
/// </summary>
public interface IDisplaySettings
{
    /// <summary>Show "••••" instead of amounts, for using the app in public.</summary>
    bool HideValues { get; set; }
}

/// <summary>Settings that last only while the app runs (tests, and a fallback).</summary>
public sealed class MemoryDisplaySettings : IDisplaySettings
{
    public bool HideValues { get; set; }
}
