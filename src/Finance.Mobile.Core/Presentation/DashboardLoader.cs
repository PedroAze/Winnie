using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>Everything the dashboard shows, plus the accounts and cards the monthly flow can use.</summary>
public sealed record DashboardData(DashboardSnapshot Snapshot, IReadOnlyList<FlowSource> FlowSources);

/// <summary>
/// Loads the dashboard: optionally synchronizes with the banks first, then reads every connection's
/// accounts and builds the snapshot. Used by the old and the new dashboard screens.
/// </summary>
/// <remarks>
/// A connection whose accounts cannot be read does not stop the others: it only turns the state into
/// <see cref="SyncState.Partial"/>. Failing to list the connections at all is thrown to the screen,
/// which keeps the previous data on display as stale.
/// </remarks>
public sealed class DashboardLoader(AssistantClient api)
{
    public const string UnnamedInstitution = "Instituição bancária";
    public const string LocalDataLoaded = "Dados locais carregados. Toque em Atualizar dados para consultar os bancos.";

    private readonly DashboardSyncService sync = new(api);

    public async Task<DashboardData> LoadAsync(bool synchronize)
    {
        var syncResult = synchronize ? await sync.SynchronizeAsync() : new DashboardSyncResult([]);
        // After a sync, saved-connections also checks each connection with the provider; without one,
        // local-connections reads only what is already stored.
        var connections = await api.Send(HttpMethod.Get,
            synchronize ? "open-finance/saved-connections" : "open-finance/local-connections");

        var accounts = new List<AccountSummary>();
        var flowSources = new List<FlowSource>();
        DateTimeOffset? updatedAt = null;
        var failures = syncResult.Failures;
        foreach (var connection in connections.Data.EnumerateArray())
        {
            var connectionId = connection.GetProperty("id").GetString();
            if (string.IsNullOrWhiteSpace(connectionId))
                continue;

            var institution = InstitutionName(connection.GetProperty("institution").GetString());
            ApiResponse accountsResponse;
            try
            {
                accountsResponse = await api.Send(HttpMethod.Get, $"open-finance/connections/{connectionId}/accounts");
            }
            catch (Exception exception) when (exception is ApiFailure or HttpRequestException or TaskCanceledException)
            {
                failures++;
                continue;
            }

            foreach (var account in accountsResponse.Data.GetProperty("accounts").EnumerateArray())
            {
                var updated = account.GetProperty("updatedAt").GetDateTimeOffset();
                if (!updatedAt.HasValue || updated > updatedAt)
                    updatedAt = updated;
                var name = account.GetProperty("name").GetString() ?? "Conta";
                var type = account.GetProperty("type").GetString() ?? "UNKNOWN";
                var displayedInstitution = DisplayedInstitution(institution, account.GetProperty("marketingName").GetString(), name);
                accounts.Add(new AccountSummary(
                    displayedInstitution,
                    type,
                    name,
                    account.GetProperty("number").GetString() ?? "",
                    account.GetProperty("balance").GetDecimal(),
                    account.GetProperty("currency").GetString() ?? "BRL",
                    updated));
                if (Guid.TryParse(account.GetProperty("id").GetString(), out var accountId))
                    flowSources.Add(new FlowSource(accountId, displayedInstitution, name, type));
            }
        }

        // The same account can come from two connections (a reconnected bank); show it once.
        var distinct = accounts
            .GroupBy(x => $"{x.Institution}|{x.Name}|{x.MaskedNumber}|{x.Currency}", StringComparer.OrdinalIgnoreCase)
            .Select(x => x.First())
            .ToList();
        var state = distinct.Count == 0 ? SyncState.Empty : failures == 0 ? SyncState.Available : SyncState.Partial;
        var snapshot = DashboardAggregator.Create(distinct, 0, state, updatedAt, Message(synchronize, failures, syncResult));
        return new DashboardData(snapshot, flowSources);
    }

    /// <summary>Provider names like "Pluggy" or an empty name are not shown as the bank.</summary>
    public static string InstitutionName(string? name) =>
        string.IsNullOrWhiteSpace(name) || name.Contains("pluggy", StringComparison.OrdinalIgnoreCase)
            ? UnnamedInstitution
            : name.Trim();

    private static string DisplayedInstitution(string institution, string? marketingName, string accountName)
    {
        if (institution != UnnamedInstitution) return institution;
        var marketing = InstitutionName(marketingName);
        return marketing != UnnamedInstitution ? marketing : accountName;
    }

    private static string Message(bool synchronized, int failures, DashboardSyncResult syncResult) =>
        !synchronized ? LocalDataLoaded
        : failures == 0 ? $"Sincronização concluída. {syncResult.NewTransactions} nova(s) transação(ões)."
        : $"{failures} operação(ões) não puderam ser atualizadas.";
}
