using System.Globalization;
using Android.App;
using Android.Graphics;
using Android.Views;
using Finance.Android.Preferences;
using Finance.Mobile.Core.Presentation;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.DashboardActivity", Label = "Visão geral", Exported = false)]
public sealed class DashboardActivity : ScreenBase
{
    private DashboardSnapshot? _snapshot;
    private DisplayPreferencesStore? _preferences;
    private readonly DashboardSyncService _syncService = new(AppServices.Api);
    private readonly List<FlowSource> _flowSources = [];
    private Guid? _selectedFlowSource;
    private string _flowMode = "accounts"; // valores do parâmetro "source" da API
    private bool _syncing;
    private int _dataIndex;
    private bool _dashboardBuilt;

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        _preferences = new DisplayPreferencesStore(this);
        _ = Load();
    }

    protected override void OnResume()
    {
        base.OnResume();
        if (Status is not null && _snapshot is null)
            _ = Load();
    }

    private async Task Load(bool shouldSync = false)
    {
        if (_syncing)
            return;
        _syncing = true;
        if (!_dashboardBuilt)
        {
            SetUpDashboard("Visão geral", "Acompanhe suas contas, cartões e movimentações em um só lugar.", OpenMenu);
            var refresh = DashboardButton("Atualizar dados", () => Load(shouldSync: true));
            var connect = DashboardButton("Conectar banco", () => { Open<ConnectOpenFinanceActivity>(); return Task.CompletedTask; });
            var openFinance = DashboardButton("Contas", () => { Open<OpenFinanceActivity>(); return Task.CompletedTask; });
            var reviewAction = DashboardButton("Pendências", () => { Open<ReviewActivity>(); return Task.CompletedTask; });
            var profile = DashboardButton("Mais", () => { Open<ProfileActivity>(); return Task.CompletedTask; });
            var quickActions = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            quickActions.AddView(connect, new LinearLayout.LayoutParams(0, Dp(44), 1) { RightMargin = Dp(4) });
            quickActions.AddView(refresh, new LinearLayout.LayoutParams(0, Dp(44), 1) { LeftMargin = Dp(4) });
            ContentLayout.AddView(quickActions, new LinearLayout.LayoutParams(-1, Dp(52)));
            var actions = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            actions.AddView(openFinance, new LinearLayout.LayoutParams(0, Dp(44), 1) { RightMargin = Dp(4) });
            actions.AddView(reviewAction, new LinearLayout.LayoutParams(0, Dp(44), 1) { LeftMargin = Dp(4), RightMargin = Dp(4) });
            actions.AddView(profile, new LinearLayout.LayoutParams(0, Dp(44), 1) { LeftMargin = Dp(4) });
            ContentLayout.AddView(actions, new LinearLayout.LayoutParams(-1, Dp(52)));
            _dataIndex = ContentLayout.ChildCount;
            _dashboardBuilt = true;
        }
        Status.Text = shouldSync ? "Atualizando dados..." : "Carregando dados...";

        try
        {
            var syncResult = shouldSync
                ? await _syncService.SynchronizeAsync()
                : new DashboardSyncResult([]);
            var connections = await AppServices.Api.Send(HttpMethod.Get,
                shouldSync ? "open-finance/saved-connections" : "open-finance/local-connections");
            var accounts = new List<AccountSummary>();
            _flowSources.Clear();
            DateTimeOffset? updatedAt = null;
            var syncFailures = syncResult.Failures;
            foreach (var connection in connections.Data.EnumerateArray())
            {
                var connectionId = connection.GetProperty("id").GetString();
                if (string.IsNullOrWhiteSpace(connectionId))
                    continue;

                var institution = InstitutionName(connection.GetProperty("institution").GetString());
                ApiResponse accountsResponse;
                try
                {
                    accountsResponse = await AppServices.Api.Send(
                        HttpMethod.Get, $"open-finance/connections/{connectionId}/accounts");
                }
                catch (ApiFailure)
                {
                    syncFailures++;
                    continue;
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
                {
                    syncFailures++;
                    continue;
                }

                foreach (var account in accountsResponse.Data.GetProperty("accounts").EnumerateArray())
                {
                    var updated = account.GetProperty("updatedAt").GetDateTimeOffset();
                    updatedAt = !updatedAt.HasValue || updated > updatedAt
                        ? updated
                        : updatedAt;
                    var accountName = account.GetProperty("name").GetString() ?? "Conta";
                    var accountType = account.GetProperty("type").GetString() ?? "UNKNOWN";
                    var displayedInstitution = institution == "Instituição bancária"
                        ? InstitutionName(account.GetProperty("marketingName").GetString()) is var marketing
                            && marketing != "Instituição bancária"
                                ? marketing
                                : accountName
                        : institution;
                    accounts.Add(new AccountSummary(
                        displayedInstitution,
                        accountType,
                        accountName,
                        account.GetProperty("number").GetString() ?? "",
                        account.GetProperty("balance").GetDecimal(),
                        account.GetProperty("currency").GetString() ?? "BRL",
                        updated));
                    if (Guid.TryParse(account.GetProperty("id").GetString(), out var accountId))
                        _flowSources.Add(new FlowSource(accountId, displayedInstitution, accountName, accountType));
                }
            }

            accounts = accounts
                .GroupBy(x => $"{x.Institution}|{x.Name}|{x.MaskedNumber}|{x.Currency}", StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();
            _snapshot = DashboardAggregator.Create(
                accounts,
                0,
                accounts.Count == 0
                    ? SyncState.Empty
                    : syncFailures == 0 ? SyncState.Available : SyncState.Partial,
                updatedAt,
                shouldSync && syncFailures == 0 && syncResult.Failures == 0
                    ? $"Sincronização concluída. {syncResult.NewTransactions} nova(s) transação(ões)."
                    : shouldSync
                        ? $"{syncFailures} operação(ões) não puderam ser atualizadas."
                        : "Dados locais carregados. Toque em Atualizar dados para consultar os bancos.");
            if (_selectedFlowSource.HasValue && !_flowSources.Any(x => x.Id == _selectedFlowSource))
                _selectedFlowSource = null;
            var monthlyFlow = await LoadMonthlyFlow(_selectedFlowSource, _flowMode);
            Render(_snapshot, monthlyFlow);
        }
        catch (ApiFailure ex)
        {
            Status.Text = FailureMessage.Of(ex);
            if (_snapshot is not null)
                Render(_snapshot with { State = SyncState.Stale, Warning = ex.Message });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Status.Text = FailureMessage.Of(ex) + " Os dados anteriores continuam dispon�veis.";
            if (_snapshot is not null)
                Render(_snapshot with { State = SyncState.Stale, Warning = "Dados desatualizados." });
        }
        finally
        {
            _syncing = false;
        }
    }

    private void Render(DashboardSnapshot snapshot, IReadOnlyList<MonthlyFlow>? monthlyFlow = null)
    {
        while (ContentLayout.ChildCount > _dataIndex)
            ContentLayout.RemoveViewAt(_dataIndex);

        var summary = DashboardCard("Patrimônio disponível", "Dados importados · não representam saldo oficial.", Color.Rgb(105, 125, 255));
        summary.SetPadding(Dp(20), Dp(18), Dp(20), Dp(18));
        foreach (var total in snapshot.Totals)
            DashboardValue(summary, FormatAmount(total.Total, total.Currency), Color.White);
        summary.AddView(DashboardText(
            snapshot.State switch
            {
                SyncState.Empty => "Conecte um banco para começar",
                SyncState.Stale => "Dados desatualizados",
                SyncState.Partial => "Atualização parcial",
                _ => "Tudo atualizado"
            }, 13, Color.Rgb(177, 184, 205)));

        var itemsSummary = DashboardCard("Visão rápida", "O que está acontecendo agora", Color.Rgb(105, 125, 255));
        var indicators = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        AddIndicator(indicators, "CONTAS", snapshot.Accounts.Count.ToString(), Color.Rgb(91, 220, 157));
        AddIndicator(indicators, "CARTÕES", snapshot.Cards.Count.ToString(), Color.Rgb(255, 130, 143));
        AddIndicator(indicators, "PENDÊNCIAS", snapshot.Pending.Total.ToString(), Color.Rgb(255, 192, 91));
        itemsSummary.AddView(indicators);

        RenderAmounts("Contas bancárias", snapshot.Accounts, Color.Rgb(91, 220, 157));
        RenderAmounts("Cartões de crédito", snapshot.Cards, Color.Rgb(255, 130, 143));

        var totals = DashboardCard("Totais por moeda", "Mantidos separados pela moeda de origem.", Color.Rgb(91, 220, 157));
        foreach (var total in snapshot.Totals)
            AddRow(totals, total.Currency, FormatAmount(total.Total, total.Currency), Color.Rgb(91, 220, 157));

        var pendingReviews = DashboardCard("Pendências", "Itens que precisam da sua atenção.", Color.Rgb(255, 192, 91));
        AddRow(pendingReviews, snapshot.Pending.Total == 0 ? "Tudo em dia" : snapshot.Pending.Label,
            snapshot.Pending.Total == 0 ? "✓" : snapshot.Pending.Total.ToString(), Color.Rgb(255, 192, 91));
        if (snapshot.UpdatedAt.HasValue)
            pendingReviews.AddView(DashboardText($"Atualizado em {snapshot.UpdatedAt.Value.ToLocalTime():dd/MM/yyyy HH:mm}", 12, Color.Rgb(145, 145, 154)));
        if (!string.IsNullOrWhiteSpace(snapshot.Warning))
            Status.Text = snapshot.Warning;
        RenderMonthlyFlow(monthlyFlow ?? []);
    }

    private async Task<IReadOnlyList<MonthlyFlow>> LoadMonthlyFlow(Guid? accountId, string mode)
    {
        try
        {
            var route = "open-finance/history/monthly-summary?source=" + mode;
            if (accountId.HasValue)
                route += "&accountId=" + accountId.Value;
            var data = (await AppServices.Api.Send(HttpMethod.Get, route)).Data;
            var currency = data.GetProperty("currency").GetString() ?? "BRL";
            return data.GetProperty("summary").EnumerateArray().Select(item => new MonthlyFlow(
                item.GetProperty("month").GetString() ?? "",
                item.GetProperty("inflows").GetDecimal(),
                item.GetProperty("outflows").GetDecimal(),
                currency)).ToArray();
        }
        catch (Exception ex) when (ex is ApiFailure or HttpRequestException or TaskCanceledException)
        {
            return [];
        }
    }

    private void RenderMonthlyFlow(IReadOnlyList<MonthlyFlow> flow)
    {
        var source = _selectedFlowSource.HasValue
            ? _flowSources.FirstOrDefault(x => x.Id == _selectedFlowSource.Value)
            : null;
        var isCardSummary = source?.IsCard ?? (! _selectedFlowSource.HasValue && _flowMode == "cards");
        var sourceDescription = source is not null
            ? $"Fonte: {source.DisplayName}. Transferências internas não entram no total."
            : isCardSummary
                ? "Gastos no cartão. Compras e cobranças ficam separadas do fluxo da conta."
                : "Fluxo de caixa das contas bancárias. Cartões de crédito não entram aqui.";
        var card = DashboardCard("Fluxo mensal", flow.Count == 0
            ? "Ainda não há movimentações importadas para o gráfico."
            : sourceDescription, Color.Rgb(124, 92, 255));
        var selectSource = new Button(this) { Text = "Alterar fonte do gráfico", TextSize = 13 };
        selectSource.SetAllCaps(false);
        selectSource.SetTextColor(Color.Rgb(215, 215, 222));
        selectSource.Background = Background(Color.Rgb(31, 41, 67), Color.Rgb(56, 69, 104));
        selectSource.Click += (_, _) => OpenSourcePicker();
        card.AddView(selectSource, new LinearLayout.LayoutParams(-1, Dp(42)) { TopMargin = Dp(8), BottomMargin = Dp(8) });
        if (flow.Count == 0) return;

        var largestAmount = flow.Max(x => Math.Max(x.Inflows, x.Outflows));
        foreach (var item in flow)
        {
            var month = DateTime.ParseExact(item.Month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture)
                .ToString("MMM", CultureInfo.GetCultureInfo("pt-BR"));
            AddRow(card, month, FormatAmount(item.Net, item.Currency),
                item.Net >= 0m ? Color.Rgb(67, 213, 159) : Color.Rgb(255, 130, 143));
            AddFlow(card, isCardSummary ? "Créditos e estornos" : "Entradas", item.Inflows, largestAmount, Color.Rgb(67, 213, 159), item.Currency);
            AddFlow(card, isCardSummary ? "Compras e cobranças" : "Saídas", item.Outflows, largestAmount, Color.Rgb(255, 130, 143), item.Currency);
        }
        card.AddView(DashboardText("Verde: entradas · Rosa: saídas", 12, Color.Rgb(174, 185, 214)));
    }

    private void OpenSourcePicker()
    {
        var sources = _flowSources.OrderByDescending(x => x.IsBankAccount).ThenBy(x => x.DisplayName).ToArray();
        var options = new[] { "Fluxo de caixa (todas as contas bancárias)", "Gastos no cartão (todos os cartões)" }
            .Concat(sources.Select(x => x.DisplayName)).ToArray();
        var selectedSource = _selectedFlowSource;
        var selected = selectedSource.HasValue
            ? Array.FindIndex(sources, x => x.Id == selectedSource.Value) + 2
            : _flowMode == "cards" ? 1 : 0;
        var builder = new AlertDialog.Builder(this)!;
        AlertDialog? dialog = null;
        builder.SetTitle("Fonte do fluxo mensal")!
            .SetSingleChoiceItems(options, Math.Max(0, selected), (_, args) =>
            {
                _selectedFlowSource = args.Which < 2 ? null : sources[args.Which - 2].Id;
                _flowMode = args.Which == 1 ? "cards" : "accounts";
                dialog?.Dismiss();
                _ = RefreshMonthlyFlow();
            })!
            .SetNegativeButton("Cancelar", (_, _) => { });
        dialog = builder.Create()!;
        dialog.Show();
    }

    private async Task RefreshMonthlyFlow()
    {
        if (_snapshot is null) return;
        Status.Text = "Atualizando gráfico...";
        var flow = await LoadMonthlyFlow(_selectedFlowSource, _flowMode);
        Render(_snapshot, flow);
    }

    private void AddFlow(LinearLayout card, string label, decimal amount, decimal largestAmount, Color color, string currency)
    {
        var header = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        header.AddView(DashboardText(label, 12, Color.Rgb(174, 185, 214)), new LinearLayout.LayoutParams(0, -2, 1));
        header.AddView(DashboardText(FormatAmount(amount, currency), 12, color));
        card.AddView(header);
        var row = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        row.SetPadding(0, Dp(2), 0, Dp(2));
        var ratio = largestAmount == 0m ? 0f : Math.Max(0.03f, (float)(amount / largestAmount));
        var fill = new View(this);
        fill.Background = Background(color, color);
        row.AddView(fill, new LinearLayout.LayoutParams(0, Dp(7), ratio));
        row.AddView(new View(this), new LinearLayout.LayoutParams(0, Dp(7), Math.Max(0.01f, 1f - ratio)));
        card.AddView(row);
    }

    private void AddIndicator(LinearLayout container, string label, string amount, Color color)
    {
        var block = new LinearLayout(this) { Orientation = Orientation.Vertical };
        block.SetPadding(0, Dp(4), Dp(10), Dp(4));
        block.AddView(DashboardText(label, 10, Color.Rgb(145, 145, 154)));
        DashboardValue(block, amount, color);
        container.AddView(block, new LinearLayout.LayoutParams(0, -2, 1));
    }

    private void AddRow(LinearLayout card, string title, string amount, Color color)
    {
        var row = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        row.SetGravity(GravityFlags.CenterVertical);
        row.SetPadding(0, Dp(5), 0, Dp(5));
        row.AddView(DashboardText(title, 14, Color.Rgb(215, 215, 222)),
            new LinearLayout.LayoutParams(0, -2, 1));
        var amountView = DashboardText(amount, 16, color);
        amountView.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        row.AddView(amountView);
        card.AddView(row);
    }

    private string FormatAmount(decimal amount, string currency) =>
        _preferences?.HideValues == true
            ? "••••"
            : $"{amount.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {currency}";

    private static string InstitutionName(string? name) =>
        string.IsNullOrWhiteSpace(name) || name.Contains("pluggy", StringComparison.OrdinalIgnoreCase)
            ? "Instituição bancária"
            : name.Trim();

    private void RenderAmounts(string title, IReadOnlyList<AccountSummary> accounts, Color color)
    {
        var card = DashboardCard(title, accounts.Count == 0 ? "Nenhum item sincronizado." : $"{accounts.Count} item(ns)", color);
        foreach (var account in accounts.Take(10))
        {
            var name = $"{account.Institution} · {account.Name}\n{DashboardAggregator.Mask(account.MaskedNumber)}";
            AddRow(card, name, FormatAmount(account.Balance, account.Currency), color);
        }

        if (accounts.Count > 10)
            card.AddView(DashboardText("Exibindo os 10 itens mais relevantes.", 12, Color.Rgb(145, 145, 154)));
    }

    private Button DashboardButton(string text, Func<Task> act)
    {
        var button = new Button(this) { Text = text, TextSize = 12 };
        button.SetAllCaps(false);
        button.SetTextColor(Color.Rgb(215, 215, 222));
        button.SetMinHeight(Dp(42));
        button.Background = new global::Android.Graphics.Drawables.RippleDrawable(
            global::Android.Content.Res.ColorStateList.ValueOf(Color.Argb(96, 124, 92, 255)),
            Background(Color.Rgb(22, 29, 48), Color.Rgb(56, 69, 104)), null);
        button.Click += async (_, _) => { button.PerformHapticFeedback(FeedbackConstants.KeyboardTap); await act(); };
        return button;
    }

    private void OpenMenu()
    {
        var builder = new AlertDialog.Builder(this);
        builder.SetTitle("Menu");
        builder.SetItems(new[] { "Contas", "Movimentações", "Organização", "Perfil e preferências", "Sair" }, (_, args) =>
        {
            switch (args?.Which ?? -1)
            {
                case 0: OpenSubmenu("Contas", ["Conectar banco", "Contas conectadas"],
                    [() => Open<ConnectOpenFinanceActivity>(), () => Open<OpenFinanceActivity>()]); break;
                case 1: OpenSubmenu("Movimentações", ["Histórico", "Análise por categoria", "Pendências"],
                    [() => Open<HistoricoActivity>(), () => Open<CategoryAnalysisActivity>(), () => Open<ReviewActivity>()]); break;
                case 2: OpenSubmenu("Organização", ["Regras de categoria", "Capturar notificações bancárias"],
                    [() => Open<CategoryRulesActivity>(), () => Open<SourcesActivity>()]); break;
                case 3: OpenSubmenu("Perfil e preferências", ["Meu perfil", "Preferências"],
                    [() => Open<ProfileActivity>(), () => Open<PreferencesActivity>()]); break;
                case 4: SignOut(); break;
            }
        });
        builder.SetNegativeButton("Fechar", (_, _) => { });
        builder.Show();
    }

    private void OpenSubmenu(string title, string[] options, Action[] actions)
    {
        // Sem encadear: os bindings Android devolvem Builder? em cada Set*.
        var builder = new AlertDialog.Builder(this);
        builder.SetTitle(title);
        builder.SetItems(options, (_, args) =>
        {
            var index = args?.Which ?? -1;
            if (index >= 0 && index < actions.Length) actions[index]();
        });
        builder.SetNegativeButton("Voltar", (_, _) => OpenMenu());
        builder.Show();
    }

    private void SignOut()
    {
        Capture.CaptureState.Pause();
        _preferences?.Clear();
        var revocation = AppServices.Api.SignOut();
        OpenLogin();
        _ = revocation;
    }

    private sealed record MonthlyFlow(string Month, decimal Inflows, decimal Outflows, string Currency)
    {
        public decimal Net => Inflows - Outflows;
    }

    private sealed record FlowSource(Guid Id, string Institution, string Name, string Type)
    {
        public bool IsBankAccount => string.Equals(Type, "BANK", StringComparison.OrdinalIgnoreCase);
        public bool IsCard => string.Equals(Type, "CREDIT", StringComparison.OrdinalIgnoreCase);
        public string DisplayName => $"{Institution} · {Name}";
    }
}
