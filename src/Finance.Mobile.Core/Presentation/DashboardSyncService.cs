using System.Text.Json;
using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

public sealed record SyncSourceResult(
    string Source,
    int NewTransactions,
    bool Succeeded,
    string? Error = null);

public sealed record DashboardSyncResult(
    IReadOnlyList<SyncSourceResult> Sources)
{
    public int NewTransactions => Sources.Sum(x => x.NewTransactions);
    public int Failures => Sources.Count(x => !x.Succeeded);
    public bool Succeeded => Sources.Count > 0 && Failures == 0;
}

public sealed class DashboardSyncService(AssistantClient api)
{
    public async Task<DashboardSyncResult> SynchronizeAsync(CancellationToken cancellationToken = default)
    {
        var sources = new List<SyncSourceResult>();
        var connections = await api.Send(
            HttpMethod.Get, "open-finance/saved-connections");

        foreach (var connection in connections.Data.EnumerateArray())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var connectionId = connection.GetProperty("id").GetString();
            if (string.IsNullOrWhiteSpace(connectionId))
                continue;

            var source = connection.GetProperty("institution").GetString()
                ?? "Instituição bancária";
            var imported = 0;
            var failures = 0;
            try
            {
                await api.Send(
                    HttpMethod.Post,
                    $"open-finance/connections/{connectionId}/accounts/sync",
                    new { });

                var accounts = await api.Send(
                    HttpMethod.Get,
                    $"open-finance/connections/{connectionId}/accounts");
                foreach (var account in accounts.Data.GetProperty("accounts").EnumerateArray())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var accountId = account.GetProperty("id").GetString();
                    if (string.IsNullOrWhiteSpace(accountId))
                        continue;

                    try
                    {
                        var transactions = await api.Send(
                            HttpMethod.Post,
                            $"open-finance/accounts/{accountId}/transactions/sync",
                            new { });
                        if (transactions.Data.TryGetProperty("nextPage", out var cursor)
                            && cursor.ValueKind == JsonValueKind.String
                            && !string.IsNullOrWhiteSpace(cursor.GetString()))
                        {
                            failures++;
                            continue;
                        }
                        if (transactions.Data.TryGetProperty("imported", out var count)
                            && count.ValueKind == JsonValueKind.Number)
                            imported += count.GetInt32();
                    }
                    catch (Exception ex) when (ex is ApiFailure or HttpRequestException
                        || ex is TaskCanceledException && !cancellationToken.IsCancellationRequested)
                    {
                        failures++;
                    }
                }

                sources.Add(new SyncSourceResult(source, imported, failures == 0,
                    failures == 0 ? null : $"{failures} conta(s) não puderam ser atualizadas."));
            }
            catch (ApiFailure exception)
            {
                sources.Add(new SyncSourceResult(source, imported, false, exception.Message));
            }
            catch (Exception exception) when (exception is HttpRequestException
                || exception is TaskCanceledException && !cancellationToken.IsCancellationRequested)
            {
                sources.Add(new SyncSourceResult(
                    source, imported, false, "Não foi possível alcançar esta instituição."));
            }
        }

        return new DashboardSyncResult(sources);
    }
}
