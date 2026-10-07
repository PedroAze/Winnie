namespace Finance.Mobile.Core.Apresentacao;

public static class DashboardAggregator
{
    public static DashboardSnapshot Create(
        IEnumerable<AccountSummary> accounts,
        int pendingCount,
        SyncState state,
        DateTimeOffset? updatedAt,
        string? warning = null)
    {
        var all = accounts.ToArray();
        var bankAccounts = all
            .Where(x => string.Equals(x.Type, "BANK", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        var cards = all
            .Where(x => string.Equals(x.Type, "CREDIT", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        var totals = bankAccounts
            .GroupBy(x => x.Currency, StringComparer.OrdinalIgnoreCase)
            .Select(x => new MoneySummary(x.Key, x.Sum(item => item.Balance)))
            .ToArray();

        return new DashboardSnapshot(
            bankAccounts,
            cards,
            totals,
            new PendingSummary(pendingCount, pendingCount == 1 ? "pendência" : "pendências"),
            state,
            updatedAt,
            warning);
    }

    public static string Mask(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "não informado";
        var trimmed = value.Trim();
        return trimmed.Length <= 4 ? trimmed : $"•••• {trimmed[^4..]}";
    }
}
