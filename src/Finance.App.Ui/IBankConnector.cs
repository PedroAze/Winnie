namespace Finance.App.Ui;

/// <summary>
/// Opens Pluggy Connect so the person can connect a bank. The widget runs in a native page of the
/// app host, not in Blazor (spec 020, D4): it needs its own WebView with a JavaScript bridge and
/// the bank's OAuth redirects.
/// </summary>
public interface IBankConnector
{
    /// <summary>Waits until the widget is closed; true when a connection was saved in Winnie.</summary>
    Task<bool> ConnectAsync();
}
