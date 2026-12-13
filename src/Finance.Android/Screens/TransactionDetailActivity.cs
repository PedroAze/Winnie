using Finance.Mobile.Core.Presentation;
using System.Globalization;
using Android.App;
using Android.Widget;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.TransactionDetailActivity", Label = "Detalhe da movimentação", Exported = false)]
public sealed class TransactionDetailActivity : ScreenBase
{
    private static readonly IReadOnlyList<LabeledOption> Categories = AssistantLabels.OpenFinanceCategories;
    private static readonly IReadOnlyList<LabeledOption> Reviews = AssistantLabels.Reviews;
    private string _id = "";
    private Spinner? _category;
    private EditText? _personalDescription;
    private Spinner? _review, _reconciliation;

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        _id = Intent?.GetStringExtra("id") ?? "";
        SetUpScreen("Detalhe da movimentação", "Revise sem alterar o lançamento original importado.", Finish);
        if (string.IsNullOrWhiteSpace(_id)) { Status.Text = "Movimentação inválida."; return; }

        var description = Intent?.GetStringExtra("description") ?? "Sem descrição";
        var amount = Intent?.GetStringExtra("amount") ?? "";
        var currency = Intent?.GetStringExtra("currency") ?? "BRL";
        AddText($"{Intent?.GetStringExtra("date")} · {amount} {currency}\n{description}\n{Intent?.GetStringExtra("account")} · {Intent?.GetStringExtra("institution")}");
        switch (Intent?.GetStringExtra("internalMovementType"))
        {
            case "between_accounts":
                AddText("↔ Movimentação entre suas contas (transferência ou pagamento de fatura). Ela não entra nos totais para não contar o mesmo dinheiro duas vezes.");
                AddButton("Não é entre minhas contas", UndoInternalMovement);
                break;
            case "investment":
                AddText("↔ Aplicação ou resgate de investimento. É o seu dinheiro trocando de lugar, então não entra nos totais como gasto nem como renda.");
                AddButton("Não é investimento", UndoInternalMovement);
                break;
        }

        var currentCategory = Intent?.GetStringExtra("category");
        var categoryIndex = Categories.ToList().FindIndex(x => x.Code == currentCategory);
        _category = AddSelect("Categoria", [AssistantLabels.Uncategorized, .. Categories.Select(x => x.Label)], categoryIndex + 1);
        _personalDescription = AddField("Descrição pessoal (opcional)");
        _personalDescription.Text = Intent?.GetStringExtra("personalDescription") ?? "";
        _review = AddSelect("Estado da revisão", Reviews.Select(x => x.Label).ToArray(),
            AssistantLabels.IndexOf(Reviews, Intent?.GetStringExtra("review")));
        var requiresReconciliation = Intent?.GetBooleanExtra("needsReconciliation", false) == true;
        _reconciliation = AddSelect("Conciliação", ["Não requer conciliação", "Requer conciliação"], requiresReconciliation ? 1 : 0);
        AddButton("Salvar revisão", Save, ButtonStyle.Primary);
    }

    // Undoes for good: the pair (both ends) or the investment goes back into the totals and is not matched again.
    private async Task UndoInternalMovement()
    {
        await AppServices.Api.Send(HttpMethod.Delete, $"open-finance/transactions/{_id}/internal-movement");
        Status.Text = "Pronto: a movimentação voltou aos totais.";
    }

    private async Task Save()
    {
        var category = _category!.SelectedItemPosition == 0 ? null : Categories[_category.SelectedItemPosition - 1].Code;
        var description = string.IsNullOrWhiteSpace(_personalDescription!.Text) ? null : _personalDescription.Text.Trim();
        await AppServices.Api.Send(HttpMethod.Patch, $"open-finance/transactions/{_id}/review", new
        {
            review = Reviews[_review!.SelectedItemPosition].Code, category = category, personalDescription = description,
            needsReconciliation = _reconciliation!.SelectedItemPosition == 1
        });
        Status.Text = "Revisão salva. Os dados importados foram preservados.";
    }
}
