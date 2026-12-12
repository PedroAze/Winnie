using System.Globalization;
using Android.App;
using Android.Graphics;
using Android.Views;
using Finance.Android.Preferencias;
using Finance.Mobile.Core.Apresentacao;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.DashboardActivity", Label = "Visão geral", Exported = false)]
public sealed class DashboardActivity : TelaBase
{
    private DashboardSnapshot? _snapshot;
    private DisplayPreferencesStore? _preferences;
    private readonly DashboardSyncService _syncService = new(AppServices.Api);
    private readonly List<FonteFluxo> _fontesFluxo = [];
    private Guid? _fonteFluxoSelecionada;
    private string _modoFluxo = "accounts"; // valores do parâmetro "source" da API
    private bool _sincronizando;
    private int _indiceDados;
    private bool _dashboardMontado;

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        _preferences = new DisplayPreferencesStore(this);
        _ = Carregar();
    }

    protected override void OnResume()
    {
        base.OnResume();
        if (Status is not null && _snapshot is null)
            _ = Carregar();
    }

    private async Task Carregar(bool sincronizar = false)
    {
        if (_sincronizando)
            return;
        _sincronizando = true;
        if (!_dashboardMontado)
        {
            MontarDashboard("Visão geral", "Acompanhe suas contas, cartões e movimentações em um só lugar.", AbrirMenu);
            var atualizar = BotaoDashboard("Atualizar dados", () => Carregar(sincronizar: true));
            var conectar = BotaoDashboard("Conectar banco", () => { Abrir<ConectarOpenFinanceActivity>(); return Task.CompletedTask; });
            var openFinance = BotaoDashboard("Contas", () => { Abrir<OpenFinanceActivity>(); return Task.CompletedTask; });
            var revisar = BotaoDashboard("Pendências", () => { Abrir<RevisaoActivity>(); return Task.CompletedTask; });
            var perfil = BotaoDashboard("Mais", () => { Abrir<PerfilActivity>(); return Task.CompletedTask; });
            var acoesRapidas = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            acoesRapidas.AddView(conectar, new LinearLayout.LayoutParams(0, Dp(44), 1) { RightMargin = Dp(4) });
            acoesRapidas.AddView(atualizar, new LinearLayout.LayoutParams(0, Dp(44), 1) { LeftMargin = Dp(4) });
            Conteudo.AddView(acoesRapidas, new LinearLayout.LayoutParams(-1, Dp(52)));
            var acoes = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            acoes.AddView(openFinance, new LinearLayout.LayoutParams(0, Dp(44), 1) { RightMargin = Dp(4) });
            acoes.AddView(revisar, new LinearLayout.LayoutParams(0, Dp(44), 1) { LeftMargin = Dp(4), RightMargin = Dp(4) });
            acoes.AddView(perfil, new LinearLayout.LayoutParams(0, Dp(44), 1) { LeftMargin = Dp(4) });
            Conteudo.AddView(acoes, new LinearLayout.LayoutParams(-1, Dp(52)));
            _indiceDados = Conteudo.ChildCount;
            _dashboardMontado = true;
        }
        Status.Text = sincronizar ? "Atualizando dados..." : "Carregando dados...";

        try
        {
            var sincronizacao = sincronizar
                ? await _syncService.SynchronizeAsync()
                : new DashboardSyncResult([]);
            var conexoes = await AppServices.Api.Enviar(HttpMethod.Get,
                sincronizar ? "open-finance/saved-connections" : "open-finance/local-connections");
            var contas = new List<AccountSummary>();
            _fontesFluxo.Clear();
            DateTimeOffset? atualizadaEm = null;
            var falhasSincronizacao = sincronizacao.Failures;
            foreach (var conexao in conexoes.Dados.EnumerateArray())
            {
                var conexaoId = conexao.GetProperty("id").GetString();
                if (string.IsNullOrWhiteSpace(conexaoId))
                    continue;

                var instituicao = NomeInstituicao(conexao.GetProperty("institution").GetString());
                RespostaApi respostaContas;
                try
                {
                    respostaContas = await AppServices.Api.Enviar(
                        HttpMethod.Get, $"open-finance/connections/{conexaoId}/accounts");
                }
                catch (FalhaApi)
                {
                    falhasSincronizacao++;
                    continue;
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
                {
                    falhasSincronizacao++;
                    continue;
                }

                foreach (var conta in respostaContas.Dados.GetProperty("accounts").EnumerateArray())
                {
                    var updated = conta.GetProperty("updatedAt").GetDateTimeOffset();
                    atualizadaEm = !atualizadaEm.HasValue || updated > atualizadaEm
                        ? updated
                        : atualizadaEm;
                    var nomeConta = conta.GetProperty("name").GetString() ?? "Conta";
                    var tipoConta = conta.GetProperty("type").GetString() ?? "UNKNOWN";
                    var instituicaoExibida = instituicao == "Instituição bancária"
                        ? NomeInstituicao(conta.GetProperty("marketingName").GetString()) is var marketing
                            && marketing != "Instituição bancária"
                                ? marketing
                                : nomeConta
                        : instituicao;
                    contas.Add(new AccountSummary(
                        instituicaoExibida,
                        tipoConta,
                        nomeConta,
                        conta.GetProperty("number").GetString() ?? "",
                        conta.GetProperty("balance").GetDecimal(),
                        conta.GetProperty("currency").GetString() ?? "BRL",
                        updated));
                    if (Guid.TryParse(conta.GetProperty("id").GetString(), out var contaId))
                        _fontesFluxo.Add(new FonteFluxo(contaId, instituicaoExibida, nomeConta, tipoConta));
                }
            }

            contas = contas
                .GroupBy(x => $"{x.Institution}|{x.Name}|{x.MaskedNumber}|{x.Currency}", StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();
            _snapshot = DashboardAggregator.Create(
                contas,
                0,
                contas.Count == 0
                    ? SyncState.Empty
                    : falhasSincronizacao == 0 ? SyncState.Available : SyncState.Partial,
                atualizadaEm,
                sincronizar && falhasSincronizacao == 0 && sincronizacao.Failures == 0
                    ? $"Sincronização concluída. {sincronizacao.NewTransactions} nova(s) transação(ões)."
                    : sincronizar
                        ? $"{falhasSincronizacao} operação(ões) não puderam ser atualizadas."
                        : "Dados locais carregados. Toque em Atualizar dados para consultar os bancos.");
            if (_fonteFluxoSelecionada.HasValue && !_fontesFluxo.Any(x => x.Id == _fonteFluxoSelecionada))
                _fonteFluxoSelecionada = null;
            var fluxoMensal = await CarregarFluxoMensal(_fonteFluxoSelecionada, _modoFluxo);
            Renderizar(_snapshot, fluxoMensal);
        }
        catch (FalhaApi ex)
        {
            Status.Text = MensagemDeFalha.Para(ex);
            if (_snapshot is not null)
                Renderizar(_snapshot with { State = SyncState.Stale, Warning = ex.Message });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Status.Text = MensagemDeFalha.Para(ex) + " Os dados anteriores continuam dispon�veis.";
            if (_snapshot is not null)
                Renderizar(_snapshot with { State = SyncState.Stale, Warning = "Dados desatualizados." });
        }
        finally
        {
            _sincronizando = false;
        }
    }

    private void Renderizar(DashboardSnapshot snapshot, IReadOnlyList<FluxoMensal>? fluxoMensal = null)
    {
        while (Conteudo.ChildCount > _indiceDados)
            Conteudo.RemoveViewAt(_indiceDados);

        var resumo = CartaoDashboard("Patrimônio disponível", "Dados importados · não representam saldo oficial.", Color.Rgb(105, 125, 255));
        resumo.SetPadding(Dp(20), Dp(18), Dp(20), Dp(18));
        foreach (var total in snapshot.Totals)
            ValorDashboard(resumo, FormatarValor(total.Total, total.Currency), Color.White);
        resumo.AddView(TextoDashboard(
            snapshot.State switch
            {
                SyncState.Empty => "Conecte um banco para começar",
                SyncState.Stale => "Dados desatualizados",
                SyncState.Partial => "Atualização parcial",
                _ => "Tudo atualizado"
            }, 13, Color.Rgb(177, 184, 205)));

        var resumoItens = CartaoDashboard("Visão rápida", "O que está acontecendo agora", Color.Rgb(105, 125, 255));
        var indicadores = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        AdicionarIndicador(indicadores, "CONTAS", snapshot.Accounts.Count.ToString(), Color.Rgb(91, 220, 157));
        AdicionarIndicador(indicadores, "CARTÕES", snapshot.Cards.Count.ToString(), Color.Rgb(255, 130, 143));
        AdicionarIndicador(indicadores, "PENDÊNCIAS", snapshot.Pending.Total.ToString(), Color.Rgb(255, 192, 91));
        resumoItens.AddView(indicadores);

        RenderizarValores("Contas bancárias", snapshot.Accounts, Color.Rgb(91, 220, 157));
        RenderizarValores("Cartões de crédito", snapshot.Cards, Color.Rgb(255, 130, 143));

        var totais = CartaoDashboard("Totais por moeda", "Mantidos separados pela moeda de origem.", Color.Rgb(91, 220, 157));
        foreach (var total in snapshot.Totals)
            AdicionarLinha(totais, total.Currency, FormatarValor(total.Total, total.Currency), Color.Rgb(91, 220, 157));

        var pendencias = CartaoDashboard("Pendências", "Itens que precisam da sua atenção.", Color.Rgb(255, 192, 91));
        AdicionarLinha(pendencias, snapshot.Pending.Total == 0 ? "Tudo em dia" : snapshot.Pending.Label,
            snapshot.Pending.Total == 0 ? "✓" : snapshot.Pending.Total.ToString(), Color.Rgb(255, 192, 91));
        if (snapshot.UpdatedAt.HasValue)
            pendencias.AddView(TextoDashboard($"Atualizado em {snapshot.UpdatedAt.Value.ToLocalTime():dd/MM/yyyy HH:mm}", 12, Color.Rgb(145, 145, 154)));
        if (!string.IsNullOrWhiteSpace(snapshot.Warning))
            Status.Text = snapshot.Warning;
        RenderizarFluxoMensal(fluxoMensal ?? []);
    }

    private async Task<IReadOnlyList<FluxoMensal>> CarregarFluxoMensal(Guid? contaId, string modo)
    {
        try
        {
            var rota = "open-finance/history/monthly-summary?source=" + modo;
            if (contaId.HasValue)
                rota += "&accountId=" + contaId.Value;
            var dados = (await AppServices.Api.Enviar(HttpMethod.Get, rota)).Dados;
            var moeda = dados.GetProperty("currency").GetString() ?? "BRL";
            return dados.GetProperty("summary").EnumerateArray().Select(item => new FluxoMensal(
                item.GetProperty("month").GetString() ?? "",
                item.GetProperty("inflows").GetDecimal(),
                item.GetProperty("outflows").GetDecimal(),
                moeda)).ToArray();
        }
        catch (Exception ex) when (ex is FalhaApi or HttpRequestException or TaskCanceledException)
        {
            return [];
        }
    }

    private void RenderizarFluxoMensal(IReadOnlyList<FluxoMensal> fluxo)
    {
        var fonte = _fonteFluxoSelecionada.HasValue
            ? _fontesFluxo.FirstOrDefault(x => x.Id == _fonteFluxoSelecionada.Value)
            : null;
        var resumoCartao = fonte?.EhCartao ?? (! _fonteFluxoSelecionada.HasValue && _modoFluxo == "cards");
        var descricaoFonte = fonte is not null
            ? $"Fonte: {fonte.NomeExibicao}. Transferências internas não entram no total."
            : resumoCartao
                ? "Gastos no cartão. Compras e cobranças ficam separadas do fluxo da conta."
                : "Fluxo de caixa das contas bancárias. Cartões de crédito não entram aqui.";
        var card = CartaoDashboard("Fluxo mensal", fluxo.Count == 0
            ? "Ainda não há movimentações importadas para o gráfico."
            : descricaoFonte, Color.Rgb(124, 92, 255));
        var selecionarFonte = new Button(this) { Text = "Alterar fonte do gráfico", TextSize = 13 };
        selecionarFonte.SetAllCaps(false);
        selecionarFonte.SetTextColor(Color.Rgb(215, 215, 222));
        selecionarFonte.Background = Fundo(Color.Rgb(31, 41, 67), Color.Rgb(56, 69, 104));
        selecionarFonte.Click += (_, _) => AbrirSeletorDeFonte();
        card.AddView(selecionarFonte, new LinearLayout.LayoutParams(-1, Dp(42)) { TopMargin = Dp(8), BottomMargin = Dp(8) });
        if (fluxo.Count == 0) return;

        var maiorValor = fluxo.Max(x => Math.Max(x.Entradas, x.Saidas));
        foreach (var item in fluxo)
        {
            var mes = DateTime.ParseExact(item.Mes + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture)
                .ToString("MMM", CultureInfo.GetCultureInfo("pt-BR"));
            AdicionarLinha(card, mes, FormatarValor(item.Resultado, item.Moeda),
                item.Resultado >= 0m ? Color.Rgb(67, 213, 159) : Color.Rgb(255, 130, 143));
            AdicionarFluxo(card, resumoCartao ? "Créditos e estornos" : "Entradas", item.Entradas, maiorValor, Color.Rgb(67, 213, 159), item.Moeda);
            AdicionarFluxo(card, resumoCartao ? "Compras e cobranças" : "Saídas", item.Saidas, maiorValor, Color.Rgb(255, 130, 143), item.Moeda);
        }
        card.AddView(TextoDashboard("Verde: entradas · Rosa: saídas", 12, Color.Rgb(174, 185, 214)));
    }

    private void AbrirSeletorDeFonte()
    {
        var fontes = _fontesFluxo.OrderByDescending(x => x.EhContaBancaria).ThenBy(x => x.NomeExibicao).ToArray();
        var opcoes = new[] { "Fluxo de caixa (todas as contas bancárias)", "Gastos no cartão (todos os cartões)" }
            .Concat(fontes.Select(x => x.NomeExibicao)).ToArray();
        var fonteSelecionada = _fonteFluxoSelecionada;
        var selecionado = fonteSelecionada.HasValue
            ? Array.FindIndex(fontes, x => x.Id == fonteSelecionada.Value) + 2
            : _modoFluxo == "cards" ? 1 : 0;
        var builder = new AlertDialog.Builder(this)!;
        AlertDialog? dialog = null;
        builder.SetTitle("Fonte do fluxo mensal")!
            .SetSingleChoiceItems(opcoes, Math.Max(0, selecionado), (_, args) =>
            {
                _fonteFluxoSelecionada = args.Which < 2 ? null : fontes[args.Which - 2].Id;
                _modoFluxo = args.Which == 1 ? "cards" : "accounts";
                dialog?.Dismiss();
                _ = AtualizarFluxoMensal();
            })!
            .SetNegativeButton("Cancelar", (_, _) => { });
        dialog = builder.Create()!;
        dialog.Show();
    }

    private async Task AtualizarFluxoMensal()
    {
        if (_snapshot is null) return;
        Status.Text = "Atualizando gráfico...";
        var fluxo = await CarregarFluxoMensal(_fonteFluxoSelecionada, _modoFluxo);
        Renderizar(_snapshot, fluxo);
    }

    private void AdicionarFluxo(LinearLayout card, string rotulo, decimal valor, decimal maiorValor, Color cor, string moeda)
    {
        var cabecalho = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        cabecalho.AddView(TextoDashboard(rotulo, 12, Color.Rgb(174, 185, 214)), new LinearLayout.LayoutParams(0, -2, 1));
        cabecalho.AddView(TextoDashboard(FormatarValor(valor, moeda), 12, cor));
        card.AddView(cabecalho);
        var linha = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        linha.SetPadding(0, Dp(2), 0, Dp(2));
        var proporcao = maiorValor == 0m ? 0f : Math.Max(0.03f, (float)(valor / maiorValor));
        var preenchimento = new View(this);
        preenchimento.Background = Fundo(cor, cor);
        linha.AddView(preenchimento, new LinearLayout.LayoutParams(0, Dp(7), proporcao));
        linha.AddView(new View(this), new LinearLayout.LayoutParams(0, Dp(7), Math.Max(0.01f, 1f - proporcao)));
        card.AddView(linha);
    }

    private void AdicionarIndicador(LinearLayout container, string rotulo, string valor, Color cor)
    {
        var bloco = new LinearLayout(this) { Orientation = Orientation.Vertical };
        bloco.SetPadding(0, Dp(4), Dp(10), Dp(4));
        bloco.AddView(TextoDashboard(rotulo, 10, Color.Rgb(145, 145, 154)));
        ValorDashboard(bloco, valor, cor);
        container.AddView(bloco, new LinearLayout.LayoutParams(0, -2, 1));
    }

    private void AdicionarLinha(LinearLayout card, string titulo, string valor, Color cor)
    {
        var linha = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        linha.SetGravity(GravityFlags.CenterVertical);
        linha.SetPadding(0, Dp(5), 0, Dp(5));
        linha.AddView(TextoDashboard(titulo, 14, Color.Rgb(215, 215, 222)),
            new LinearLayout.LayoutParams(0, -2, 1));
        var valorView = TextoDashboard(valor, 16, cor);
        valorView.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        linha.AddView(valorView);
        card.AddView(linha);
    }

    private string FormatarValor(decimal valor, string moeda) =>
        _preferences?.OcultarValores == true
            ? "••••"
            : $"{valor.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {moeda}";

    private static string NomeInstituicao(string? nome) =>
        string.IsNullOrWhiteSpace(nome) || nome.Contains("pluggy", StringComparison.OrdinalIgnoreCase)
            ? "Instituição bancária"
            : nome.Trim();

    private void RenderizarValores(string titulo, IReadOnlyList<AccountSummary> contas, Color cor)
    {
        var card = CartaoDashboard(titulo, contas.Count == 0 ? "Nenhum item sincronizado." : $"{contas.Count} item(ns)", cor);
        foreach (var conta in contas.Take(10))
        {
            var nome = $"{conta.Institution} · {conta.Name}\n{DashboardAggregator.Mask(conta.MaskedNumber)}";
            AdicionarLinha(card, nome, FormatarValor(conta.Balance, conta.Currency), cor);
        }

        if (contas.Count > 10)
            card.AddView(TextoDashboard("Exibindo os 10 itens mais relevantes.", 12, Color.Rgb(145, 145, 154)));
    }

    private Button BotaoDashboard(string texto, Func<Task> acao)
    {
        var botao = new Button(this) { Text = texto, TextSize = 12 };
        botao.SetAllCaps(false);
        botao.SetTextColor(Color.Rgb(215, 215, 222));
        botao.SetMinHeight(Dp(42));
        botao.Background = new global::Android.Graphics.Drawables.RippleDrawable(
            global::Android.Content.Res.ColorStateList.ValueOf(Color.Argb(96, 124, 92, 255)),
            Fundo(Color.Rgb(22, 29, 48), Color.Rgb(56, 69, 104)), null);
        botao.Click += async (_, _) => { botao.PerformHapticFeedback(FeedbackConstants.KeyboardTap); await acao(); };
        return botao;
    }

    private void AbrirMenu()
    {
        var builder = new AlertDialog.Builder(this);
        builder.SetTitle("Menu");
        builder.SetItems(new[] { "Contas", "Movimentações", "Organização", "Perfil e preferências", "Sair" }, (_, args) =>
        {
            switch (args?.Which ?? -1)
            {
                case 0: AbrirSubmenu("Contas", ["Conectar banco", "Contas conectadas"],
                    [() => Abrir<ConectarOpenFinanceActivity>(), () => Abrir<OpenFinanceActivity>()]); break;
                case 1: AbrirSubmenu("Movimentações", ["Histórico", "Análise por categoria", "Pendências"],
                    [() => Abrir<HistoricoActivity>(), () => Abrir<AnaliseCategoriasActivity>(), () => Abrir<RevisaoActivity>()]); break;
                case 2: AbrirSubmenu("Organização", ["Regras de categoria", "Capturar notificações bancárias"],
                    [() => Abrir<RegrasCategoriaActivity>(), () => Abrir<OrigensActivity>()]); break;
                case 3: AbrirSubmenu("Perfil e preferências", ["Meu perfil", "Preferências"],
                    [() => Abrir<PerfilActivity>(), () => Abrir<PreferenciasActivity>()]); break;
                case 4: Sair(); break;
            }
        });
        builder.SetNegativeButton("Fechar", (_, _) => { });
        builder.Show();
    }

    private void AbrirSubmenu(string titulo, string[] opcoes, Action[] acoes)
    {
        // Sem encadear: os bindings Android devolvem Builder? em cada Set*.
        var builder = new AlertDialog.Builder(this);
        builder.SetTitle(titulo);
        builder.SetItems(opcoes, (_, args) =>
        {
            var indice = args?.Which ?? -1;
            if (indice >= 0 && indice < acoes.Length) acoes[indice]();
        });
        builder.SetNegativeButton("Voltar", (_, _) => AbrirMenu());
        builder.Show();
    }

    private void Sair()
    {
        Captura.EstadoCaptura.Pausar();
        _preferences?.Limpar();
        var revogacao = AppServices.Api.Sair();
        Acesso();
        _ = revogacao;
    }

    private sealed record FluxoMensal(string Mes, decimal Entradas, decimal Saidas, string Moeda)
    {
        public decimal Resultado => Entradas - Saidas;
    }

    private sealed record FonteFluxo(Guid Id, string Instituicao, string Nome, string Tipo)
    {
        public bool EhContaBancaria => string.Equals(Tipo, "BANK", StringComparison.OrdinalIgnoreCase);
        public bool EhCartao => string.Equals(Tipo, "CREDIT", StringComparison.OrdinalIgnoreCase);
        public string NomeExibicao => $"{Instituicao} · {Nome}";
    }
}
