using Finance.Mobile.Core.Apresentacao;
using Finance.Mobile.Core.Api;

namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.RegrasCategoriaActivity", Label = "Regras de categoria", Exported = false)]
public sealed class RegrasCategoriaActivity : TelaBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state) { base.OnCreate(state); _ = Carregar(); }
    private async Task Carregar()
    {
        Montar("Regras de categoria", "Suas escolhas manuais são aplicadas a novos lançamentos semelhantes.", Finish);
        Botao("Aplicar às movimentações antigas", Reaplicar, EstiloBotao.Principal);
        var dados = (await AppServices.Api.Enviar(HttpMethod.Get, "open-finance/history/category-rules")).Dados;
        foreach (var regra in dados.GetProperty("rules").EnumerateArray())
        {
            var id = regra.GetProperty("id").GetString();
            Botao($"{regra.GetProperty("merchant").GetString()} → {RotulosAssistente.Categoria(regra.GetProperty("category").GetString())}\nRemover regra", async () => { await AppServices.Api.Enviar(HttpMethod.Delete, $"open-finance/history/category-rules/{id}"); await Carregar(); });
        }
    }
    private async Task Reaplicar() { var r = (await AppServices.Api.Enviar(HttpMethod.Post, "open-finance/history/category-rules/reapply")).Dados; Status.Text = $"{r.GetProperty("applied").GetInt32()} categoria(s) aplicada(s)."; }
}
