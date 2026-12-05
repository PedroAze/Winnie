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
        var dados = (await AppServices.Api.Enviar(HttpMethod.Get, "open-finance/historico/regras-categoria")).Dados;
        foreach (var regra in dados.GetProperty("regras").EnumerateArray())
        {
            var id = regra.GetProperty("id").GetString();
            Botao($"{regra.GetProperty("estabelecimento").GetString()} → {regra.GetProperty("categoria").GetString()}\nRemover regra", async () => { await AppServices.Api.Enviar(HttpMethod.Delete, $"open-finance/historico/regras-categoria/{id}"); await Carregar(); });
        }
    }
    private async Task Reaplicar() { var r = (await AppServices.Api.Enviar(HttpMethod.Post, "open-finance/historico/regras-categoria/reaplicar")).Dados; Status.Text = $"{r.GetProperty("aplicadas").GetInt32()} categoria(s) aplicada(s)."; }
}
