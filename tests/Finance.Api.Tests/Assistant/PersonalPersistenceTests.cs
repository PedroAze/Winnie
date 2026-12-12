using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Assistant.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Tests.Assistant;

public class PersonalPersistenceTests
{
    [Theory]
    [InlineData("79228162514264337593543950335")]
    [InlineData("10000000000000000000000000.01")]
    [InlineData("0.01")]
    public async Task PersonalMigrationKeepsMaxAmountAndFkRejectsCrossLink(string text)
    {
        using var fixture = new AssistantFixture();
        await using var db = new AssistantDbContext(new DbContextOptionsBuilder<AssistantDbContext>().UseNpgsql(fixture.ConnectionString).Options);
        var a = new ApplicationUser { UserName = "a", NormalizedUserName = "A" };
        var b = new ApplicationUser { UserName = "b", NormalizedUserName = "B" };
        db.Users.AddRange(a, b);
        db.People.AddRange(new Person(a.Id, "Ana"), new Person(b.Id, "Bia"));
        var installation = new Installation(Guid.NewGuid(), a.Id);
        db.Installations.Add(installation);
        var obs = new CapturedNotification(Guid.NewGuid(), a.Id, installation.Id, Guid.NewGuid(), "itau", "fixture.sintetica", fixture.Clock.GetUtcNow(), fixture.Clock.GetUtcNow(), "hmac-fixture");
        obs.AwaitReview("formato_nao_validado");
        db.CapturedNotifications.Add(obs);
        var movement = obs.Confirm(new(decimal.Parse(text, System.Globalization.CultureInfo.InvariantCulture), "BRL", "outflow", new DateOnly(2026, 10, 3)), fixture.Clock.GetUtcNow());
        db.PersonalTransactions.Add(PersonalTransactionRecord.From(movement));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var saved = await db.PersonalTransactions.IgnoreQueryFilters().SingleAsync();
        Assert.Equal(text, saved.ToDomain().Amount.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Assert.NotEmpty(saved.Version);
        saved.PersonId = b.Id;
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        db.ChangeTracker.Clear();
        Assert.Equal(a.Id, (await db.PersonalTransactions.IgnoreQueryFilters().SingleAsync()).PersonId);
        Assert.Empty(await db.PersonalTransactions.ToListAsync()); // No authenticated person: no records.
    }
}
