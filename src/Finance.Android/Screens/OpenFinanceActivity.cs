using Finance.Mobile.Core.Presentation;
using System.Globalization;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.OpenFinanceActivity", Label = "Open Finance", Exported = false)]
public sealed class OpenFinanceActivity : ScreenBase
{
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
            var response = await AppServices.Api.Send(HttpMethod.Get, "open-finance/saved-connections");
            var connections = response.Data.EnumerateArray().ToArray();
            if (connections.Length == 0)
            {
                AddText("Nenhuma instituição conectada. Use “Conectar banco” no overview.");
                Status.Text = "Nenhuma conexão encontrada.";
                return;
            }

            Status.Text = $"{connections.Length} conexão(ões) cadastrada(s).";
            foreach (var connection in connections)
            {
                var id = connection.GetProperty("id").GetString();
                if (string.IsNullOrWhiteSpace(id))
                    continue;

                var institution = await GetInstitutionName(id,
                    InstitutionName(connection.GetProperty("institution").GetString()));
                var state = connection.GetProperty("status").GetString() ?? "unknown";
                AddButton($"{institution}\n{ReadableStatus(state)}", () => ShowAccounts(id, institution));
            }
        }
        catch (ApiFailure ex)
        {
            Status.Text = ex.Message;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Status.Text = "Não foi possível consultar as conexões agora.";
        }
    }

    private async Task ShowAccounts(string connectionId, string institution)
    {
        SetUpScreen(institution, "Contas e cartões desta instituição.", Finish);
        AddButton("Sincronizar contas", async () =>
        {
            await AppServices.Api.Send(
                HttpMethod.Post,
                $"open-finance/connections/{connectionId}/accounts/sync",
                new { });
            await ShowAccounts(connectionId, institution);
        }, ButtonStyle.Primary);
        AddButton("Remover esta conexão", () => ConfirmRemoval(connectionId, institution), ButtonStyle.Destructive);
        var response = await AppServices.Api.Send(
            HttpMethod.Get, $"open-finance/connections/{connectionId}/accounts");
        var accounts = response.Data.GetProperty("accounts").EnumerateArray().ToArray();
        if (accounts.Length == 0)
        {
            AddText("Nenhuma conta sincronizada. Toque em “Sincronizar contas”.");
            return;
        }

        Status.Text = $"{accounts.Length} conta(s) encontrada(s).";
        foreach (var account in accounts)
        {
            var id = account.GetProperty("id").GetString();
            if (string.IsNullOrWhiteSpace(id))
                continue;

            var name = account.GetProperty("name").GetString() ?? "Conta";
            var balance = account.GetProperty("balance").GetDecimal();
            var currency = account.GetProperty("currency").GetString() ?? "BRL";
            AddButton($"{name}\n{balance.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {currency}",
                () => ShowTransactions(id, name));
        }
    }

    private Task ConfirmRemoval(string connectionId, string institution)
    {
        var builder = new AlertDialog.Builder(this)!;
        builder.SetTitle("Remover conexão?")!
            .SetMessage($"A conexão com {institution}, suas contas e transações importadas serão removidas apenas do Winnie. A autorização no banco não será revogada automaticamente.")!
            .SetNegativeButton("Cancelar", (_, _) => { })!
            .SetPositiveButton("Remover", async (_, _) => await RemoveConnection(connectionId));
        builder.Show();
        return Task.CompletedTask;
    }

    private async Task RemoveConnection(string connectionId)
    {
        await AppServices.Api.Send(HttpMethod.Delete, $"open-finance/connections/{connectionId}");
        await LoadConnections();
        Status.Text = "Conexão removida do Winnie.";
    }

    // Cada troca de página (ou atualização) remonta a tela inteira, para a lista não acumular.
    private async Task ShowTransactions(string accountId, string accountName, int page = 1, string? notice = null)
    {
        SetUpScreen(accountName, "Transações importadas em modo somente leitura.", Finish);
        AddButton("Atualizar transações", async () =>
        {
            var result = await AppServices.Api.Send(
                HttpMethod.Post,
                $"open-finance/accounts/{accountId}/transactions/sync",
                new { });
            var added = result.Data.GetProperty("imported").GetInt32();
            await ShowTransactions(accountId, accountName, 1, $"Sincronização concluída. Novas: {added}.");
        }, ButtonStyle.Primary);
        await LoadTransactions(accountId, accountName, page, notice);
    }

    private async Task LoadTransactions(string accountId, string accountName, int page, string? notice)
    {
        var response = await AppServices.Api.Send(
            HttpMethod.Get, $"open-finance/accounts/{accountId}/transactions?page={page}");
        var data = response.Data;
        var transactions = data.GetProperty("transactions").EnumerateArray().ToArray();
        if (transactions.Length == 0)
        {
            Status.Text = notice ?? "";
            AddText("Nenhuma transação importada.");
            return;
        }

        var summary = $"{data.GetProperty("total").GetInt32()} transação(ões) importada(s) · página {page}";
        Status.Text = notice is null ? summary : $"{notice}\n{summary}";
        foreach (var transaction in transactions)
        {
            var date = transaction.GetProperty("date").GetDateTimeOffset().ToLocalTime();
            var description = transaction.GetProperty("description").GetString() ?? "Sem descrição";
            var amount = transaction.GetProperty("amount").GetDecimal();
            var currency = transaction.GetProperty("currency").GetString() ?? "BRL";
            var review = AssistantLabels.Review(transaction.GetProperty("review").GetString() ?? "pending");
            AddText($"{date:dd/MM/yyyy} - {description}\n{amount.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {currency} | Revisão: {review}");
        }
        if (data.GetProperty("hasPreviousPage").GetBoolean())
            AddButton("Página anterior", () => ShowTransactions(accountId, accountName, page - 1));
        if (data.GetProperty("hasNextPage").GetBoolean())
            AddButton("Próxima página", () => ShowTransactions(accountId, accountName, page + 1));
    }

    private static string InstitutionName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)
            || name.Contains("pluggy", StringComparison.OrdinalIgnoreCase))
            return "Instituição bancária";
        return name.Trim();
    }

    private static string ReadableStatus(string state) =>
        state.Equals("UPDATED", StringComparison.OrdinalIgnoreCase) ? "Conectada e atualizada" :
        state.Equals("LOGIN_ERROR", StringComparison.OrdinalIgnoreCase) ? "Precisa de atenção" :
        state.Equals("CONNECTED", StringComparison.OrdinalIgnoreCase) ? "Conectada" :
        AssistantLabels.Describe(state);

    private async Task<string> GetInstitutionName(string connectionId, string fallback)
    {
        if (fallback != "Instituição bancária")
            return fallback;

        try
        {
            var response = await AppServices.Api.Send(
                HttpMethod.Get, $"open-finance/connections/{connectionId}/accounts");
            var account = response.Data.GetProperty("accounts").EnumerateArray().FirstOrDefault();
            if (account.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                var marketingName = InstitutionName(account.GetProperty("marketingName").GetString());
                if (marketingName != "Instituição bancária")
                    return marketingName;

                var name = InstitutionName(account.GetProperty("name").GetString());
                if (name != "Instituição bancária")
                    return name;
            }
        }
        catch (Exception ex) when (ex is ApiFailure or HttpRequestException or TaskCanceledException)
        {
            Status.Text = "Instituição identificada parcialmente. Os dados das contas continuam disponíveis.";
        }

        return fallback;
    }

}
