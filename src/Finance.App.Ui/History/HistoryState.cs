using Finance.Mobile.Core.Presentation;

namespace Finance.App.Ui.History;

/// <summary>
/// What the history keeps while the person opens a transaction and comes back: the filter in use
/// and the transaction chosen. One per app (singleton), like the old app's Intent extras, but the
/// filter survives the trip (the old screen rebuilt itself and lost it).
/// </summary>
public sealed class HistoryState
{
    public HistoryFilter Filter { get; set; } = HistoryFilter.None;

    public HistoryItem? Selected { get; set; }
}
