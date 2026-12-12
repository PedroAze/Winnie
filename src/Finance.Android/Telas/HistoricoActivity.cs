using Finance.Mobile.Core.Apresentacao;
using System.Globalization;
using Android.App;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.HistoricoActivity", Label = "Movimentações", Exported = false)]
public sealed class HistoricoActivity : TelaBase
{
    private readonly List<(string Id, string Nome)> _instituicoes = [];
    private readonly List<(string Id, string Nome)> _contas = [];
    private readonly List<string> _categorias = [];
    private EditText? _busca;
    private DateOnly? _dataInicialSelecionada, _dataFinalSelecionada;
    private TextView? _dataInicialExibida, _dataFinalExibida;
    private Spinner? _instituicao, _conta, _sentido, _revisao, _categoria;
    private int _pagina = 1;
    private int _inicioResultados;
    private bool _atualizarAoRetornar;

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        _ = Iniciar();
    }

    protected override void OnResume()
    {
        base.OnResume();
        if (_atualizarAoRetornar)
        {
            _atualizarAoRetornar = false;
            _ = Iniciar();
        }
    }

    private async Task Iniciar()
    {
        Montar("Movimentações", "Histórico importado. Não representa saldo oficial.", Finish);
        Status.Text = "Carregando filtros e histórico...";
        try { await CarregarOpcoes(); MontarFiltros(); await CarregarPagina(); }
        catch (FalhaApi ex) { Status.Text = Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = "Não foi possível carregar o histórico agora."; }
    }

    private async Task CarregarOpcoes()
    {
        _instituicoes.Clear(); _contas.Clear(); _categorias.Clear();
        var dados = (await AppServices.Api.Enviar(HttpMethod.Get, "open-finance/history/filter-options")).Dados;
        foreach (var item in dados.GetProperty("institutions").EnumerateArray()) _instituicoes.Add((item.GetProperty("id").GetString()!, item.GetProperty("name").GetString() ?? "Instituição"));
        foreach (var item in dados.GetProperty("accounts").EnumerateArray()) _contas.Add((item.GetProperty("id").GetString()!, item.GetProperty("name").GetString() ?? "Conta"));
        foreach (var item in dados.GetProperty("categories").EnumerateArray()) _categorias.Add(item.GetString()!);
    }

    private void MontarFiltros()
    {
        Botao("Análise de despesas por categoria", () => { Abrir<AnaliseCategoriasActivity>(); return Task.CompletedTask; }, EstiloBotao.Principal);
        _busca = Campo("Buscar descrição");
        _dataInicialExibida = Texto("Data inicial: últimos 30 dias");
        Botao("Escolher data inicial", () => EscolherData(true));
        _dataFinalExibida = Texto("Data final: hoje");
        Botao("Escolher data final", () => EscolherData(false));
        _instituicao = Selecao("Instituição", ["Todas", .. _instituicoes.Select(x => x.Nome)], 0);
        _conta = Selecao("Conta ou cartão", ["Todos", .. _contas.Select(x => x.Nome)], 0);
        _sentido = Selecao("Sentido", ["Entradas e saídas", "Somente entradas", "Somente saídas"], 0);
        _revisao = Selecao("Revisão", ["Todas", .. RotulosAssistente.Revisoes.Select(x => x.Rotulo)], 0);
        if (_categorias.Count > 0)
            _categoria = Selecao("Categoria", ["Todas", .. _categorias.Select(RotulosAssistente.Categoria)], 0);
        else
            Texto("Você ainda não possui movimentações classificadas.");
        Botao("Sugerir categorias automaticamente", SugerirCategorias);
        Botao("Identificar estabelecimentos por CNPJ", EnriquecerEstabelecimentos);
        Botao("Aplicar filtros", async () => { _pagina = 1; await CarregarPagina(); }, EstiloBotao.Principal);
        Botao("Limpar filtros", async () => { LimparFiltros(); _pagina = 1; await CarregarPagina(); });
        _inicioResultados = Conteudo.ChildCount;
    }

    private void LimparFiltros()
    {
        _busca!.Text = ""; _dataInicialSelecionada = _dataFinalSelecionada = null;
        _dataInicialExibida!.Text = "Data inicial: últimos 30 dias";
        _dataFinalExibida!.Text = "Data final: hoje";
        _instituicao!.SetSelection(0); _conta!.SetSelection(0); _sentido!.SetSelection(0); _revisao!.SetSelection(0); _categoria?.SetSelection(0);
    }

    private async Task SugerirCategorias()
    {
        try
        {
            Status.Text = "Classificando movimentações importadas...";
            var dados = (await AppServices.Api.Enviar(HttpMethod.Post, "open-finance/history/categories/suggest")).Dados;
            Status.Text = $"{dados.GetProperty("classified").GetInt32()} sugestão(ões) criada(s). Você pode revisar cada uma no detalhe.";
            await Iniciar();
        }
        catch (FalhaApi ex) { Status.Text = Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = "Não foi possível sugerir categorias agora."; }
    }

    private async Task EnriquecerEstabelecimentos()
    {
        try
        {
            Status.Text = "Consultando estabelecimentos com CNPJ válido...";
            var dados = (await AppServices.Api.Enviar(HttpMethod.Post, "open-finance/history/merchants/enrich")).Dados;
            Status.Text = $"{dados.GetProperty("enriched").GetInt32()} estabelecimento(s) identificado(s) em {dados.GetProperty("analyzed").GetInt32()} descrição(ões).";
        }
        catch (FalhaApi ex) { Status.Text = Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = "Não foi possível identificar estabelecimentos agora."; }
    }

    private async Task CarregarPagina()
    {
        try
        {
            RemoverResultados();
            var dados = (await AppServices.Api.Enviar(HttpMethod.Get, MontarUrl())).Dados;
            var filtros = dados.GetProperty("appliedFilters");
            Status.Text = $"{dados.GetProperty("total").GetInt32()} resultado(s) · página {dados.GetProperty("page").GetInt32()}\nPeríodo: {filtros.GetProperty("startDate").GetString()} a {filtros.GetProperty("endDate").GetString()}";
            var transacoes = dados.GetProperty("transactions").EnumerateArray().ToArray();
            if (transacoes.Length == 0) Texto("Nenhuma movimentação neste recorte. Ajuste ou limpe os filtros.");
            foreach (var t in transacoes)
            {
                var data = t.GetProperty("date").GetDateTimeOffset().ToLocalTime();
                var descricao = t.GetProperty("personalDescription").GetString() ?? t.GetProperty("description").GetString() ?? "Sem descrição";
                // valorEfetivo: compra no cartão aparece negativa, como saída (o banco manda positiva).
                var valor = t.GetProperty("signedAmount").GetDecimal(); var moeda = t.GetProperty("currency").GetString() ?? "BRL";
                var tipoInterna = t.GetProperty("internalMovementType").GetString();
                var conta = t.GetProperty("account").GetProperty("name").GetString() ?? "Conta";
                var instituicao = t.GetProperty("institution").GetProperty("name").GetString() ?? "Instituição";
                var marcaInterna = tipoInterna switch
                {
                    "investment" => "\n↔ Investimento (fora dos totais)",
                    "between_accounts" => "\n↔ Entre suas contas (fora dos totais)",
                    _ => ""
                };
                var botao = Botao($"{data:dd/MM/yyyy} · {descricao}\n{valor.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {moeda} · {conta} · {instituicao}{marcaInterna}", () =>
                {
                    AbrirDetalhe(t, data, descricao, valor, moeda, conta, instituicao);
                    return Task.CompletedTask;
                });
                botao.ContentDescription = "Abrir detalhe de " + descricao;
            }
            if (dados.GetProperty("hasPreviousPage").GetBoolean()) Botao("Página anterior", async () => { _pagina--; await CarregarPagina(); });
            if (dados.GetProperty("hasNextPage").GetBoolean()) Botao("Próxima página", async () => { _pagina++; await CarregarPagina(); });
        }
        catch (FalhaApi ex) { Status.Text = Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para(ex); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Status.Text = "Não foi possível consultar o histórico agora."; }
    }

    private void RemoverResultados() { while (Conteudo.ChildCount > _inicioResultados) Conteudo.RemoveViewAt(_inicioResultados); }

    private void AbrirDetalhe(System.Text.Json.JsonElement transacao, DateTimeOffset data, string descricao, decimal valor, string moeda, string conta, string instituicao)
    {
        var intent = new global::Android.Content.Intent().SetClassName("br.com.finance.assistente", "br.com.finance.assistente.DetalheMovimentacaoActivity");
        intent.PutExtra("id", transacao.GetProperty("id").GetString());
        intent.PutExtra("data", data.ToString("dd/MM/yyyy")); intent.PutExtra("descricao", transacao.GetProperty("description").GetString() ?? descricao);
        intent.PutExtra("descricaoPessoal", transacao.GetProperty("personalDescription").GetString());
        intent.PutExtra("valor", valor.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))); intent.PutExtra("moeda", moeda);
        intent.PutExtra("conta", conta); intent.PutExtra("instituicao", instituicao);
        intent.PutExtra("categoria", transacao.GetProperty("category").GetString());
        intent.PutExtra("revisao", transacao.GetProperty("review").GetString());
        intent.PutExtra("requerConciliacao", transacao.GetProperty("needsReconciliation").GetBoolean());
        intent.PutExtra("tipoMovimentacaoInterna", transacao.GetProperty("internalMovementType").GetString());
        _atualizarAoRetornar = true;
        StartActivity(intent);
    }

    private Task EscolherData(bool inicial)
    {
        var atual = inicial ? _dataInicialSelecionada : _dataFinalSelecionada;
        var referencia = atual ?? DateOnly.FromDateTime(DateTime.Today);
        new DatePickerDialog(this, (_, args) =>
        {
            var escolhida = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth);
            if (inicial)
            {
                _dataInicialSelecionada = escolhida;
                _dataInicialExibida!.Text = "Data inicial: " + escolhida.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            else
            {
                _dataFinalSelecionada = escolhida;
                _dataFinalExibida!.Text = "Data final: " + escolhida.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
        }, referencia.Year, referencia.Month - 1, referencia.Day).Show();
        return Task.CompletedTask;
    }

    private string MontarUrl()
    {
        var p = new List<string> { $"page={_pagina}" }; Adicionar("search", _busca?.Text);
        if (_dataInicialSelecionada.HasValue) Adicionar("startDate", _dataInicialSelecionada.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (_dataFinalSelecionada.HasValue) Adicionar("endDate", _dataFinalSelecionada.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (_instituicao!.SelectedItemPosition > 0) Adicionar("institutionId", _instituicoes[_instituicao.SelectedItemPosition - 1].Id);
        if (_conta!.SelectedItemPosition > 0) Adicionar("accountId", _contas[_conta.SelectedItemPosition - 1].Id);
        if (_sentido!.SelectedItemPosition == 1) Adicionar("direction", "inflow"); if (_sentido.SelectedItemPosition == 2) Adicionar("direction", "outflow");
        if (_revisao!.SelectedItemPosition > 0) Adicionar("review", RotulosAssistente.Revisoes[_revisao.SelectedItemPosition - 1].Codigo);
        if (_categoria?.SelectedItemPosition > 0) Adicionar("category", _categorias[_categoria.SelectedItemPosition - 1]);
        return "open-finance/history/transactions?" + string.Join("&", p);
        void Adicionar(string nome, string? valor) { if (!string.IsNullOrWhiteSpace(valor)) p.Add(nome + "=" + Uri.EscapeDataString(valor.Trim())); }
    }
}



