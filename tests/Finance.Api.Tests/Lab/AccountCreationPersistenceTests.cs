using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests.Lab;
public class AccountCreationPersistenceTests
{
    [Fact]
    [Trait("Cenario", "003-US1-AC02")]
    public async Task NamesakesAndUnicodePersistWithoutTruncation()
    {
        using var fixture = new SqlServerFixture();
        var holder = "Ána  " + new string('ç', 5000);
        string first, second;
        using (var api = new LabApiScenario(fixture))
        {
            first = await api.Create(holder);
            second = await api.Create(holder);
            Assert.NotEqual(first, second);
            using var db = fixture.Context();
            var row = await db.Accounts.SingleAsync(x => x.Id == Guid.Parse(first));
            Assert.Equal(0m, row.ReferenceBalanceWhole);
            Assert.Equal(0, row.ReferenceBalanceCents);
            Assert.False(row.PartialHistory);
            Assert.Equal(0, row.LastSequence);
            Assert.NotEqual(default, row.TrackingStartedAt);
            Assert.Equal(TimeSpan.Zero, row.TrackingStartedAt.Offset);
        }
        using var reopened = new LabApiScenario(fixture);
        await reopened.Find(first, "0.00", holder);
        await reopened.Find(second, "0.00", holder);
    }
    [Fact]
    [Trait("Cenario", "003-US1-AC03")]
    [Trait("Cenario", "003-US1-AC04")]
    public async Task RejectionAndNotFoundCreateNoRows()
    {
        using var fixture = new SqlServerFixture();
        using (var api = new LabApiScenario(fixture))
        {
            await LabApiScenario.Error(await api.Post("/api/contas", "{\"titular\":\"   \"}"),
                HttpStatusCode.BadRequest, "titular_invalido");
            await LabApiScenario.Error(await api.Client.GetAsync("/api/contas/" + Guid.NewGuid()),
                HttpStatusCode.NotFound, "conta_nao_encontrada");
        }
        using var db = fixture.Context();
        Assert.Equal(0, await db.Accounts.CountAsync());
    }
}
