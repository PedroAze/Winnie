using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Finance.Api.Tests.Lab;
public class PersistenceConcurrencyTests
{
    private sealed class ContinuousConflict(SqlServerFixture fixture) : SaveChangesInterceptor
    {
        public int Attempts;
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref Attempts);
            using var concurrent = fixture.Context();
            await concurrent.Database.ExecuteSqlRawAsync("UPDATE dbo.Accounts SET Holder = Holder", cancellationToken);
            return result;
        }
    }
    [Fact]
    [Trait("Cenario", "003-US3-AC03")]
    [Trait("Cenario", "003-US3-AC04")]
    public async Task IntentionalRepeatIsNeitherDeduplicatedNorAffectsANamesake()
    {
        using var fixture = new SqlServerFixture();
        string id, other;
        using (var first = new LabApiScenario(fixture))
        using (var second = new LabApiScenario(fixture))
        {
            id = await first.Create();
            other = await second.Create();
            await LabApiScenario.Account(await first.Move(id, "depositos", "10"), HttpStatusCode.OK, "10.00");
            await LabApiScenario.Account(await second.Move(id, "depositos", "10"), HttpStatusCode.OK, "20.00");
            await second.Find(other, "0.00");
            await first.Find(id, "20.00");
        }
        using var restarted = new LabApiScenario(fixture);
        await restarted.Find(id, "20.00");
        await restarted.Find(other, "0.00");
    }
    [Fact]
    [Trait("Cenario", "003-EC-04")]
    public async Task FiveConfirmedConflictsCauseAnOperationalFailure()
    {
        using var fixture = new SqlServerFixture();
        string id;
        using (var setup = new LabApiScenario(fixture)) id = await setup.Create();
        var conflicts = new ContinuousConflict(fixture);
        using (var api = new LabApiScenario(fixture, services => LabApiScenario.Intercept(services, fixture, conflicts)))
            await LabApiScenario.Error(await api.Move(id, "depositos", "10"),
                HttpStatusCode.ServiceUnavailable, "concorrencia_persistente");
        Assert.Equal(5, conflicts.Attempts);
        using var accountQuery = new LabApiScenario(fixture);
        await accountQuery.Find(id, "0.00");
    }
}
