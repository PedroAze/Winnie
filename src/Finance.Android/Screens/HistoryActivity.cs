using Finance.Mobile.Core.Presentation;
using System.Globalization;
using Android.App;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.HistoryActivity", Label = "Movimentações", Exported = false)]
public sealed class HistoryActivity : ScreenBase
{
    private readonly List<(string Id, string Name)> _institutions = [];
    private readonly List<(string Id, string Name)> _accounts = [];
    private readonly List<string> _categories = [];
    private EditText? _search;
    private DateOnly? _selectedStartDate, _selectedEndDate;
    private TextView? _startDateLabel, _endDateLabel;
    private Spinner? _institution, _account, _direction, _review, _category;
    private int _page = 1;
    private int _resultsStart;
    private bool _refreshOnReturn;

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        _ = Start();
    }

    protected override void OnResume()
    {
        base.OnResume();
        if (_refreshOnReturn)
        {
            _refreshOnReturn = false;
            _ = Start();
        }
    }

    private async Task Start()
    {
        SetUpScreen("Movimentações", "Histórico importado. Não representa saldo oficial.", Finish);
        Status.Text = "Carregando filtros e histórico...";
        try { await LoadOptions(); BuildFilters(); await LoadPage(); }
        catch (ApiFailure ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = "Não foi possível carregar o histórico agora."; }
    }

    private async Task LoadOptions()
    {
        _institutions.Clear(); _accounts.Clear(); _categories.Clear();
        var data = (await AppServices.Api.Send(HttpMethod.Get, "open-finance/history/filter-options")).Data;
        foreach (var item in data.GetProperty("institutions").EnumerateArray()) _institutions.Add((item.GetProperty("id").GetString()!, item.GetProperty("name").GetString() ?? "Instituição"));
        foreach (var item in data.GetProperty("accounts").EnumerateArray()) _accounts.Add((item.GetProperty("id").GetString()!, item.GetProperty("name").GetString() ?? "Conta"));
        foreach (var item in data.GetProperty("categories").EnumerateArray()) _categories.Add(item.GetString()!);
    }

    private void BuildFilters()
    {
        AddButton("Análise de despesas por categoria", () => { Open<CategoryAnalysisActivity>(); return Task.CompletedTask; }, ButtonStyle.Primary);
        _search = AddField("Buscar descrição");
        _startDateLabel = AddText("Data inicial: últimos 30 dias");
        AddButton("Escolher data inicial", () => PickDate(true));
        _endDateLabel = AddText("Data final: hoje");
        AddButton("Escolher data final", () => PickDate(false));
        _institution = AddSelect("Instituição", ["Todas", .. _institutions.Select(x => x.Name)], 0);
        _account = AddSelect("Conta ou cartão", ["Todos", .. _accounts.Select(x => x.Name)], 0);
        _direction = AddSelect("Sentido", ["Entradas e saídas", "Somente entradas", "Somente saídas"], 0);
        _review = AddSelect("Revisão", ["Todas", .. AssistantLabels.Reviews.Select(x => x.Label)], 0);
        if (_categories.Count > 0)
            _category = AddSelect("Categoria", ["Todas", .. _categories.Select(AssistantLabels.Category)], 0);
        else
            AddText("Você ainda não possui movimentações classificadas.");
        AddButton("Sugerir categorias automaticamente", SuggestCategories);
        AddButton("Identificar estabelecimentos por CNPJ", EnrichMerchants);
        AddButton("Aplicar filtros", async () => { _page = 1; await LoadPage(); }, ButtonStyle.Primary);
        AddButton("Limpar filtros", async () => { ClearFilters(); _page = 1; await LoadPage(); });
        _resultsStart = ContentLayout.ChildCount;
    }

    private void ClearFilters()
    {
        _search!.Text = ""; _selectedStartDate = _selectedEndDate = null;
        _startDateLabel!.Text = "Data inicial: últimos 30 dias";
        _endDateLabel!.Text = "Data final: hoje";
        _institution!.SetSelection(0); _account!.SetSelection(0); _direction!.SetSelection(0); _review!.SetSelection(0); _category?.SetSelection(0);
    }

    private async Task SuggestCategories()
    {
        try
        {
            Status.Text = "Classificando movimentações importadas...";
            var data = (await AppServices.Api.Send(HttpMethod.Post, "open-finance/history/categories/suggest")).Data;
            Status.Text = $"{data.GetProperty("classified").GetInt32()} sugestão(ões) criada(s). Você pode revisar cada uma no detalhe.";
            await Start();
        }
        catch (ApiFailure ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = "Não foi possível sugerir categorias agora."; }
    }

    private async Task EnrichMerchants()
    {
        try
        {
            Status.Text = "Consultando estabelecimentos com CNPJ válido...";
            var data = (await AppServices.Api.Send(HttpMethod.Post, "open-finance/history/merchants/enrich")).Data;
            Status.Text = $"{data.GetProperty("enriched").GetInt32()} estabelecimento(s) identificado(s) em {data.GetProperty("analyzed").GetInt32()} descrição(ões).";
        }
        catch (ApiFailure ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = "Não foi possível identificar estabelecimentos agora."; }
    }

    private async Task LoadPage()
    {
        try
        {
            RemoveResults();
            var data = (await AppServices.Api.Send(HttpMethod.Get, BuildUrl())).Data;
            var filters = data.GetProperty("appliedFilters");
            Status.Text = $"{data.GetProperty("total").GetInt32()} resultado(s) · página {data.GetProperty("page").GetInt32()}\nPeríodo: {filters.GetProperty("startDate").GetString()} a {filters.GetProperty("endDate").GetString()}";
            var transactions = data.GetProperty("transactions").EnumerateArray().ToArray();
            if (transactions.Length == 0) AddText("Nenhuma movimentação neste recorte. Ajuste ou limpe os filtros.");
            foreach (var t in transactions)
            {
                var date = t.GetProperty("date").GetDateTimeOffset().ToLocalTime();
                var description = t.GetProperty("personalDescription").GetString() ?? t.GetProperty("description").GetString() ?? "Sem descrição";
                // signedAmount: a card purchase shows as negative, an outflow (the bank sends it positive).
                var amount = t.GetProperty("signedAmount").GetDecimal(); var currency = t.GetProperty("currency").GetString() ?? "BRL";
                var internalType = t.GetProperty("internalMovementType").GetString();
                var account = t.GetProperty("account").GetProperty("name").GetString() ?? "Conta";
                var institution = t.GetProperty("institution").GetProperty("name").GetString() ?? "Instituição";
                var internalMark = internalType switch
                {
                    "investment" => "\n↔ Investimento (fora dos totais)",
                    "between_accounts" => "\n↔ Entre suas contas (fora dos totais)",
                    _ => ""
                };
                var button = AddButton($"{date:dd/MM/yyyy} · {description}\n{amount.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {currency} · {account} · {institution}{internalMark}", () =>
                {
                    OpenDetail(t, date, description, amount, currency, account, institution);
                    return Task.CompletedTask;
                });
                button.ContentDescription = "Abrir detalhe de " + description;
            }
            if (data.GetProperty("hasPreviousPage").GetBoolean()) AddButton("Página anterior", async () => { _page--; await LoadPage(); });
            if (data.GetProperty("hasNextPage").GetBoolean()) AddButton("Próxima página", async () => { _page++; await LoadPage(); });
        }
        catch (ApiFailure ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = "Não foi possível consultar o histórico agora."; }
    }

    private void RemoveResults() { while (ContentLayout.ChildCount > _resultsStart) ContentLayout.RemoveViewAt(_resultsStart); }

    private void OpenDetail(System.Text.Json.JsonElement transaction, DateTimeOffset date, string description, decimal amount, string currency, string account, string institution)
    {
        var intent = new global::Android.Content.Intent().SetClassName("br.com.finance.assistente", "br.com.finance.assistente.TransactionDetailActivity");
        intent.PutExtra("id", transaction.GetProperty("id").GetString());
        intent.PutExtra("date", date.ToString("dd/MM/yyyy")); intent.PutExtra("description", transaction.GetProperty("description").GetString() ?? description);
        intent.PutExtra("personalDescription", transaction.GetProperty("personalDescription").GetString());
        intent.PutExtra("amount", amount.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))); intent.PutExtra("currency", currency);
        intent.PutExtra("account", account); intent.PutExtra("institution", institution);
        intent.PutExtra("category", transaction.GetProperty("category").GetString());
        intent.PutExtra("review", transaction.GetProperty("review").GetString());
        intent.PutExtra("needsReconciliation", transaction.GetProperty("needsReconciliation").GetBoolean());
        intent.PutExtra("internalMovementType", transaction.GetProperty("internalMovementType").GetString());
        _refreshOnReturn = true;
        StartActivity(intent);
    }

    private Task PickDate(bool isStart)
    {
        var current = isStart ? _selectedStartDate : _selectedEndDate;
        var reference = current ?? DateOnly.FromDateTime(DateTime.Today);
        new DatePickerDialog(this, (_, args) =>
        {
            var chosen = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth);
            if (isStart)
            {
                _selectedStartDate = chosen;
                _startDateLabel!.Text = "Data inicial: " + chosen.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            else
            {
                _selectedEndDate = chosen;
                _endDateLabel!.Text = "Data final: " + chosen.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
        }, reference.Year, reference.Month - 1, reference.Day).Show();
        return Task.CompletedTask;
    }

    private string BuildUrl()
    {
        var p = new List<string> { $"page={_page}" }; Add("search", _search?.Text);
        if (_selectedStartDate.HasValue) Add("startDate", _selectedStartDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (_selectedEndDate.HasValue) Add("endDate", _selectedEndDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (_institution!.SelectedItemPosition > 0) Add("institutionId", _institutions[_institution.SelectedItemPosition - 1].Id);
        if (_account!.SelectedItemPosition > 0) Add("accountId", _accounts[_account.SelectedItemPosition - 1].Id);
        if (_direction!.SelectedItemPosition == 1) Add("direction", "inflow"); if (_direction.SelectedItemPosition == 2) Add("direction", "outflow");
        if (_review!.SelectedItemPosition > 0) Add("review", AssistantLabels.Reviews[_review.SelectedItemPosition - 1].Code);
        if (_category?.SelectedItemPosition > 0) Add("category", _categories[_category.SelectedItemPosition - 1]);
        return "open-finance/history/transactions?" + string.Join("&", p);
        void Add(string name, string? amount) { if (!string.IsNullOrWhiteSpace(amount)) p.Add(name + "=" + Uri.EscapeDataString(amount.Trim())); }
    }
}



