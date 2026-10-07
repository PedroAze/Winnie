namespace Finance.Mobile.Core.Apresentacao;

public enum SyncState
{
    Empty,
    Available,
    Partial,
    Unavailable,
    Stale
}

public sealed record AccountSummary(
    string Institution,
    string Type,
    string Name,
    string MaskedNumber,
    decimal Balance,
    string Currency,
    DateTimeOffset? UpdatedAt);

public sealed record MoneySummary(string Currency, decimal Total);

public sealed record PendingSummary(int Total, string Label);

public sealed record DashboardSnapshot(
    IReadOnlyList<AccountSummary> Accounts,
    IReadOnlyList<AccountSummary> Cards,
    IReadOnlyList<MoneySummary> Totals,
    PendingSummary Pending,
    SyncState State,
    DateTimeOffset? UpdatedAt,
    string? Warning = null);
