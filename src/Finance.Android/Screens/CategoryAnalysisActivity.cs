using Finance.Mobile.Core.Presentation;
﻿using System.Globalization;
using Android.App;
using Android.Widget;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.CategoryAnalysisActivity", Label = "Análise por categoria", Exported = false)]
public sealed class CategoryAnalysisActivity : ScreenBase
{
    private readonly List<(string Id, string Name, string Type)> _allAccounts = [];
    private string _source = "accounts"; // valores do parâmetro "source" da API
    private DateOnly? _startDate, _endDate;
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
            var data = (await AppServices.Api.Send(HttpMethod.Get, "open-finance/history/filter-options")).Data;
            _allAccounts.Clear();
            foreach (var item in data.GetProperty("accounts").EnumerateArray())
                _allAccounts.Add((
                    item.GetProperty("id").GetString()!,
                    item.GetProperty("name").GetString() ?? "Conta",
                    item.GetProperty("type").GetString() ?? "BANK"));
            BuildScreen();
            await Reload();
        }
        catch (Exception ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
    }

    private void BuildScreen()
    {
        SetUpScreen("Análise por categoria", "Despesas importadas por categoria. Não representa saldo oficial.", Finish);
        AddButton("Despesas das contas", async () => { _source = "accounts"; BuildScreen(); await Reload(); },
            _source == "accounts" ? ButtonStyle.Primary : ButtonStyle.Secondary);
        AddButton("Gastos dos cartões", async () => { _source = "cards"; BuildScreen(); await Reload(); },
            _source == "cards" ? ButtonStyle.Primary : ButtonStyle.Secondary);

        AddSection("Período", "Escolha um intervalo antes de aplicar a análise.");
        AddButton("Últimos 30 dias", async () =>
        {
            _endDate = DateOnly.FromDateTime(DateTime.Today);
            _startDate = _endDate.Value.AddDays(-29);
            UpdatePeriod();
            await Reload();
        }, ButtonStyle.Primary);
        AddButton("Este mês", async () =>
        {
            _endDate = DateOnly.FromDateTime(DateTime.Today);
            _startDate = new DateOnly(_endDate.Value.Year, _endDate.Value.Month, 1);
            UpdatePeriod();
            await Reload();
        });
        _period = AddText("Período: " + DescribePeriod());
        AddButton("Escolher data inicial", () => PickDate(true));
        AddButton("Escolher data final", () => PickDate(false));

        var sourceAccounts = SourceAccounts().ToArray();
        _account = AddSelect(_source == "cards" ? "Cartão" : "Conta", ["Todos", .. sourceAccounts.Select(x => x.Name)], 0);
        AddButton("Aplicar análise", Reload, ButtonStyle.Primary);
        _resultsStart = ContentLayout.ChildCount;
    }

    private IEnumerable<(string Id, string Name, string Type)> SourceAccounts() => _allAccounts.Where(x =>
        _source == "cards" ? string.Equals(x.Type, "CREDIT", StringComparison.OrdinalIgnoreCase)
            : string.Equals(x.Type, "BANK", StringComparison.OrdinalIgnoreCase));

    private Task PickDate(bool isStart)
    {
        var current = isStart ? _startDate : _endDate;
        var reference = current ?? DateOnly.FromDateTime(DateTime.Today);
        new DatePickerDialog(this, async (_, args) =>
        {
            var chosen = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth);
            if (isStart) _startDate = chosen; else _endDate = chosen;
            UpdatePeriod();
            await Reload();
        }, reference.Year, reference.Month - 1, reference.Day).Show();
        return Task.CompletedTask;
    }

    private void UpdatePeriod()
    {
        if (_period is not null) _period.Text = "Período: " + DescribePeriod();
    }

    private string DescribePeriod() => _startDate.HasValue || _endDate.HasValue
        ? $"{_startDate?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "início"} a {_endDate?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "hoje"}"
        : "últimos 30 dias";

    private async Task Reload()
    {
        while (ContentLayout.ChildCount > _resultsStart)
            ContentLayout.RemoveViewAt(_resultsStart);
        if (_startDate.HasValue && _endDate.HasValue && _startDate > _endDate)
        {
            Status.Text = "A data inicial deve ser anterior ou igual à data final.";
            return;
        }

        Status.Text = "Calculando análise...";
        try
        {
            var parameters = new List<string> { "source=" + _source };
            if (_startDate.HasValue) parameters.Add("startDate=" + _startDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (_endDate.HasValue) parameters.Add("endDate=" + _endDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            var sourceAccounts = SourceAccounts().ToArray();
            if (_account?.SelectedItemPosition > 0)
                parameters.Add("accountId=" + sourceAccounts[_account.SelectedItemPosition - 1].Id);

            var data = (await AppServices.Api.Send(HttpMethod.Get,
                "open-finance/history/category-summary?" + string.Join("&", parameters))).Data;
            Status.Text = _source == "cards"
                ? "Gastos dos cartões no período selecionado."
                : "Despesas das contas no período selecionado.";
            var currency = data.GetProperty("currency").GetString() ?? "BRL";
            foreach (var category in data.GetProperty("categories").EnumerateArray())
            {
                var name = AssistantLabels.Category(category.GetProperty("category").GetString());
                var amount = category.GetProperty("amount").GetDecimal();
                var percentage = category.GetProperty("percentage").GetDecimal();
                AddButton($"{name}\n{amount.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {currency} · {percentage:N2}%", () => Task.CompletedTask);
            }
            if (data.GetProperty("categories").GetArrayLength() == 0)
                AddText("Nenhuma despesa encontrada neste recorte.");
        }
        catch (Exception ex) { Status.Text = Finance.Mobile.Core.Presentation.FailureMessage.Of(ex); }
    }
}
