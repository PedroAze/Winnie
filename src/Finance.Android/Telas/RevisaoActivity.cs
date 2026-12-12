using System.Text.Json;
using System.Globalization;
using Finance.Mobile.Core.Apresentacao;
namespace Finance.Android.Telas;
[Activity(Name = "br.com.finance.assistente.RevisaoActivity", Label = "Revisar registros", Exported = false)]
public sealed class RevisaoActivity : TelaBase
{
    private int pagina = 1;
    protected override void OnCreate(global::Android.OS.Bundle? state) { base.OnCreate(state); Lista(); }
    private void Lista()
    {
        Montar("Pendencias", "Confira as notificacoes antes de confirmar. Elas ainda nao entram nos totais.");
        Botao("Carregar pendencias", Carregar);
        Botao("Voltar ao perfil", () => { Finish(); return Task.CompletedTask; });
    }
    private async Task Carregar()
    {
        var r = await AppServices.Api.Enviar(HttpMethod.Get, "pending-reviews?page=" + pagina);
        var itens = r.Dados.GetProperty("items").EnumerateArray().ToArray();
        Lista(); Status.Text = itens.Length == 0 ? "Nenhuma pendencia nesta pagina." : "Selecione uma notificacao.";
        foreach (var item in itens)
        {
            var id = item.GetProperty("id").GetString()!;
            Botao(item.GetProperty("bank").GetString() + " - " + item.GetProperty("localReceivedDate").GetString(), () => Detalhe(id, false));
        }
        if (r.Dados.GetProperty("nextPage").ValueKind == JsonValueKind.Number)
            Botao("Proxima pagina", async () => { pagina++; await Carregar(); });
        if (pagina > 1) Botao("Pagina anterior", async () => { pagina--; await Carregar(); });
    }
    private async Task Detalhe(string id, bool confirmado)
    {
        var rota = (confirmado ? "transactions/" : "pending-reviews/") + id;
        var response = await AppServices.Api.Enviar(HttpMethod.Get, rota);
        var d = response.Dados;
        Montar(confirmado ? "Movimentacao" : "Revisar notificacao", "Confira os dados. Informe o valor em reais, como 32,50, sem separador de milhar.");
        if (!confirmado) { Texto(d.GetProperty("text").GetString() ?? "Sem texto disponivel."); Texto(RotulosAssistente.Texto(d.GetProperty("reason").GetString() ?? "Revisao necessaria.")); }
        else Texto("Confirmacao: " + RotulosAssistente.Texto(d.GetProperty("confirmation").GetString()) + " | Data: " + RotulosAssistente.Texto(d.GetProperty("dateSource").GetString()));
        Secao("Dados da movimentação");
        var valor = Campo("Valor em reais (ex.: 32,50)");
        // Posição 0 é "Selecione"; a 1 e a 2 são os sentidos, na ordem de RotulosAssistente.Sentidos.
        var sentidos = RotulosAssistente.Sentidos;
        var tipoAtual = confirmado ? d.GetProperty("type").GetString() : null;
        var indiceTipo = sentidos.ToList().FindIndex(x => x.Codigo == tipoAtual) + 1;
        var tipo = Selecao("Tipo", ["Selecione entrada ou saída", .. sentidos.Select(x => x.Rotulo)], indiceTipo);
        var categorias = RotulosAssistente.CategoriasPessoais;
        var categoriaAtual = confirmado ? d.GetProperty("category").GetString() : null;
        var categoria = Selecao("Categoria", categorias.Select(x => x.Rotulo).ToArray(), RotulosAssistente.Indice(categorias, categoriaAtual));
        var dataAtual = DateOnly.ParseExact(d.GetProperty(confirmado ? "date" : "localReceivedDate").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var dataExibida = Texto("Data: " + dataAtual.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
        Botao("Escolher data", () =>
        {
            new DatePickerDialog(this, (_, args) =>
            {
                dataAtual = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth);
                dataExibida.Text = "Data: " + dataAtual.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }, dataAtual.Year, dataAtual.Month - 1, dataAtual.Day).Show();
            Status.Text = "Confira a data da movimentação no calendário.";
            return Task.CompletedTask;
        });
        var fonte = Campo("Fonte (opcional)"); var descricao = Campo("Descricao (opcional)");
        if (confirmado)
        {
            valor.Text = d.GetProperty("amount").GetString()!.Replace('.', ',');
            fonte.Text = d.GetProperty("source").GetString(); descricao.Text = d.GetProperty("description").GetString();
        }
        Botao(confirmado ? "Salvar correcao" : "Confirmar movimentacao", async () =>
        {
            valor.Error = null;
            if (!ValorDigitado.TentarConverter(valor.Text, out var valorContrato))
            {
                valor.Error = "Informe um valor positivo, como 32,50, com no máximo duas casas e sem milhar.";
                valor.RequestFocus(); Status.Text = valor.Error; return;
            }
            if (tipo.SelectedItemPosition <= 0)
            {
                Status.Text = "Escolha se é uma entrada ou uma saída.";
                tipo.RequestFocus(); return;
            }
            var body = new { amount = valorContrato, currency = "BRL", type = sentidos[tipo.SelectedItemPosition - 1].Codigo,
                date = dataAtual.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), category = categorias[categoria.SelectedItemPosition].Codigo,
                source = string.IsNullOrWhiteSpace(fonte.Text) ? null : fonte.Text, description = descricao.Text };
            var saved = await AppServices.Api.Enviar(confirmado ? HttpMethod.Put : HttpMethod.Post, confirmado ? rota : rota + "/confirmation", body, true, response.ETag);
            await Detalhe(saved.Dados.GetProperty("id").GetString()!, true);
            Status.Text = "Registro salvo.";
        }, EstiloBotao.Principal);
        Botao("Recarregar registro", () => Detalhe(id, confirmado));
        Botao(confirmado ? "Excluir registro..." : "Descartar notificacao...", () =>
        {
            new AlertDialog.Builder(this).SetTitle("Confirmar exclusao?")!.SetMessage("O texto da notificacao sera removido. Esta acao nao pode ser desfeita.")
                !.SetNegativeButton("Cancelar", (_, _) => { })
                !.SetPositiveButton("Excluir", async (_, _) =>
                {
                    try { await AppServices.Api.Enviar(HttpMethod.Delete, rota, null, true, response.ETag); await Carregar(); }
                    catch (Exception) { Status.Text = "Nao foi possivel excluir. Recarregue e tente novamente."; }
                })!.Show(); return Task.CompletedTask;
        }, EstiloBotao.Destrutivo);
        Botao("Voltar as pendencias", Carregar);
    }
}
