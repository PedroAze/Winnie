using Finance.Domain.Assistant;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Finance.Infrastructure.Assistant;

public sealed class PendingReviewExpirationService(
    IServiceScopeFactory scopes, TimeProvider clock, ILogger<PendingReviewExpirationService> logger) : BackgroundService
{
    private const int BatchSize = 100;
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    public async Task<int> ExpireBatchAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AssistantDbContext>();
        var now = clock.GetUtcNow();
        var deadline = now - CapturedNotification.ReviewWindow;
        // Internal maintenance across every person; nothing here is exposed to a request.
        var expired = await db.CapturedNotifications.IgnoreQueryFilters()
            .Where(x => x.Status == CapturedNotification.States.Pending && x.CreatedAt <= deadline)
            .OrderBy(x => x.CreatedAt).Take(BatchSize).ToListAsync(ct);
        foreach (var notification in expired)
        {
            notification.Expire(now);
            db.Entry(notification).Property<string?>("ProtectedText").CurrentValue = null;
        }
        await db.SaveChangesAsync(ct);
        return expired.Count;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try { while (await ExpireBatchAsync(stoppingToken) == BatchSize) { } }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
                catch (Exception) { logger.LogWarning("Pending review expiration postponed. Code: manutencao_indisponivel."); }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
    }
}
