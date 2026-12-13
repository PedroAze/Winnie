using Android.App;
using Android.Widget;
using Finance.Mobile.Core.Presentation;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.CategoryAnalysisActivity", Label = "Análise por categoria", Exported = false)]
public sealed class CategoryAnalysisActivity : ScreenBase
{
    private readonly CategoryAnalysisService _analysis = new(AppServices.Api);
    private IReadOnlyList<AnalysisAccount> _allAccounts = [];
    private CategoryAnalysisFilter _filter = new();
    private Spinner? _account;
    private TextView? _period;
    private int _resultsStart;

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        SetUpScreen("Análise por categoria", "Despesas importadas por categoria. Não representa saldo oficial.", Finish);
        _ = Start();
    }

    private async Task Start()
    {
        try
        {
            Status.Text = "Carregando opções da análise...";
            _allAccounts = await _analysis.LoadAccountsAsync();
            BuildScreen();
            await Reload();
        }
        catch (Exception ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
    }

    private void BuildScreen()
    {
        SetUpScreen("Análise por categoria", "Despesas importadas por categoria. Não representa saldo oficial.", Finish);
        AddButton("Despesas das contas", () => ChangeSource(SpendingSource.Accounts),
            _filter.Source == SpendingSource.Accounts ? ButtonStyle.Primary : ButtonStyle.Secondary);
        AddButton("Gastos dos cartões", () => ChangeSource(SpendingSource.Cards),
            _filter.Source == SpendingSource.Cards ? ButtonStyle.Primary : ButtonStyle.Secondary);

        AddSection("Período", "Escolha um intervalo antes de aplicar a análise.");
        AddButton("Últimos 30 dias", () => ChangePeriod(CategoryAnalysisFilter.Last30Days(_filter.Source, Today)), ButtonStyle.Primary);
        AddButton("Este mês", () => ChangePeriod(CategoryAnalysisFilter.ThisMonth(_filter.Source, Today)));
        _period = AddText("Período: " + _filter.PeriodText);
        AddButton("Escolher data inicial", () => PickDate(true));
        AddButton("Escolher data final", () => PickDate(false));

        _account = AddSelect(CategoryAnalysisService.AccountLabel(_filter.Source), ["Todos", .. SourceAccounts().Select(x => x.Name)], 0);
        AddButton("Aplicar análise", Reload, ButtonStyle.Primary);
        _resultsStart = ContentLayout.ChildCount;
    }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    // Switching source keeps the period; the account list is rebuilt, so the account goes back to "Todos".
    private async Task ChangeSource(SpendingSource source)
    {
        _filter = _filter with { Source = source, AccountId = null };
        BuildScreen();
        await Reload();
    }

    private async Task ChangePeriod(CategoryAnalysisFilter period)
    {
        _filter = _filter with { StartDate = period.StartDate, EndDate = period.EndDate };
        UpdatePeriod();
        await Reload();
    }

    private AnalysisAccount[] SourceAccounts() => _allAccounts.Where(x => x.BelongsTo(_filter.Source)).ToArray();

    private Task PickDate(bool isStart)
    {
        var reference = (isStart ? _filter.StartDate : _filter.EndDate) ?? Today;
        new DatePickerDialog(this, async (_, args) =>
        {
            var chosen = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth);
            _filter = isStart ? _filter with { StartDate = chosen } : _filter with { EndDate = chosen };
            UpdatePeriod();
            await Reload();
        }, reference.Year, reference.Month - 1, reference.Day).Show();
        return Task.CompletedTask;
    }

    private void UpdatePeriod()
    {
        if (_period is not null) _period.Text = "Período: " + _filter.PeriodText;
    }

    private async Task Reload()
    {
        while (ContentLayout.ChildCount > _resultsStart)
            ContentLayout.RemoveViewAt(_resultsStart);
        var accounts = SourceAccounts();
        _filter = _filter with { AccountId = _account?.SelectedItemPosition > 0 ? accounts[_account.SelectedItemPosition - 1].Id : null };
        if (!_filter.HasValidPeriod)
        {
            Status.Text = CategoryAnalysisFilter.InvalidPeriod;
            return;
        }

        Status.Text = "Calculando análise...";
        try
        {
            var spending = await _analysis.LoadAsync(_filter);
            Status.Text = CategoryAnalysisService.Heading(_filter.Source);
            foreach (var category in spending)
                AddButton($"{category.Label}\n{AmountText.Format(category.Amount, category.Currency)} · {category.PercentageText}", () => Task.CompletedTask);
            if (spending.Count == 0)
                AddText(CategoryAnalysisService.NoSpending);
        }
        catch (Exception ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
    }
}
