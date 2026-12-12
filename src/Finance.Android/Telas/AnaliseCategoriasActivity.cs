using Finance.Mobile.Core.Apresentacao;
﻿using System.Globalization;
using Android.App;
using Android.Widget;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.AnaliseCategoriasActivity", Label = "Análise por categoria", Exported = false)]
public sealed class AnaliseCategoriasActivity : TelaBase
{
    private readonly List<(string Id, string Nome, string Tipo)> _todasAsContas = [];
    private string _fonte = "accounts"; // valores do parâmetro "source" da API
    private DateOnly? _dataInicial, _dataFinal;
    private Spinner? _conta;
    private TextView? _periodo;
    private int _inicioResultados;

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        Montar("Análise por categoria", "Despesas importadas por categoria. Não representa saldo oficial.", Finish);
        _ = Iniciar();
    }

    private async Task Iniciar()
    {
        try
        {
            Status.Text = "Carregando opções da análise...";
            var dados = (await AppServices.Api.Enviar(HttpMethod.Get, "open-finance/history/filter-options")).Dados;
            _todasAsContas.Clear();
            foreach (var item in dados.GetProperty("accounts").EnumerateArray())
                _todasAsContas.Add((
                    item.GetProperty("id").GetString()!,
                    item.GetProperty("name").GetString() ?? "Conta",
                    item.GetProperty("type").GetString() ?? "BANK"));
            MontarTela();
            await Recarregar();
        }
        catch (Exception ex) { Status.Text = Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para(ex); }
    }

    private void MontarTela()
    {
        Montar("Análise por categoria", "Despesas importadas por categoria. Não representa saldo oficial.", Finish);
        Botao("Despesas das contas", async () => { _fonte = "accounts"; MontarTela(); await Recarregar(); },
            _fonte == "accounts" ? EstiloBotao.Principal : EstiloBotao.Secundario);
        Botao("Gastos dos cartões", async () => { _fonte = "cards"; MontarTela(); await Recarregar(); },
            _fonte == "cards" ? EstiloBotao.Principal : EstiloBotao.Secundario);

        Secao("Período", "Escolha um intervalo antes de aplicar a análise.");
        Botao("Últimos 30 dias", async () =>
        {
            _dataFinal = DateOnly.FromDateTime(DateTime.Today);
            _dataInicial = _dataFinal.Value.AddDays(-29);
            AtualizarPeriodo();
            await Recarregar();
        }, EstiloBotao.Principal);
        Botao("Este mês", async () =>
        {
            _dataFinal = DateOnly.FromDateTime(DateTime.Today);
            _dataInicial = new DateOnly(_dataFinal.Value.Year, _dataFinal.Value.Month, 1);
            AtualizarPeriodo();
            await Recarregar();
        });
        _periodo = Texto("Período: " + DescreverPeriodo());
        Botao("Escolher data inicial", () => EscolherData(true));
        Botao("Escolher data final", () => EscolherData(false));

        var contasDaFonte = ContasDaFonte().ToArray();
        _conta = Selecao(_fonte == "cards" ? "Cartão" : "Conta", ["Todos", .. contasDaFonte.Select(x => x.Nome)], 0);
        Botao("Aplicar análise", Recarregar, EstiloBotao.Principal);
        _inicioResultados = Conteudo.ChildCount;
    }

    private IEnumerable<(string Id, string Nome, string Tipo)> ContasDaFonte() => _todasAsContas.Where(x =>
        _fonte == "cards" ? string.Equals(x.Tipo, "CREDIT", StringComparison.OrdinalIgnoreCase)
            : string.Equals(x.Tipo, "BANK", StringComparison.OrdinalIgnoreCase));

    private Task EscolherData(bool inicial)
    {
        var atual = inicial ? _dataInicial : _dataFinal;
        var referencia = atual ?? DateOnly.FromDateTime(DateTime.Today);
        new DatePickerDialog(this, async (_, args) =>
        {
            var escolhida = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth);
            if (inicial) _dataInicial = escolhida; else _dataFinal = escolhida;
            AtualizarPeriodo();
            await Recarregar();
        }, referencia.Year, referencia.Month - 1, referencia.Day).Show();
        return Task.CompletedTask;
    }

    private void AtualizarPeriodo()
    {
        if (_periodo is not null) _periodo.Text = "Período: " + DescreverPeriodo();
    }

    private string DescreverPeriodo() => _dataInicial.HasValue || _dataFinal.HasValue
        ? $"{_dataInicial?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "início"} a {_dataFinal?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "hoje"}"
        : "últimos 30 dias";

    private async Task Recarregar()
    {
        while (Conteudo.ChildCount > _inicioResultados)
            Conteudo.RemoveViewAt(_inicioResultados);
        if (_dataInicial.HasValue && _dataFinal.HasValue && _dataInicial > _dataFinal)
        {
            Status.Text = "A data inicial deve ser anterior ou igual à data final.";
            return;
        }

        Status.Text = "Calculando análise...";
        try
        {
            var parametros = new List<string> { "source=" + _fonte };
            if (_dataInicial.HasValue) parametros.Add("startDate=" + _dataInicial.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (_dataFinal.HasValue) parametros.Add("endDate=" + _dataFinal.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            var contasDaFonte = ContasDaFonte().ToArray();
            if (_conta?.SelectedItemPosition > 0)
                parametros.Add("accountId=" + contasDaFonte[_conta.SelectedItemPosition - 1].Id);

            var dados = (await AppServices.Api.Enviar(HttpMethod.Get,
                "open-finance/history/category-summary?" + string.Join("&", parametros))).Dados;
            Status.Text = _fonte == "cards"
                ? "Gastos dos cartões no período selecionado."
                : "Despesas das contas no período selecionado.";
            var moeda = dados.GetProperty("currency").GetString() ?? "BRL";
            foreach (var categoria in dados.GetProperty("categories").EnumerateArray())
            {
                var nome = RotulosAssistente.Categoria(categoria.GetProperty("category").GetString());
                var valor = categoria.GetProperty("amount").GetDecimal();
                var percentual = categoria.GetProperty("percentage").GetDecimal();
                Botao($"{nome}\n{valor.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {moeda} · {percentual:N2}%", () => Task.CompletedTask);
            }
            if (dados.GetProperty("categories").GetArrayLength() == 0)
                Texto("Nenhuma despesa encontrada neste recorte.");
        }
        catch (Exception ex) { Status.Text = Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para(ex); }
    }
}
