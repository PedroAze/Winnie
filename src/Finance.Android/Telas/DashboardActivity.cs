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
        if (Status is not null)
            _ = Carregar();
    }

    private async Task Carregar()
    {
        if (!_dashboardMontado)
        {
            MontarDashboard("Overview", "Visão geral dos seus dados financeiros.", AbrirMenu);
            var atualizar = BotaoDashboard("Atualizar dados", Carregar);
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

        try
        {
            var conexoes = await AppServices.Api.Enviar(HttpMethod.Get, "open-finance/conexoes-salvas");
            var contas = new List<AccountSummary>();
            DateTimeOffset? atualizadaEm = null;
            var falhasSincronizacao = 0;
            foreach (var conexao in conexoes.Dados.EnumerateArray())
            {
                var conexaoId = conexao.GetProperty("id").GetString();
                if (string.IsNullOrWhiteSpace(conexaoId))
                    continue;

                var instituicao = NomeInstituicao(conexao.GetProperty("instituicao").GetString());
                try
                {
                    await AppServices.Api.Enviar(
                        HttpMethod.Post,
                        $"open-finance/conexoes/{conexaoId}/contas/sincronizar",
                        new { });
                }
                catch (FalhaApi)
                {
                    falhasSincronizacao++;
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
                {
                    falhasSincronizacao++;
                }

                RespostaApi respostaContas;
                try
                {
                    respostaContas = await AppServices.Api.Enviar(
                        HttpMethod.Get, $"open-finance/conexoes/{conexaoId}/contas");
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

                foreach (var conta in respostaContas.Dados.GetProperty("contas").EnumerateArray())
                {
                    var updated = conta.GetProperty("atualizadaEm").GetDateTimeOffset();
                    atualizadaEm = !atualizadaEm.HasValue || updated > atualizadaEm
                        ? updated
                        : atualizadaEm;
                    var nomeConta = conta.GetProperty("nome").GetString() ?? "Conta";
                    var instituicaoExibida = instituicao == "Instituição bancária"
                        ? NomeInstituicao(conta.GetProperty("nomeComercial").GetString()) is var marketing
                            && marketing != "Instituição bancária"
                                ? marketing
                                : nomeConta
                        : instituicao;
                    contas.Add(new AccountSummary(
                        instituicaoExibida,
                        conta.GetProperty("tipo").GetString() ?? "UNKNOWN",
                        nomeConta,
                        conta.GetProperty("numero").GetString() ?? "",
                        conta.GetProperty("saldo").GetDecimal(),
                        conta.GetProperty("moeda").GetString() ?? "BRL",
                        updated));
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
                falhasSincronizacao == 0
                    ? null
                    : $"{falhasSincronizacao} conexão(ões) não puderam ser atualizadas.");
            Renderizar(_snapshot);
        }
        catch (FalhaApi ex)
        {
            Status.Text = ex.Message;
            if (_snapshot is not null)
                Renderizar(_snapshot with { State = SyncState.Stale, Warning = ex.Message });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Status.Text = "Não foi possível atualizar agora. Os dados anteriores continuam disponíveis.";
            if (_snapshot is not null)
                Renderizar(_snapshot with { State = SyncState.Stale, Warning = "Dados desatualizados." });
        }
    }

    private void Renderizar(DashboardSnapshot snapshot)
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
        AdicionarNavegacaoInferior();
    }

    private void AdicionarNavegacaoInferior()
    {
        var navegacao = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        navegacao.SetPadding(0, Dp(12), 0, 0);
        AdicionarDestino(navegacao, "Início", () => { });
        AdicionarDestino(navegacao, "Contas", () => Abrir<OpenFinanceActivity>());
        AdicionarDestino(navegacao, "Revisar", () => Abrir<RevisaoActivity>());
        AdicionarDestino(navegacao, "Mais", () => Abrir<PerfilActivity>());
        Conteudo.AddView(navegacao, new LinearLayout.LayoutParams(-1, Dp(64)));
    }

    private void AdicionarDestino(LinearLayout navegacao, string texto, Action acao)
    {
        var destino = new Button(this) { Text = texto, TextSize = 11, ContentDescription = texto };
        destino.SetAllCaps(false);
        destino.SetTextColor(Color.Rgb(185, 190, 207));
        destino.SetMinHeight(Dp(52));
        destino.Background = Fundo(Color.Rgb(18, 18, 22), Color.Rgb(44, 44, 52));
        destino.Click += (_, _) => acao();
        navegacao.AddView(destino, new LinearLayout.LayoutParams(0, Dp(52), 1) { LeftMargin = Dp(3), RightMargin = Dp(3) });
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
        botao.Background = Fundo(Color.Rgb(25, 25, 29), Color.Rgb(55, 55, 62));
        botao.Click += async (_, _) => await acao();
        return botao;
    }

    private void AbrirMenu()
    {
        var builder = new AlertDialog.Builder(this);
        builder.SetTitle("Menu");
        builder.SetItems(new[] { "Overview", "Contas e transações", "Pendências", "Preferências", "Meu perfil", "Sair" }, (_, args) =>
        {
            switch (args?.Which ?? -1)
            {
                case 1: Abrir<OpenFinanceActivity>(); break;
                case 2: Abrir<RevisaoActivity>(); break;
                case 3: Abrir<PreferenciasActivity>(); break;
                case 4: Abrir<PerfilActivity>(); break;
                case 5: Sair(); break;
            }
        });
        builder.SetNegativeButton("Fechar", (_, _) => { });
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
}
