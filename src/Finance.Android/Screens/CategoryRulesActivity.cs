using Finance.Mobile.Core.Presentation;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.CategoryRulesActivity", Label = "Regras de categoria", Exported = false)]
public sealed class CategoryRulesActivity : ScreenBase
{
    private readonly CategoryRulesService _rules = new(AppServices.Api);

    protected override void OnCreate(global::Android.OS.Bundle? state) { base.OnCreate(state); _ = Load(); }

    private async Task Load()
    {
        SetUpScreen("Regras de categoria", "Suas escolhas manuais são aplicadas a novos lançamentos semelhantes.", Finish);
        AddButton("Aplicar às movimentações antigas", Reapply, ButtonStyle.Primary);
        foreach (var rule in await _rules.LoadAsync())
            AddButton($"{rule.Description}\nRemover regra", async () => { await _rules.RemoveAsync(rule.Id); await Load(); });
    }

    private async Task Reapply() => Status.Text = await _rules.ReapplyAsync();
}
