using System.Net;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Finance.Api.Tests.Lab;
public class HttpConcurrencyTests
{
    private sealed class WriteBarrier : SaveChangesInterceptor
    {
        private readonly TaskCompletionSource _readFinished = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _arrivals;
        public int Arrivals => _arrivals;
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            // Both hosts have read the same version before any UPDATE is allowed.
            if (!eventData.Context!.ChangeTracker.Entries<Finance.Infrastructure.Persistence.AccountRecord>().Any(x => x.State == Microsoft.EntityFrameworkCore.EntityState.Modified)) return result;
            var arrival = Interlocked.Increment(ref _arrivals);
            if (arrival == 2) _readFinished.TrySetResult();
            if (arrival <= 2) await _readFinished.Task.WaitAsync(TimeSpan.FromSeconds(15), cancellationToken);
            return result;
        }
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Cenario", "003-US3-AC01")]
    [Trait("Cenario", "003-US3-AC02")]
    public async Task ConcurrentHostsKeepTheBalance(bool withdrawal)
    {
        using var fixture = new SqlServerFixture();
        string id;
        using (var setup = new LabApiScenario(fixture))
        {
            id = await setup.Create();
            if (withdrawal) await LabApiScenario.Account(await setup.Move(id, "deposits", "100"), HttpStatusCode.OK, "100.00");
        }
        var barrier = new WriteBarrier();
        using (var first = new LabApiScenario(fixture, services => LabApiScenario.Intercept(services, fixture, barrier)))
        using (var second = new LabApiScenario(fixture, services => LabApiScenario.Intercept(services, fixture, barrier)))
        {
            var answers = await Task.WhenAll(
                first.Move(id, withdrawal ? "withdrawals" : "deposits", withdrawal ? "80" : "10"),
                second.Move(id, withdrawal ? "withdrawals" : "deposits", withdrawal ? "80" : "10"));
            if (withdrawal)
            {
                Assert.Single(answers, x => x.StatusCode == HttpStatusCode.OK);
                var rejected = Assert.Single(answers, x => x.StatusCode == HttpStatusCode.Conflict);
                await LabApiScenario.Error(rejected, HttpStatusCode.Conflict, "insufficient_balance");
                Assert.Equal(2, barrier.Arrivals);
            }
            else
            {
                Assert.All(answers, x => Assert.Equal(HttpStatusCode.OK, x.StatusCode));
                Assert.Equal(3, barrier.Arrivals);
            }
            await first.Find(id, "20.00");
            await second.Find(id, "20.00");
        }
        using var restarted = new LabApiScenario(fixture);
        await restarted.Find(id, "20.00");
    }
}
