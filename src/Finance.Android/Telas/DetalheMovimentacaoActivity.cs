using Finance.Mobile.Core.Apresentacao;
using System.Globalization;
using Android.App;
using Android.Widget;

namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.DetalheMovimentacaoActivity", Label = "Detalhe da movimentação", Exported = false)]
public sealed class DetalheMovimentacaoActivity : TelaBase
{
    private static readonly IReadOnlyList<OpcaoRotulada> Categorias = RotulosAssistente.CategoriasOpenFinance;
    private static readonly IReadOnlyList<OpcaoRotulada> Revisoes = RotulosAssistente.Revisoes;
    private string _id = "";
    private Spinner? _categoria;
    private EditText? _descricaoPessoal;
    private Spinner? _revisao, _conciliacao;

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        _id = Intent?.GetStringExtra("id") ?? "";
        Montar("Detalhe da movimentação", "Revise sem alterar o lançamento original importado.", Finish);
        if (string.IsNullOrWhiteSpace(_id)) { Status.Text = "Movimentação inválida."; return; }

        var descricao = Intent?.GetStringExtra("descricao") ?? "Sem descrição";
        var valor = Intent?.GetStringExtra("valor") ?? "";
        var moeda = Intent?.GetStringExtra("moeda") ?? "BRL";
        Texto($"{Intent?.GetStringExtra("data")} · {valor} {moeda}\n{descricao}\n{Intent?.GetStringExtra("conta")} · {Intent?.GetStringExtra("instituicao")}");
        switch (Intent?.GetStringExtra("tipoMovimentacaoInterna"))
        {
            case "between_accounts":
                Texto("↔ Movimentação entre suas contas (transferência ou pagamento de fatura). Ela não entra nos totais para não contar o mesmo dinheiro duas vezes.");
                Botao("Não é entre minhas contas", DesfazerMovimentacaoInterna);
                break;
            case "investment":
                Texto("↔ Aplicação ou resgate de investimento. É o seu dinheiro trocando de lugar, então não entra nos totais como gasto nem como renda.");
                Botao("Não é investimento", DesfazerMovimentacaoInterna);
                break;
        }

        var categoriaAtual = Intent?.GetStringExtra("categoria");
        var indiceCategoria = Categorias.ToList().FindIndex(x => x.Codigo == categoriaAtual);
        _categoria = Selecao("Categoria", [RotulosAssistente.SemCategoria, .. Categorias.Select(x => x.Rotulo)], indiceCategoria + 1);
        _descricaoPessoal = Campo("Descrição pessoal (opcional)");
        _descricaoPessoal.Text = Intent?.GetStringExtra("descricaoPessoal") ?? "";
        _revisao = Selecao("Estado da revisão", Revisoes.Select(x => x.Rotulo).ToArray(),
            RotulosAssistente.Indice(Revisoes, Intent?.GetStringExtra("revisao")));
        var requer = Intent?.GetBooleanExtra("requerConciliacao", false) == true;
        _conciliacao = Selecao("Conciliação", ["Não requer conciliação", "Requer conciliação"], requer ? 1 : 0);
        Botao("Salvar revisão", Salvar, EstiloBotao.Principal);
    }

    // Desfaz de vez: o par (as duas pontas) ou o investimento volta aos totais e não é marcado de novo.
    private async Task DesfazerMovimentacaoInterna()
    {
        await AppServices.Api.Enviar(HttpMethod.Delete, $"open-finance/transactions/{_id}/internal-movement");
        Status.Text = "Pronto: a movimentação voltou aos totais.";
    }

    private async Task Salvar()
    {
        var categoria = _categoria!.SelectedItemPosition == 0 ? null : Categorias[_categoria.SelectedItemPosition - 1].Codigo;
        var descricao = string.IsNullOrWhiteSpace(_descricaoPessoal!.Text) ? null : _descricaoPessoal.Text.Trim();
        await AppServices.Api.Enviar(HttpMethod.Patch, $"open-finance/transactions/{_id}/review", new
        {
            review = Revisoes[_revisao!.SelectedItemPosition].Codigo, category = categoria, personalDescription = descricao,
            needsReconciliation = _conciliacao!.SelectedItemPosition == 1
        });
        Status.Text = "Revisão salva. Os dados importados foram preservados.";
    }
}
