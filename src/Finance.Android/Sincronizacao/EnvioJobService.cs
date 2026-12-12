using Android.App.Job;
using Android.Content;
using Finance.Android.Captura;
using Finance.Android.Persistencia;
namespace Finance.Android.Sincronizacao;
[Service(Name = "br.com.finance.assistente.EnvioJobService", Permission = "android.permission.BIND_JOB_SERVICE", Exported = true)]
public sealed class EnvioJobService : JobService
{
    private static readonly SemaphoreSlim gate = new(1, 1);
    public static void Agendar(long atraso = 30000)
    {
        var scheduler = (JobScheduler)Application.Context.GetSystemService(Context.JobSchedulerService)!;
        var job = new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(EnvioJobService))))
            .SetRequiredNetworkType(NetworkType.Any)!.SetMinimumLatency(atraso)!.SetPersisted(true)!.Build();
        scheduler.Schedule(job!);
    }
    public override bool OnStartJob(JobParameters? args)
    {
        _ = Task.Run(async () => { var ok = await Enviar(); JobFinished(args, false); if (!ok && EstadoCaptura.PodeCapturar()) Agendar(ProximoAtraso()); }); return true;
    }
    private static long ProximoAtraso()
    {
        var p = Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!;
        var attempt = Math.Min(7, p.GetInt("tentativa", 0) + 1);
        p.Edit()!.PutInt("tentativa", attempt)!.Commit();
        return Math.Min(3600000, 30000L * (1L << (attempt - 1)));
    }
    public override bool OnStopJob(JobParameters? args) => true;
    public static async Task<bool> Enviar()
    {
        if (!await gate.WaitAsync(0)) return true;
        try
        {
            if (!EstadoCaptura.PodeCapturar()) return true;
            var pessoa = EstadoCaptura.Pessoa;
            var perfil = await AppServices.Api.Enviar(HttpMethod.Get, "profile");
            if (perfil.Dados.GetProperty("id").GetString() != pessoa) { EstadoCaptura.Pausar(); return false; }
            using var fila = new FilaSqlite();
            for (int i = 0; i < 20 && EstadoCaptura.PodeCapturar() && EstadoCaptura.Pessoa == pessoa; i++)
            {
                var item = fila.Proximo(pessoa); if (item is null) { EstadoCaptura.Erro = ""; Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!.Edit()!.PutInt("tentativa", 0)!.Commit(); return true; }
                await AppServices.Api.Enviar(HttpMethod.Post, "notifications", item.Value.Payload);
                fila.Reconhecer(pessoa, item.Value.Id);
            }
            Agendar(); return true;
        }
        catch (Finance.Mobile.Core.Api.FalhaApi ex)
        {
            EstadoCaptura.Erro = ex.Message;
            if (ex.Status == System.Net.HttpStatusCode.TooManyRequests) { Agendar(Math.Max(60000, (long)(ex.RetryAfter?.TotalMilliseconds ?? 60000))); return true; }
            if ((int)ex.Status >= 400 && (int)ex.Status < 500) { EstadoCaptura.Pausar(); EstadoCaptura.Erro += " Captura pausada; confira o acesso e retome explicitamente."; return true; }
            return false;
        }
        catch { EstadoCaptura.Erro = "Envio pendente. Confira conexao, API e chave local. Seus itens foram preservados."; return false; }
        finally { gate.Release(); }
    }
}
