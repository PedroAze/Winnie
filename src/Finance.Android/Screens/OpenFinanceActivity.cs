using Finance.Mobile.Core.Presentation;
using System.Globalization;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.OpenFinanceActivity", Label = "Open Finance", Exported = false)]
public sealed class OpenFinanceActivity : ScreenBase
{
    private readonly ConnectionsService _connections = new(AppServices.Api);

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        _ = LoadConnections();
    }

    private async Task LoadConnections()
    {
        SetUpScreen("Contas conectadas", "Instituições conectadas por Open Finance.",
            () => { Open<DashboardActivity>(); Finish(); });
        AddButton("Atualizar conexões", LoadConnections, ButtonStyle.Primary);
        AddButton("Voltar ao overview", () => { Open<DashboardActivity>(); Finish(); return Task.CompletedTask; });
        await LoadConnectionData();
    }

    private async Task LoadConnectionData()
    {
        try
        {
            var list = await _connections.LoadConnectionsAsync();
            if (list.Connections.Count == 0)
                AddText(ConnectionsService.NoConnections);
            Status.Text = list.Summary;
            foreach (var connection in list.Connections)
                AddButton($"{connection.Institution}\n{connection.StatusText}", () => ShowAccounts(connection.Id, connection.Institution));
        }
        catch (ApiFailure ex)
        {
            Status.Text = ex.Message;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Status.Text = ConnectionsService.ConnectionsOffline;
        }
    }

    private async Task ShowAccounts(string connectionId, string institution)
    {
        SetUpScreen(institution, "Contas e cartões desta instituição.", Finish);
        AddButton("Sincronizar contas", async () =>
        {
            await _connections.SyncAccountsAsync(connectionId);
            await ShowAccounts(connectionId, institution);
        }, ButtonStyle.Primary);
        AddButton("Remover esta conexão", () => ConfirmRemoval(connectionId, institution), ButtonStyle.Destructive);
        var accounts = await _connections.LoadAccountsAsync(connectionId);
        if (accounts.Count == 0)
        {
            AddText(ConnectionsService.NoAccounts);
            return;
        }

        Status.Text = $"{accounts.Count} conta(s) encontrada(s).";
        foreach (var account in accounts)
            AddButton($"{account.Name}\n{account.Balance.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {account.Currency}",
                () => ShowTransactions(account.Id, account.Name));
    }

    private Task ConfirmRemoval(string connectionId, string institution)
    {
        var builder = new AlertDialog.Builder(this)!;
        builder.SetTitle("Remover conexão?")!
            .SetMessage(ConnectionsService.RemovalWarning(institution))!
            .SetNegativeButton("Cancelar", (_, _) => { })!
            .SetPositiveButton("Remover", async (_, _) => await RemoveConnection(connectionId));
        builder.Show();
        return Task.CompletedTask;
    }

    private async Task RemoveConnection(string connectionId)
    {
        await _connections.RemoveConnectionAsync(connectionId);
        await LoadConnections();
        Status.Text = ConnectionsService.Removed;
    }

    // Every page change (or refresh) rebuilds the whole screen, so the list does not pile up.
    private async Task ShowTransactions(string accountId, string accountName, int page = 1, string? notice = null)
    {
        SetUpScreen(accountName, "Transações importadas em modo somente leitura.", Finish);
        AddButton("Atualizar transações", async () =>
        {
            var message = await _connections.SyncTransactionsAsync(accountId);
            await ShowTransactions(accountId, accountName, 1, message);
        }, ButtonStyle.Primary);
        await LoadTransactions(accountId, accountName, page, notice);
    }

    private async Task LoadTransactions(string accountId, string accountName, int page, string? notice)
    {
        var result = await _connections.LoadTransactionsAsync(accountId, page);
        if (result.Items.Count == 0)
        {
            Status.Text = notice ?? "";
            AddText(ConnectionsService.NoTransactions);
            return;
        }

        Status.Text = notice is null ? result.Summary : $"{notice}\n{result.Summary}";
        foreach (var transaction in result.Items)
            AddText($"{transaction.Date.ToLocalTime():dd/MM/yyyy} - {transaction.Description}\n{transaction.Amount.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {transaction.Currency} | Revisão: {transaction.ReviewText}");
        if (result.HasPreviousPage)
            AddButton("Página anterior", () => ShowTransactions(accountId, accountName, page - 1));
        if (result.HasNextPage)
            AddButton("Próxima página", () => ShowTransactions(accountId, accountName, page + 1));
    }
}
