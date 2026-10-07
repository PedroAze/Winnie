using System.Globalization;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.OpenFinanceActivity", Label = "Open Finance", Exported = false)]
public sealed class OpenFinanceActivity : TelaBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        _ = CarregarConexoes();
    }

    private async Task CarregarConexoes()
    {
        Montar("Contas conectadas", "Instituições conectadas por Open Finance.",
            () => { Abrir<DashboardActivity>(); Finish(); });
        Botao("Atualizar conexões", CarregarConexoes, EstiloBotao.Principal);
        Botao("Voltar ao overview", () => { Abrir<DashboardActivity>(); Finish(); return Task.CompletedTask; });
        await CarregarConexoesDados();
    }

    private async Task CarregarConexoesDados()
    {
        try
        {
            var resposta = await AppServices.Api.Enviar(HttpMethod.Get, "open-finance/conexoes-salvas");
            var conexoes = resposta.Dados.EnumerateArray().ToArray();
            if (conexoes.Length == 0)
            {
                Texto("Nenhuma instituição conectada. Use “Conectar banco” no overview.");
                Status.Text = "Nenhuma conexão encontrada.";
                return;
            }

            var conexoesExibidas = conexoes
                .Select(conexao => new
                {
                    Conexao = conexao,
                    Instituicao = NomeInstituicao(conexao.GetProperty("instituicao").GetString())
                })
                .GroupBy(x => x.Instituicao == "Instituição bancária"
                    ? x.Conexao.GetProperty("id").GetString() ?? Guid.NewGuid().ToString()
                    : x.Instituicao, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToArray();

            Status.Text = $"{conexoesExibidas.Length} instituição(ões) conectada(s).";
            foreach (var item in conexoesExibidas)
            {
                var conexao = item.Conexao;
                var id = conexao.GetProperty("id").GetString();
                if (string.IsNullOrWhiteSpace(id))
                    continue;

                var instituicao = await ObterNomeInstituicao(id, item.Instituicao);
                var estado = conexao.GetProperty("estado").GetString() ?? "desconhecido";
                Botao($"{instituicao}\n{EstadoLegivel(estado)}", () => MostrarContas(id, instituicao));
            }
        }
        catch (FalhaApi ex)
        {
            Status.Text = ex.Message;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Status.Text = "Não foi possível consultar as conexões agora.";
        }
    }

    private async Task MostrarContas(string conexaoId, string instituicao)
    {
        Montar(instituicao, "Contas e cartões desta instituição.", Finish);
        Botao("Sincronizar contas", async () =>
        {
            await AppServices.Api.Enviar(
                HttpMethod.Post,
                $"open-finance/conexoes/{conexaoId}/contas/sincronizar",
                new { });
            await MostrarContas(conexaoId, instituicao);
        }, EstiloBotao.Principal);
        var resposta = await AppServices.Api.Enviar(
            HttpMethod.Get, $"open-finance/conexoes/{conexaoId}/contas");
        var contas = resposta.Dados.GetProperty("contas").EnumerateArray().ToArray();
        if (contas.Length == 0)
        {
            Texto("Nenhuma conta sincronizada. Toque em “Sincronizar contas”.");
            return;
        }

        Status.Text = $"{contas.Length} conta(s) encontrada(s).";
        foreach (var conta in contas)
        {
            var id = conta.GetProperty("id").GetString();
            if (string.IsNullOrWhiteSpace(id))
                continue;

            var nome = conta.GetProperty("nome").GetString() ?? "Conta";
            var saldo = conta.GetProperty("saldo").GetDecimal();
            var moeda = conta.GetProperty("moeda").GetString() ?? "BRL";
            Botao($"{nome}\n{saldo.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {moeda}",
                () => MostrarTransacoes(id, nome));
        }
    }

    private async Task MostrarTransacoes(string contaId, string nomeConta)
    {
        Montar(nomeConta, "Transações importadas em modo somente leitura.", Finish);
        Botao("Atualizar transações", async () =>
        {
            var resultado = await AppServices.Api.Enviar(
                HttpMethod.Post,
                $"open-finance/contas/{contaId}/transacoes/sincronizar",
                new { });
            Status.Text = $"Sincronização concluída. Novas: {resultado.Dados.GetProperty("importadas").GetInt32()}.";
            await CarregarTransacoes(contaId);
        }, EstiloBotao.Principal);
        await CarregarTransacoes(contaId);
    }

    private async Task CarregarTransacoes(string contaId)
    {
        var resposta = await AppServices.Api.Enviar(
            HttpMethod.Get, $"open-finance/contas/{contaId}/transacoes");
        var transacoes = resposta.Dados.GetProperty("transacoes").EnumerateArray().ToArray();
        if (transacoes.Length == 0)
        {
            Texto("Nenhuma transação importada.");
            return;
        }

        Status.Text = $"{transacoes.Length} transação(ões) importada(s).";
        foreach (var transacao in transacoes.Take(100))
        {
            var data = transacao.GetProperty("data").GetDateTimeOffset().ToLocalTime();
            var descricao = transacao.GetProperty("descricao").GetString() ?? "Sem descrição";
            var valor = transacao.GetProperty("valor").GetDecimal();
            var moeda = transacao.GetProperty("moeda").GetString() ?? "BRL";
            var revisao = transacao.GetProperty("revisao").GetString() ?? "pendente";
            Texto($"{data:dd/MM/yyyy} - {descricao}\n{valor.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {moeda} | Revisão: {revisao}");
        }
        if (transacoes.Length > 100)
            Texto("Exibindo as 100 transações mais recentes.");
    }

    private static string NomeInstituicao(string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome)
            || nome.Contains("pluggy", StringComparison.OrdinalIgnoreCase))
            return "Instituição bancária";
        return nome.Trim();
    }

    private static string EstadoLegivel(string estado) =>
        estado.Equals("UPDATED", StringComparison.OrdinalIgnoreCase) ? "Conectada e atualizada" :
        estado.Equals("LOGIN_ERROR", StringComparison.OrdinalIgnoreCase) ? "Precisa de atenção" :
        estado.Equals("CONNECTED", StringComparison.OrdinalIgnoreCase) ? "Conectada" :
        estado;

    private async Task<string> ObterNomeInstituicao(string conexaoId, string fallback)
    {
        if (fallback != "Instituição bancária")
            return fallback;

        try
        {
            var resposta = await AppServices.Api.Enviar(
                HttpMethod.Get, $"open-finance/conexoes/{conexaoId}/contas");
            var conta = resposta.Dados.GetProperty("contas").EnumerateArray().FirstOrDefault();
            if (conta.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                var nomeComercial = NomeInstituicao(conta.GetProperty("nomeComercial").GetString());
                if (nomeComercial != "Instituição bancária")
                    return nomeComercial;

                var nome = NomeInstituicao(conta.GetProperty("nome").GetString());
                if (nome != "Instituição bancária")
                    return nome;
            }
        }
        catch (Exception ex) when (ex is FalhaApi or HttpRequestException or TaskCanceledException)
        {
            Status.Text = "Instituição identificada parcialmente. Os dados das contas continuam disponíveis.";
        }

        return fallback;
    }

}
