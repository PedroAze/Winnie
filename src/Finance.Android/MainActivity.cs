namespace Finance.Android;
[Activity(Label = "@string/app_name", MainLauncher = true)]
public sealed class MainActivity : Screens.LoginActivity
{
    protected override void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
        if (AppServices.Session.Current is not null)
        {
            Open<Screens.DashboardActivity>();
            Finish();
        }
    }
}
