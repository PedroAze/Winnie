using Android.App.Job;
using Android.Content;
using Finance.Android.Capture;
using Finance.Android.Persistence;
namespace Finance.Android.Sync;
// O nome Java continua o antigo: o JobScheduler guarda o job persistido (id 6006) por esse nome.
[Service(Name = "br.com.finance.assistente.EnvioJobService", Permission = "android.permission.BIND_JOB_SERVICE", Exported = true)]
public sealed class UploadJobService : JobService
{
    private static readonly SemaphoreSlim gate = new(1, 1);
    public static void Schedule(long delay = 30000)
    {
        var scheduler = (JobScheduler)Application.Context.GetSystemService(Context.JobSchedulerService)!;
        var job = new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(UploadJobService))))
            .SetRequiredNetworkType(NetworkType.Any)!.SetMinimumLatency(delay)!.SetPersisted(true)!.Build();
        scheduler.Schedule(job!);
    }
    public override bool OnStartJob(JobParameters? args)
    {
        _ = Task.Run(async () => { var ok = await Send(); JobFinished(args, false); if (!ok && CaptureState.CanCapture()) Schedule(NextDelay()); }); return true;
    }
    private static long NextDelay()
    {
        var p = Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!;
        var attempt = Math.Min(7, p.GetInt("tentativa", 0) + 1);
        p.Edit()!.PutInt("tentativa", attempt)!.Commit();
        return Math.Min(3600000, 30000L * (1L << (attempt - 1)));
    }
    public override bool OnStopJob(JobParameters? args) => true;
    public static async Task<bool> Send()
    {
        if (!await gate.WaitAsync(0)) return true;
        try
        {
            if (!CaptureState.CanCapture()) return true;
            var person = CaptureState.Person;
            var profile = await AppServices.Api.Send(HttpMethod.Get, "profile");
            if (profile.Data.GetProperty("id").GetString() != person) { CaptureState.Pause(); return false; }
            using var queue = new SqliteQueue();
            for (int i = 0; i < 20 && CaptureState.CanCapture() && CaptureState.Person == person; i++)
            {
                var item = queue.Next(person); if (item is null) { CaptureState.Error = ""; Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!.Edit()!.PutInt("tentativa", 0)!.Commit(); return true; }
                await AppServices.Api.Send(HttpMethod.Post, "notifications", item.Value.Payload);
                queue.Acknowledge(person, item.Value.Id);
            }
            Schedule(); return true;
        }
        catch (Finance.Mobile.Core.Api.ApiFailure ex)
        {
            CaptureState.Error = ex.Message;
            if (ex.Status == System.Net.HttpStatusCode.TooManyRequests) { Schedule(Math.Max(60000, (long)(ex.RetryAfter?.TotalMilliseconds ?? 60000))); return true; }
            if ((int)ex.Status >= 400 && (int)ex.Status < 500) { CaptureState.Pause(); CaptureState.Error += " Captura pausada; confira o acesso e retome explicitamente."; return true; }
            return false;
        }
        catch { CaptureState.Error = "Envio pendente. Confira conexao, API e chave local. Seus itens foram preservados."; return false; }
        finally { gate.Release(); }
    }
}
