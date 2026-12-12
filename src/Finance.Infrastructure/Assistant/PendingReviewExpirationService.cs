using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
namespace Finance.Infrastructure.Assistente;

public sealed class ExpiracaoPendenciasService(IServiceScopeFactory scopes, TimeProvider clock, ILogger<ExpiracaoPendenciasService> logger) : BackgroundService
{
    public async Task<int> ExpirarLote(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AssistenteDbContext>();
        var agora = clock.GetUtcNow();
        var limite = agora.AddDays(-30);
        // Manutencao interna sobre todas as pessoas, sem expor conteudo a uma requisicao.
        var expiradas = await db.CapturedNotifications.IgnoreQueryFilters().Where(x => x.Status == "pendente" && x.CreatedAt <= limite)
            .OrderBy(x => x.CreatedAt).Take(100).ToListAsync(ct);
        foreach (var obs in expiradas)
        {
            obs.Expire(agora);
            db.Entry(obs).Property<string?>("ProtectedText").CurrentValue = null;
        }
        await db.SaveChangesAsync(ct);
        return expiradas.Count;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try { while (await ExpirarLote(stoppingToken) == 100) { } }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
                catch (Exception) { logger.LogWarning("Expiracao de pendencias adiada. Codigo: manutencao_indisponivel."); }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
    }
}
