using System.Net;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests.Lab;
public class StatementRecordTests
{
    [Fact]
    public async Task RecordsOnlyConfirmedAndKeepsThemAfterRestart()
    {
        using var fixture = new SqlServerFixture();
        string id;
        using (var api = new LabApiScenario(fixture))
        {
            id = await api.Create();
            await LabApiScenario.Account(await api.Move(id, "depositos", "100"), HttpStatusCode.OK, "100.00");
            await LabApiScenario.Account(await api.Move(id, "saques", "40"), HttpStatusCode.OK, "60.00");
            await LabApiScenario.Error(await api.Move(id, "saques", "100"), HttpStatusCode.Conflict, "saldo_insuficiente");
            foreach (var op in new[] { "depositos", "saques" })
                foreach (var amount in new[] { "0", "-1", "10.005" })
                    await LabApiScenario.Error(await api.Move(id, op, amount), HttpStatusCode.BadRequest, "valor_invalido");
        }
        using var db = fixture.Context();
        var rows = await db.Movements.AsNoTracking().OrderBy(x => x.Sequence).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.Equal(new byte[] { 1, 2 }, rows.Select(x => x.Type));
        Assert.Equal(new decimal[] { 100, 40 }, rows.Select(x => x.AmountWhole));
        Assert.Equal(new decimal[] { 100, 60 }, rows.Select(x => x.ResultingBalanceWhole));
        Assert.All(rows, x => { Assert.NotEqual(Guid.Empty,x.Id); Assert.NotEqual(default,x.OccurredAt); Assert.Equal(TimeSpan.Zero,x.OccurredAt.Offset); });
        using var restarted = new LabApiScenario(fixture);
        await restarted.Find(id, "60.00");
        var after = await db.Movements.AsNoTracking().OrderBy(x => x.Sequence).ToListAsync();
        Assert.Equal(rows.Select(x => (x.Id,x.OccurredAt,x.Sequence)), after.Select(x => (x.Id,x.OccurredAt,x.Sequence)));
        await restarted.Move(id,"depositos","10");
        await restarted.Move(id,"depositos","10");
        Assert.Equal(4, await db.Movements.CountAsync());
        Assert.Equal(4, await db.Movements.Select(x => x.Id).Distinct().CountAsync());
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await restarted.Client.DeleteAsync("/api/contas/"+id)).StatusCode);
        Assert.Equal(4, await db.Movements.CountAsync());
    }
}
