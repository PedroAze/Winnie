using Finance.Mobile.Core.Apresentacao;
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
            var resposta = await AppServices.Api.Enviar(HttpMethod.Get, "open-finance/saved-connections");
            var conexoes = resposta.Dados.EnumerateArray().ToArray();
            if (conexoes.Length == 0)
            {
                Texto("Nenhuma instituição conectada. Use “Conectar banco” no overview.");
                Status.Text = "Nenhuma conexão encontrada.";
                return;
            }

            Status.Text = $"{conexoes.Length} conexão(ões) cadastrada(s).";
            foreach (var conexao in conexoes)
            {
                var id = conexao.GetProperty("id").GetString();
                if (string.IsNullOrWhiteSpace(id))
                    continue;

                var instituicao = await ObterNomeInstituicao(id,
                    NomeInstituicao(conexao.GetProperty("institution").GetString()));
                var estado = conexao.GetProperty("status").GetString() ?? "unknown";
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
                $"open-finance/connections/{conexaoId}/accounts/sync",
                new { });
            await MostrarContas(conexaoId, instituicao);
        }, EstiloBotao.Principal);
        Botao("Remover esta conexão", () => ConfirmarRemocao(conexaoId, instituicao), EstiloBotao.Destrutivo);
        var resposta = await AppServices.Api.Enviar(
            HttpMethod.Get, $"open-finance/connections/{conexaoId}/accounts");
        var contas = resposta.Dados.GetProperty("accounts").EnumerateArray().ToArray();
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

            var nome = conta.GetProperty("name").GetString() ?? "Conta";
            var saldo = conta.GetProperty("balance").GetDecimal();
            var moeda = conta.GetProperty("currency").GetString() ?? "BRL";
            Botao($"{nome}\n{saldo.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {moeda}",
                () => MostrarTransacoes(id, nome));
        }
    }

    private Task ConfirmarRemocao(string conexaoId, string instituicao)
    {
        var builder = new AlertDialog.Builder(this)!;
        builder.SetTitle("Remover conexão?")!
            .SetMessage($"A conexão com {instituicao}, suas contas e transações importadas serão removidas apenas do Winnie. A autorização no banco não será revogada automaticamente.")!
            .SetNegativeButton("Cancelar", (_, _) => { })!
            .SetPositiveButton("Remover", async (_, _) => await RemoverConexao(conexaoId));
        builder.Show();
        return Task.CompletedTask;
    }

    private async Task RemoverConexao(string conexaoId)
    {
        await AppServices.Api.Enviar(HttpMethod.Delete, $"open-finance/connections/{conexaoId}");
        await CarregarConexoes();
        Status.Text = "Conexão removida do Winnie.";
    }

    // Cada troca de página (ou atualização) remonta a tela inteira, para a lista não acumular.
    private async Task MostrarTransacoes(string contaId, string nomeConta, int pagina = 1, string? aviso = null)
    {
        Montar(nomeConta, "Transações importadas em modo somente leitura.", Finish);
        Botao("Atualizar transações", async () =>
        {
            var resultado = await AppServices.Api.Enviar(
                HttpMethod.Post,
                $"open-finance/accounts/{contaId}/transactions/sync",
                new { });
            var novas = resultado.Dados.GetProperty("imported").GetInt32();
            await MostrarTransacoes(contaId, nomeConta, 1, $"Sincronização concluída. Novas: {novas}.");
        }, EstiloBotao.Principal);
        await CarregarTransacoes(contaId, nomeConta, pagina, aviso);
    }

    private async Task CarregarTransacoes(string contaId, string nomeConta, int pagina, string? aviso)
    {
        var resposta = await AppServices.Api.Enviar(
            HttpMethod.Get, $"open-finance/accounts/{contaId}/transactions?page={pagina}");
        var dados = resposta.Dados;
        var transacoes = dados.GetProperty("transactions").EnumerateArray().ToArray();
        if (transacoes.Length == 0)
        {
            Status.Text = aviso ?? "";
            Texto("Nenhuma transação importada.");
            return;
        }

        var resumo = $"{dados.GetProperty("total").GetInt32()} transação(ões) importada(s) · página {pagina}";
        Status.Text = aviso is null ? resumo : $"{aviso}\n{resumo}";
        foreach (var transacao in transacoes)
        {
            var data = transacao.GetProperty("date").GetDateTimeOffset().ToLocalTime();
            var descricao = transacao.GetProperty("description").GetString() ?? "Sem descrição";
            var valor = transacao.GetProperty("amount").GetDecimal();
            var moeda = transacao.GetProperty("currency").GetString() ?? "BRL";
            var revisao = RotulosAssistente.Revisao(transacao.GetProperty("review").GetString() ?? "pending");
            Texto($"{data:dd/MM/yyyy} - {descricao}\n{valor.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))} {moeda} | Revisão: {revisao}");
        }
        if (dados.GetProperty("hasPreviousPage").GetBoolean())
            Botao("Página anterior", () => MostrarTransacoes(contaId, nomeConta, pagina - 1));
        if (dados.GetProperty("hasNextPage").GetBoolean())
            Botao("Próxima página", () => MostrarTransacoes(contaId, nomeConta, pagina + 1));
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
        RotulosAssistente.Texto(estado);

    private async Task<string> ObterNomeInstituicao(string conexaoId, string fallback)
    {
        if (fallback != "Instituição bancária")
            return fallback;

        try
        {
            var resposta = await AppServices.Api.Enviar(
                HttpMethod.Get, $"open-finance/connections/{conexaoId}/accounts");
            var conta = resposta.Dados.GetProperty("accounts").EnumerateArray().FirstOrDefault();
            if (conta.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                var nomeComercial = NomeInstituicao(conta.GetProperty("marketingName").GetString());
                if (nomeComercial != "Instituição bancária")
                    return nomeComercial;

                var nome = NomeInstituicao(conta.GetProperty("name").GetString());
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
