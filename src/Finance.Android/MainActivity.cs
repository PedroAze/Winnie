namespace Finance.Android;
[Activity(Label = "@string/app_name", MainLauncher = true)]
public sealed class MainActivity : Telas.AcessoActivity
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        if (AppServices.Sessao.Atual is not null)
        {
            Abrir<Telas.DashboardActivity>();
            Finish();
        }
    }
}
