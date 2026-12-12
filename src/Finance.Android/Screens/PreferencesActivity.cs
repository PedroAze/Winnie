using Finance.Android.Preferences;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.PreferencesActivity", Label = "Preferências", Exported = false)]
public sealed class PreferencesActivity : ScreenBase
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        SetUpScreen("Preferências", "Personalize a leitura do seu dashboard.");

        var store = new DisplayPreferencesStore(this);
        AddSection("Privacidade");
        var hide = new Switch(this)
        {
            Text = "Ocultar valores financeiros",
            Checked = store.HideValues,
            TextSize = 16
        };
        hide.SetMinHeight(Dp(56));
        ContentLayout.AddView(hide);
        hide.CheckedChange += (_, args) => store.SaveHideValues(args.IsChecked);

        AddSection("Aparência");
        AddText("O tema escuro será aplicado às telas principais.").SetTextColor(global::Android.Graphics.Color.Rgb(72, 89, 98));
        AddButton("Usar tema escuro", () =>
        {
            store.SaveTheme("escuro");
            Status.Text = "Tema escuro selecionado.";
            return Task.CompletedTask;
        }, ButtonStyle.Primary);
        AddSection("Sessão");
        AddButton("Encerrar sessão neste aparelho", () =>
        {
            store.Clear();
            Capture.CaptureState.Pause();
            var revocation = AppServices.Api.SignOut();
            OpenLogin();
            _ = revocation;
            return Task.CompletedTask;
        }, ButtonStyle.Destructive);
        AddButton("Voltar ao overview", () => { Open<DashboardActivity>(); Finish(); return Task.CompletedTask; });
    }
}
