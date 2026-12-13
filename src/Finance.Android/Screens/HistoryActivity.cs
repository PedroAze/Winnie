using Finance.Mobile.Core.Presentation;
using System.Globalization;
using Android.App;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.HistoryActivity", Label = "Movimentações", Exported = false)]
public sealed class HistoryActivity : ScreenBase
{
    private readonly HistoryService _history = new(AppServices.Api);
    private HistoryFilterOptions _options = new([], [], []);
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
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = HistoryService.OptionsOffline; }
    }

    private async Task LoadOptions() => _options = await _history.LoadOptionsAsync();

    private void BuildFilters()
    {
        AddButton("Análise de despesas por categoria", () => { Open<CategoryAnalysisActivity>(); return Task.CompletedTask; }, ButtonStyle.Primary);
        _search = AddField("Buscar descrição");
        _startDateLabel = AddText("Data inicial: últimos 30 dias");
        AddButton("Escolher data inicial", () => PickDate(true));
        _endDateLabel = AddText("Data final: hoje");
        AddButton("Escolher data final", () => PickDate(false));
        _institution = AddSelect("Instituição", ["Todas", .. _options.Institutions.Select(x => x.Name)], 0);
        _account = AddSelect("Conta ou cartão", ["Todos", .. _options.Accounts.Select(x => x.Name)], 0);
        _direction = AddSelect("Sentido", ["Entradas e saídas", "Somente entradas", "Somente saídas"], 0);
        _review = AddSelect("Revisão", ["Todas", .. AssistantLabels.Reviews.Select(x => x.Label)], 0);
        if (_options.Categories.Count > 0)
            _category = AddSelect("Categoria", ["Todas", .. _options.Categories.Select(AssistantLabels.Category)], 0);
        else
            AddText(HistoryService.NoCategories);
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
            Status.Text = await _history.SuggestCategoriesAsync();
            await Start();
        }
        catch (ApiFailure ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = HistoryService.SuggestOffline; }
    }

    private async Task EnrichMerchants()
    {
        try
        {
            Status.Text = "Consultando estabelecimentos com CNPJ válido...";
            Status.Text = await _history.EnrichMerchantsAsync();
        }
        catch (ApiFailure ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = HistoryService.EnrichOffline; }
    }

    private async Task LoadPage()
    {
        try
        {
            RemoveResults();
            var page = await _history.LoadPageAsync(CurrentFilter());
            Status.Text = page.Summary;
            if (page.Items.Count == 0) AddText(HistoryService.EmptyPage);
            foreach (var item in page.Items)
            {
                var date = item.Date.ToLocalTime();
                var mark = item.InternalMark is null ? "" : "\n" + item.InternalMark;
                var button = AddButton($"{date:dd/MM/yyyy} · {item.Title}\n{item.SignedAmount.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {item.Currency} · {item.Account} · {item.Institution}{mark}", () =>
                {
                    OpenDetail(item, date);
                    return Task.CompletedTask;
                });
                button.ContentDescription = "Abrir detalhe de " + item.Title;
            }
            if (page.HasPreviousPage) AddButton("Página anterior", async () => { _page--; await LoadPage(); });
            if (page.HasNextPage) AddButton("Próxima página", async () => { _page++; await LoadPage(); });
        }
        catch (ApiFailure ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = HistoryService.PageOffline; }
    }

    private void RemoveResults() { while (ContentLayout.ChildCount > _resultsStart) ContentLayout.RemoveViewAt(_resultsStart); }

    private void OpenDetail(HistoryItem item, DateTimeOffset date)
    {
        var intent = new global::Android.Content.Intent().SetClassName("br.com.finance.assistente", "br.com.finance.assistente.TransactionDetailActivity");
        intent.PutExtra("id", item.Id);
        intent.PutExtra("date", date.ToString("dd/MM/yyyy")); intent.PutExtra("description", item.OriginalDescription);
        intent.PutExtra("personalDescription", item.PersonalDescription);
        intent.PutExtra("amount", item.SignedAmount.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))); intent.PutExtra("currency", item.Currency);
        intent.PutExtra("account", item.Account); intent.PutExtra("institution", item.Institution);
        intent.PutExtra("category", item.Category);
        intent.PutExtra("review", item.Review);
        intent.PutExtra("needsReconciliation", item.NeedsReconciliation);
        intent.PutExtra("internalMovementType", item.InternalMovementType);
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

    private HistoryFilter CurrentFilter() => new(
        _search?.Text,
        _selectedStartDate,
        _selectedEndDate,
        _institution!.SelectedItemPosition > 0 ? _options.Institutions[_institution.SelectedItemPosition - 1].Id : null,
        _account!.SelectedItemPosition > 0 ? _options.Accounts[_account.SelectedItemPosition - 1].Id : null,
        (HistoryDirection)_direction!.SelectedItemPosition,
        _review!.SelectedItemPosition > 0 ? AssistantLabels.Reviews[_review.SelectedItemPosition - 1].Code : null,
        _category?.SelectedItemPosition > 0 ? _options.Categories[_category.SelectedItemPosition - 1] : null,
        _page);
}
