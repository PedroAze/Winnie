using System.Globalization;
using Android.App;
using Android.Widget;

namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.DetalheMovimentacaoActivity", Label = "Detalhe da movimentação", Exported = false)]
public sealed class DetalheMovimentacaoActivity : TelaBase
{
    private static readonly string[] Categorias = ["Alimentação", "Moradia", "Transporte", "Saúde", "Educação", "Lazer", "Assinaturas", "Salário", "Transferência", "Investimentos", "Outros"];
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
            case "entre_contas":
                Texto("↔ Movimentação entre suas contas (transferência ou pagamento de fatura). Ela não entra nos totais para não contar o mesmo dinheiro duas vezes.");
                Botao("Não é entre minhas contas", DesfazerMovimentacaoInterna);
                break;
            case "investimento":
                Texto("↔ Aplicação ou resgate de investimento. É o seu dinheiro trocando de lugar, então não entra nos totais como gasto nem como renda.");
                Botao("Não é investimento", DesfazerMovimentacaoInterna);
                break;
        }

        var categoriaAtual = Intent?.GetStringExtra("categoria");
        var indiceCategoria = Array.FindIndex(Categorias, x => string.Equals(x, categoriaAtual, StringComparison.OrdinalIgnoreCase));
        _categoria = Selecao("Categoria", ["Sem categoria", .. Categorias], indiceCategoria + 1);
        _descricaoPessoal = Campo("Descrição pessoal (opcional)");
        _descricaoPessoal.Text = Intent?.GetStringExtra("descricaoPessoal") ?? "";
        var revisoes = new[] { "Pendente", "Confirmada", "Descartada", "Requer conciliação" };
        var revisaoAtual = Intent?.GetStringExtra("revisao") ?? "pendente";
        _revisao = Selecao("Estado da revisão", revisoes, revisaoAtual switch { "confirmada" => 1, "descartada" => 2, "requer_conciliacao" => 3, _ => 0 });
        var requer = Intent?.GetBooleanExtra("requerConciliacao", false) == true;
        _conciliacao = Selecao("Conciliação", ["Não requer conciliação", "Requer conciliação"], requer ? 1 : 0);
        Botao("Salvar revisão", Salvar, EstiloBotao.Principal);
    }

    // Desfaz de vez: o par (as duas pontas) ou o investimento volta aos totais e não é marcado de novo.
    private async Task DesfazerMovimentacaoInterna()
    {
        await AppServices.Api.Enviar(HttpMethod.Delete, $"open-finance/transacoes/{_id}/movimentacao-interna");
        Status.Text = "Pronto: a movimentação voltou aos totais.";
    }

    private async Task Salvar()
    {
        var revisoes = new[] { "pendente", "confirmada", "descartada", "requer_conciliacao" };
        var categoria = _categoria!.SelectedItemPosition == 0 ? null : Categorias[_categoria.SelectedItemPosition - 1];
        var descricao = string.IsNullOrWhiteSpace(_descricaoPessoal!.Text) ? null : _descricaoPessoal.Text.Trim();
        await AppServices.Api.Enviar(HttpMethod.Patch, $"open-finance/transacoes/{_id}/revisao", new
        {
            revisao = revisoes[_revisao!.SelectedItemPosition], categoria, descricaoPessoal = descricao,
            requerConciliacao = _conciliacao!.SelectedItemPosition == 1
        });
        Status.Text = "Revisão salva. Os dados importados foram preservados.";
    }
}
