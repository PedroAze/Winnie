using System.Text.Json;
using System.Globalization;
using Finance.Mobile.Core.Presentation;
namespace Finance.Android.Screens;
[Activity(Name = "br.com.finance.assistente.ReviewActivity", Label = "Revisar registros", Exported = false)]
public sealed class ReviewActivity : ScreenBase
{
    private int page = 1;
    protected override void OnCreate(global::Android.OS.Bundle? state) { base.OnCreate(state); ShowList(); }
    private void ShowList()
    {
        SetUpScreen("Pendencias", "Confira as notificacoes antes de confirmar. Elas ainda nao entram nos totais.");
        AddButton("Carregar pendencias", Load);
        AddButton("Voltar ao perfil", () => { Finish(); return Task.CompletedTask; });
    }
    private async Task Load()
    {
        var r = await AppServices.Api.Send(HttpMethod.Get, "pending-reviews?page=" + page);
        var items = r.Data.GetProperty("items").EnumerateArray().ToArray();
        ShowList(); Status.Text = items.Length == 0 ? "Nenhuma pendencia nesta pagina." : "Selecione uma notificacao.";
        foreach (var item in items)
        {
            var id = item.GetProperty("id").GetString()!;
            AddButton(item.GetProperty("bank").GetString() + " - " + item.GetProperty("localReceivedDate").GetString(), () => ShowDetail(id, false));
        }
        if (r.Data.GetProperty("nextPage").ValueKind == JsonValueKind.Number)
            AddButton("Proxima pagina", async () => { page++; await Load(); });
        if (page > 1) AddButton("Pagina anterior", async () => { page--; await Load(); });
    }
    private async Task ShowDetail(string id, bool confirmed)
    {
        var route = (confirmed ? "transactions/" : "pending-reviews/") + id;
        var response = await AppServices.Api.Send(HttpMethod.Get, route);
        var d = response.Data;
        SetUpScreen(confirmed ? "Movimentacao" : "Revisar notificacao", "Confira os dados. Informe o valor em reais, como 32,50, sem separador de milhar.");
        if (!confirmed) { AddText(d.GetProperty("text").GetString() ?? "Sem texto disponivel."); AddText(AssistantLabels.Describe(d.GetProperty("reason").GetString() ?? "Revisao necessaria.")); }
        else AddText("Confirmacao: " + AssistantLabels.Describe(d.GetProperty("confirmation").GetString()) + " | Data: " + AssistantLabels.Describe(d.GetProperty("dateSource").GetString()));
        AddSection("Dados da movimentação");
        var amount = AddField("Valor em reais (ex.: 32,50)");
        // Posição 0 é "Selecione"; a 1 e a 2 são os sentidos, na ordem de RotulosAssistente.Sentidos.
        var directions = AssistantLabels.Directions;
        var currentType = confirmed ? d.GetProperty("type").GetString() : null;
        var typeIndex = directions.ToList().FindIndex(x => x.Code == currentType) + 1;
        var type = AddSelect("Tipo", ["Selecione entrada ou saída", .. directions.Select(x => x.Label)], typeIndex);
        var categories = AssistantLabels.PersonalCategories;
        var currentCategory = confirmed ? d.GetProperty("category").GetString() : null;
        var category = AddSelect("Categoria", categories.Select(x => x.Label).ToArray(), AssistantLabels.IndexOf(categories, currentCategory));
        var currentDate = DateOnly.ParseExact(d.GetProperty(confirmed ? "date" : "localReceivedDate").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var dateLabel = AddText("Data: " + currentDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
        AddButton("Escolher data", () =>
        {
            new DatePickerDialog(this, (_, args) =>
            {
                currentDate = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth);
                dateLabel.Text = "Data: " + currentDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }, currentDate.Year, currentDate.Month - 1, currentDate.Day).Show();
            Status.Text = "Confira a data da movimentação no calendário.";
            return Task.CompletedTask;
        });
        var source = AddField("Fonte (opcional)"); var description = AddField("Descricao (opcional)");
        if (confirmed)
        {
            amount.Text = d.GetProperty("amount").GetString()!.Replace('.', ',');
            source.Text = d.GetProperty("source").GetString(); description.Text = d.GetProperty("description").GetString();
        }
        AddButton(confirmed ? "Salvar correcao" : "Confirmar movimentacao", async () =>
        {
            amount.Error = null;
            if (!TypedAmount.TryParse(amount.Text, out var contractAmount))
            {
                amount.Error = "Informe um valor positivo, como 32,50, com no máximo duas casas e sem milhar.";
                amount.RequestFocus(); Status.Text = amount.Error; return;
            }
            if (type.SelectedItemPosition <= 0)
            {
                Status.Text = "Escolha se é uma entrada ou uma saída.";
                type.RequestFocus(); return;
            }
            var body = new { amount = contractAmount, currency = "BRL", type = directions[type.SelectedItemPosition - 1].Code,
                date = currentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), category = categories[category.SelectedItemPosition].Code,
                source = string.IsNullOrWhiteSpace(source.Text) ? null : source.Text, description = description.Text };
            var saved = await AppServices.Api.Send(confirmed ? HttpMethod.Put : HttpMethod.Post, confirmed ? route : route + "/confirmation", body, true, response.ETag);
            await ShowDetail(saved.Data.GetProperty("id").GetString()!, true);
            Status.Text = "Registro salvo.";
        }, ButtonStyle.Primary);
        AddButton("Recarregar registro", () => ShowDetail(id, confirmed));
        AddButton(confirmed ? "Excluir registro..." : "Descartar notificacao...", () =>
        {
            new AlertDialog.Builder(this).SetTitle("Confirmar exclusao?")!.SetMessage("O texto da notificacao sera removido. Esta acao nao pode ser desfeita.")
                !.SetNegativeButton("Cancelar", (_, _) => { })
                !.SetPositiveButton("Excluir", async (_, _) =>
                {
                    try { await AppServices.Api.Send(HttpMethod.Delete, route, null, true, response.ETag); await Load(); }
                    catch (Exception) { Status.Text = "Nao foi possivel excluir. Recarregue e tente novamente."; }
                })!.Show(); return Task.CompletedTask;
        }, ButtonStyle.Destructive);
        AddButton("Voltar as pendencias", Load);
    }
}
