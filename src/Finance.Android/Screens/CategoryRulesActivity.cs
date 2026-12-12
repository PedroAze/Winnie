using Finance.Mobile.Core.Presentation;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.CategoryRulesActivity", Label = "Regras de categoria", Exported = false)]
public sealed class CategoryRulesActivity : ScreenBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state) { base.OnCreate(state); _ = Load(); }
    private async Task Load()
    {
        SetUpScreen("Regras de categoria", "Suas escolhas manuais são aplicadas a novos lançamentos semelhantes.", Finish);
        AddButton("Aplicar às movimentações antigas", Reapply, ButtonStyle.Primary);
        var data = (await AppServices.Api.Send(HttpMethod.Get, "open-finance/history/category-rules")).Data;
        foreach (var rule in data.GetProperty("rules").EnumerateArray())
        {
            var id = rule.GetProperty("id").GetString();
            AddButton($"{rule.GetProperty("merchant").GetString()} → {AssistantLabels.Category(rule.GetProperty("category").GetString())}\nRemover regra", async () => { await AppServices.Api.Send(HttpMethod.Delete, $"open-finance/history/category-rules/{id}"); await Load(); });
        }
    }
    private async Task Reapply() { var r = (await AppServices.Api.Send(HttpMethod.Post, "open-finance/history/category-rules/reapply")).Data; Status.Text = $"{r.GetProperty("applied").GetInt32()} categoria(s) aplicada(s)."; }
}
