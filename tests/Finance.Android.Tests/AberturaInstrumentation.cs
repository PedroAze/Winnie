using Android.App;
using Android.Content;
using Android.OS;

namespace Finance.Android.Tests;

// Instrumentacao nativa: os testes portateis de comportamento usam xUnit em Mobile.Core.Tests.
[Instrumentation(Name = "br.com.finance.assistente.tests.AberturaInstrumentation",
    TargetPackage = "br.com.finance.assistente", FunctionalTest = true)]
public sealed class AberturaInstrumentation : Instrumentation
{
    public override void OnCreate(Bundle? arguments)
    {
        base.OnCreate(arguments);
        Start();
    }

    public override void OnStart()
    {
        base.OnStart();
        var result = new Bundle();
        Activity? activity = null;
        var status = Result.Canceled;
        try
        {
            var intent = TargetContext?.PackageManager?.GetLaunchIntentForPackage("br.com.finance.assistente")
                ?? throw new InvalidOperationException("Aplicativo nao instalado ou sem tela inicial.");
            intent.AddFlags(ActivityFlags.NewTask);
            activity = StartActivitySync(intent);
            WaitForIdleSync();
            if (activity is null || activity.PackageName != "br.com.finance.assistente" || activity.IsFinishing)
                throw new InvalidOperationException("A tela inicial nao permaneceu aberta.");
            result.PutString("stream", "PASS: abertura da tela inicial. Captura e cadastro ainda nao implementados.\n");
            status = Result.Ok;
        }
        catch (Exception exception)
        {
            result.PutString("stream", "FAIL: abertura da tela inicial: " + exception.GetType().Name + "\n");
            status = Result.Canceled;
        }
        finally
        {
            if (activity is not null) RunOnMainSync(activity.Finish);
        }
        Finish(status, result);
    }
}
