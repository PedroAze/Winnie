using Finance.Mobile.Core.Presentation;

namespace Finance.App.Ui.Connections;

/// <summary>
/// What the connected-accounts screens pass along while the person goes from a bank to an
/// account and back: the bank and account chosen, and a message for the list to show once (the
/// result of removing a connection). One per app (singleton), like the old app's method arguments.
/// </summary>
public sealed class ConnectionsState
{
    public ConnectionSummary? Connection { get; set; }

    public ConnectedAccount? Account { get; set; }

    public string? Notice { get; set; }

    /// <summary>The notice, once: reading it clears it, so coming back later does not repeat it.</summary>
    public string? TakeNotice()
    {
        var notice = Notice;
        Notice = null;
        return notice;
    }
}
