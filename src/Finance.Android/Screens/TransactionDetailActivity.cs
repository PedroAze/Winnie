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
    private readonly TransactionReviewService _reviews = new(AppServices.Api);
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
        if (TransactionReviewService.InternalMovement(Intent?.GetStringExtra("internalMovementType")) is var (explanation, undoLabel))
        {
            AddText(explanation);
            AddButton(undoLabel, UndoInternalMovement);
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

    private async Task UndoInternalMovement() => Status.Text = await _reviews.UndoInternalMovementAsync(_id);

    private async Task Save()
    {
        var category = _category!.SelectedItemPosition == 0 ? null : Categories[_category.SelectedItemPosition - 1].Code;
        Status.Text = await _reviews.SaveAsync(_id, new TransactionReview(
            Reviews[_review!.SelectedItemPosition].Code, category, _personalDescription!.Text,
            _reconciliation!.SelectedItemPosition == 1));
    }
}
