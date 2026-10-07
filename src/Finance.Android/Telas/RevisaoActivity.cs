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
        var r = await AppServices.Api.Enviar(HttpMethod.Get, "pendencias?pagina=" + pagina);
        var itens = r.Dados.GetProperty("itens").EnumerateArray().ToArray();
        Lista(); Status.Text = itens.Length == 0 ? "Nenhuma pendencia nesta pagina." : "Selecione uma notificacao.";
        foreach (var item in itens)
        {
            var id = item.GetProperty("id").GetString()!;
            Botao(item.GetProperty("banco").GetString() + " - " + item.GetProperty("dataLocalRecebimento").GetString(), () => Detalhe(id, false));
        }
        if (r.Dados.GetProperty("proximaPagina").ValueKind == JsonValueKind.Number)
            Botao("Proxima pagina", async () => { pagina++; await Carregar(); });
        if (pagina > 1) Botao("Pagina anterior", async () => { pagina--; await Carregar(); });
    }
    private async Task Detalhe(string id, bool confirmado)
    {
        var rota = (confirmado ? "movimentacoes/" : "pendencias/") + id;
        var response = await AppServices.Api.Enviar(HttpMethod.Get, rota);
        var d = response.Dados;
        Montar(confirmado ? "Movimentacao" : "Revisar notificacao", "Confira os dados. Informe o valor em reais, como 32,50, sem separador de milhar.");
        if (!confirmado) { Texto(d.GetProperty("texto").GetString() ?? "Sem texto disponivel."); Texto(d.GetProperty("motivo").GetString() ?? "Revisao necessaria."); }
        else Texto("Confirmacao: " + d.GetProperty("modoConfirmacao").GetString() + " | Data: " + d.GetProperty("procedenciaData").GetString());
        Secao("Dados da movimentação");
        var valor = Campo("Valor em reais (ex.: 32,50)");
        var tipos = new[] { "", "entrada", "saida" };
        var tipoAtual = confirmado ? d.GetProperty("tipo").GetString() : "";
        var tipo = Selecao("Tipo", new[] { "Selecione entrada ou saída", "Entrada", "Saída" }, Math.Max(0, Array.IndexOf(tipos, tipoAtual)));
        var categorias = new[] { "nao_identificada", "alimentacao", "moradia", "transporte", "saude", "lazer", "educacao", "compras", "servicos", "remuneracao", "outras" };
        var categoriaAtual = confirmado ? d.GetProperty("categoria").GetString() : "nao_identificada";
        var categoria = Selecao("Categoria", new[] { "Não identificada", "Alimentação", "Moradia", "Transporte", "Saúde", "Lazer", "Educação", "Compras", "Serviços", "Remuneração", "Outras" }, Math.Max(0, Array.IndexOf(categorias, categoriaAtual)));
        var dataAtual = DateOnly.ParseExact(d.GetProperty(confirmado ? "data" : "dataLocalRecebimento").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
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
            valor.Text = d.GetProperty("valor").GetString()!.Replace('.', ',');
            fonte.Text = d.GetProperty("fonte").GetString(); descricao.Text = d.GetProperty("descricao").GetString();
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
            var body = new { valor = valorContrato, moeda = "BRL", tipo = tipos[tipo.SelectedItemPosition],
                data = dataAtual.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), categoria = categorias[categoria.SelectedItemPosition],
                fonte = string.IsNullOrWhiteSpace(fonte.Text) ? null : fonte.Text, descricao = descricao.Text };
            var saved = await AppServices.Api.Enviar(confirmado ? HttpMethod.Put : HttpMethod.Post, confirmado ? rota : rota + "/confirmacao", body, true, response.ETag);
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
