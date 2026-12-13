using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>A bank connected through Open Finance.</summary>
/// <param name="Status">Provider status, such as UPDATED or LOGIN_ERROR.</param>
public sealed record ConnectionSummary(string Id, string Institution, string Status)
{
    public string StatusText =>
        Status.Equals("UPDATED", StringComparison.OrdinalIgnoreCase) ? "Conectada e atualizada" :
        Status.Equals("LOGIN_ERROR", StringComparison.OrdinalIgnoreCase) ? "Precisa de atenção" :
        Status.Equals("CONNECTED", StringComparison.OrdinalIgnoreCase) ? "Conectada" :
        AssistantLabels.Describe(Status);
}

/// <param name="PartiallyIdentified">
/// Some institution name could not be looked up in its accounts; the list is still usable.
/// </param>
public sealed record ConnectionList(IReadOnlyList<ConnectionSummary> Connections, bool PartiallyIdentified)
{
    public string Summary =>
        PartiallyIdentified ? ConnectionsService.PartiallyIdentifiedText
        : Connections.Count == 0 ? "Nenhuma conexão encontrada."
        : $"{Connections.Count} conexão(ões) cadastrada(s).";
}

/// <summary>An account or card of one connection, with its last imported balance.</summary>
public sealed record ConnectedAccount(string Id, string Name, decimal Balance, string Currency);

/// <summary>A transaction as the bank sent it (amount with the bank's sign), read-only.</summary>
public sealed record ImportedTransaction(DateTimeOffset Date, string Description, decimal Amount, string Currency, string Review)
{
    public string ReviewText => AssistantLabels.Review(Review);
}

public sealed record ImportedTransactionPage(
    int Total,
    int Page,
    bool HasPreviousPage,
    bool HasNextPage,
    IReadOnlyList<ImportedTransaction> Items)
{
    public string Summary => $"{Total} transação(ões) importada(s) · página {Page}";
}

/// <summary>
/// The connected banks, their accounts and each account's imported transactions, with the
/// actions that sync or remove them.
/// </summary>
/// <remarks>Failures are thrown: the screen says what could not be done.</remarks>
public sealed class ConnectionsService(AssistantClient api)
{
    public const string NoConnections = "Nenhuma instituição conectada. Use “Conectar banco” no overview.";
    public const string ConnectionsOffline = "Não foi possível consultar as conexões agora.";
    public const string PartiallyIdentifiedText = "Instituição identificada parcialmente. Os dados das contas continuam disponíveis.";
    public const string NoAccounts = "Nenhuma conta sincronizada. Toque em “Sincronizar contas”.";
    public const string NoTransactions = "Nenhuma transação importada.";
    public const string Removed = "Conexão removida do Winnie.";

    public static string RemovalWarning(string institution) =>
        $"A conexão com {institution}, suas contas e transações importadas serão removidas apenas do Winnie. A autorização no banco não será revogada automaticamente.";

    /// <summary>
    /// The saved connections. A generic institution name (empty or the provider's) is replaced
    /// by the first account's marketing name or name, as the old screen did.
    /// </summary>
    public async Task<ConnectionList> LoadConnectionsAsync()
    {
        var data = (await api.Send(HttpMethod.Get, "open-finance/saved-connections")).Data;
        var connections = new List<ConnectionSummary>();
        var partial = false;
        foreach (var connection in data.EnumerateArray())
        {
            var id = connection.GetProperty("id").GetString();
            if (string.IsNullOrWhiteSpace(id))
                continue;
            var institution = DashboardLoader.InstitutionName(connection.GetProperty("institution").GetString());
            if (institution == DashboardLoader.UnnamedInstitution)
            {
                var (found, failed) = await InstitutionFromAccountsAsync(id);
                institution = found ?? institution;
                partial |= failed;
            }
            connections.Add(new ConnectionSummary(id, institution, connection.GetProperty("status").GetString() ?? "unknown"));
        }
        return new ConnectionList(connections, partial);
    }

    public async Task<IReadOnlyList<ConnectedAccount>> LoadAccountsAsync(string connectionId)
    {
        var data = (await api.Send(HttpMethod.Get, $"open-finance/connections/{connectionId}/accounts")).Data;
        return data.GetProperty("accounts").EnumerateArray()
            .Where(x => !string.IsNullOrWhiteSpace(x.GetProperty("id").GetString()))
            .Select(x => new ConnectedAccount(
                x.GetProperty("id").GetString()!,
                x.GetProperty("name").GetString() ?? "Conta",
                x.GetProperty("balance").GetDecimal(),
                x.GetProperty("currency").GetString() ?? "BRL"))
            .ToArray();
    }

    /// <summary>Reads the connection's accounts again from the bank.</summary>
    public Task SyncAccountsAsync(string connectionId) =>
        api.Send(HttpMethod.Post, $"open-finance/connections/{connectionId}/accounts/sync", new { });

    /// <summary>Removes the connection and its data from Winnie only; the bank consent stays.</summary>
    public Task RemoveConnectionAsync(string connectionId) =>
        api.Send(HttpMethod.Delete, $"open-finance/connections/{connectionId}");

    public async Task<ImportedTransactionPage> LoadTransactionsAsync(string accountId, int page)
    {
        var data = (await api.Send(HttpMethod.Get, $"open-finance/accounts/{accountId}/transactions?page={page}")).Data;
        return new ImportedTransactionPage(
            data.GetProperty("total").GetInt32(),
            page,
            data.GetProperty("hasPreviousPage").GetBoolean(),
            data.GetProperty("hasNextPage").GetBoolean(),
            data.GetProperty("transactions").EnumerateArray().Select(x => new ImportedTransaction(
                x.GetProperty("date").GetDateTimeOffset(),
                x.GetProperty("description").GetString() ?? "Sem descrição",
                x.GetProperty("amount").GetDecimal(),
                x.GetProperty("currency").GetString() ?? "BRL",
                x.GetProperty("review").GetString() ?? "pending")).ToArray());
    }

    /// <summary>Imports the account's new transactions; returns the message for the person.</summary>
    public async Task<string> SyncTransactionsAsync(string accountId)
    {
        var data = (await api.Send(HttpMethod.Post, $"open-finance/accounts/{accountId}/transactions/sync", new { })).Data;
        return $"Sincronização concluída. Novas: {data.GetProperty("imported").GetInt32()}.";
    }

    private async Task<(string? Name, bool Failed)> InstitutionFromAccountsAsync(string connectionId)
    {
        try
        {
            var data = (await api.Send(HttpMethod.Get, $"open-finance/connections/{connectionId}/accounts")).Data;
            var account = data.GetProperty("accounts").EnumerateArray().FirstOrDefault();
            if (account.ValueKind != System.Text.Json.JsonValueKind.Object)
                return (null, false);
            foreach (var candidate in new[] { account.GetProperty("marketingName").GetString(), account.GetProperty("name").GetString() })
            {
                var name = DashboardLoader.InstitutionName(candidate);
                if (name != DashboardLoader.UnnamedInstitution)
                    return (name, false);
            }
            return (null, false);
        }
        catch (Exception exception) when (exception is ApiFailure or HttpRequestException or TaskCanceledException)
        {
            return (null, true);
        }
    }
}
