using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;
using Finance.Android.Preferences;
namespace Finance.Android.Screens;
[Activity(Name = "br.com.finance.assistente.ProfileActivity", Label = "Meu perfil", Exported = false)]
public sealed class ProfileActivity : ScreenBase
{
    private readonly ProfileService _profile = new(AppServices.Api);

    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state); SetUpScreen("Meu perfil", "Seus registros ficam separados dos de outras pessoas.");
        AddSection("Identificação");
        var name = AddField("Como voce quer ser chamado?");
        _ = LoadProfile(name);
        AddButton("Consultar perfil", async () => { name.Text = await _profile.LoadNameAsync(); Status.Text = ProfileService.Loaded; });
        AddButton("Salvar perfil", async () => { await _profile.SaveNameAsync(name.Text); Status.Text = ProfileService.Saved; }, ButtonStyle.Primary);
        AddSection("Registros", "As transações entram diretamente pelas conexões Open Finance.");
        AddButton("Revisar pendências", () => { Open<ReviewActivity>(); Status.Text = ""; return Task.CompletedTask; });
        AddButton("Gerenciar regras de categoria", () => { Open<CategoryRulesActivity>(); return Task.CompletedTask; });
        AddButton("Capturar notificações bancárias", () => { Open<SourcesActivity>(); return Task.CompletedTask; }, ButtonStyle.Primary);
        AddSection("Open Finance", "Conecte uma instituição pelo fluxo seguro do Pluggy.");
        AddButton("Conectar banco", () => { Open<ConnectOpenFinanceActivity>(); Status.Text = ""; return Task.CompletedTask; }, ButtonStyle.Primary);
        AddButton("Ver conexões e transações", () => { Open<OpenFinanceActivity>(); Status.Text = ""; return Task.CompletedTask; });
        AddSection("Sessão");
        AddButton("Sair", async () =>
        {
            Capture.CaptureState.Pause();
            name.Text = "";
            new DisplayPreferencesStore(this).Clear();
            var revocation = AppServices.Api.SignOut();
            OpenLogin();
            await revocation;
        }, ButtonStyle.Destructive);
        AddText("Ao sair sem internet, o acesso local e encerrado. A revogacao das sessoes no servidor depende de conexao.");
    }

    private async Task LoadProfile(EditText name)
    {
        try
        {
            name.Text = await _profile.LoadNameAsync();
            Status.Text = ProfileService.Loaded;
        }
        catch (Exception exception) when (exception is Finance.Mobile.Core.Api.ApiFailure
            or HttpRequestException
            or TaskCanceledException)
        {
            Status.Text = ProfileService.LoadFailed;
        }
    }
}
