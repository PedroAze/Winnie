using System.Text.Json;
using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Apresentacao;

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

public sealed class DashboardSyncService(ClienteAssistente api)
{
    public async Task<DashboardSyncResult> SynchronizeAsync(CancellationToken cancellationToken = default)
    {
        var sources = new List<SyncSourceResult>();
        var connections = await api.Enviar(
            HttpMethod.Get, "open-finance/conexoes-salvas");

        foreach (var connection in connections.Dados.EnumerateArray())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var connectionId = connection.GetProperty("id").GetString();
            if (string.IsNullOrWhiteSpace(connectionId))
                continue;

            var source = connection.GetProperty("instituicao").GetString()
                ?? "Instituição bancária";
            var imported = 0;
            var failures = 0;
            try
            {
                await api.Enviar(
                    HttpMethod.Post,
                    $"open-finance/conexoes/{connectionId}/contas/sincronizar",
                    new { });

                var accounts = await api.Enviar(
                    HttpMethod.Get,
                    $"open-finance/conexoes/{connectionId}/contas");
                foreach (var account in accounts.Dados.GetProperty("contas").EnumerateArray())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var accountId = account.GetProperty("id").GetString();
                    if (string.IsNullOrWhiteSpace(accountId))
                        continue;

                    try
                    {
                        var transactions = await api.Enviar(
                            HttpMethod.Post,
                            $"open-finance/contas/{accountId}/transacoes/sincronizar",
                            new { });
                        if (transactions.Dados.TryGetProperty("proximaPagina", out var cursor)
                            && cursor.ValueKind == JsonValueKind.String
                            && !string.IsNullOrWhiteSpace(cursor.GetString()))
                        {
                            failures++;
                            continue;
                        }
                        if (transactions.Dados.TryGetProperty("importadas", out var count)
                            && count.ValueKind == JsonValueKind.Number)
                            imported += count.GetInt32();
                    }
                    catch (Exception ex) when (ex is FalhaApi or HttpRequestException
                        || ex is TaskCanceledException && !cancellationToken.IsCancellationRequested)
                    {
                        failures++;
                    }
                }

                sources.Add(new SyncSourceResult(source, imported, failures == 0,
                    failures == 0 ? null : $"{failures} conta(s) não puderam ser atualizadas."));
            }
            catch (FalhaApi exception)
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
