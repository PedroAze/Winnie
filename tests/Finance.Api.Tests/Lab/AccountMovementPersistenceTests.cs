using System.Net;
namespace Finance.Api.Tests.Lab;
public class AccountMovementPersistenceTests
{
    [Fact]
    [Trait("Cenario", "003-US2-AC01")]
    [Trait("Cenario", "003-US2-AC03")]
    public async Task ConfirmedMovementsSurviveARestart()
    {
        using var fixture = new SqlServerFixture();
        string id;
        using (var api = new LabApiScenario(fixture))
        {
            id = await api.Create();
            await LabApiScenario.Account(await api.Move(id, "deposits", "100"), HttpStatusCode.OK, "100.00");
            await LabApiScenario.Account(await api.Move(id, "deposits", "25.50"), HttpStatusCode.OK, "125.50");
            await LabApiScenario.Error(await api.Move(id, "withdrawals", "200"), HttpStatusCode.Conflict, "insufficient_balance");
            await LabApiScenario.Account(await api.Move(id, "withdrawals", "40"), HttpStatusCode.OK, "85.50");
        }
        using (var api = new LabApiScenario(fixture))
        {
            await api.Find(id, "85.50");
            await LabApiScenario.Account(await api.Move(id, "withdrawals", "85.50"), HttpStatusCode.OK, "0.00");
        }
        using var reopened = new LabApiScenario(fixture);
        await reopened.Find(id, "0.00");
    }

    public static IEnumerable<object[]> Rejections =>
        from balance in new[] { "0.00", "100.00" }
        from operation in new[] { "deposits", "withdrawals" }
        from amount in new[] { "0", "-10", "0.001", "10.005" }
        select new object[] { balance, operation, amount };

    [Theory]
    [MemberData(nameof(Rejections))]
    [Trait("Cenario", "003-US2-AC02")]
    [Trait("Fronteira", "N12")]
    public async Task RejectionKeepsThePersistedState(string balance, string operation, string amount)
    {
        using var fixture = new SqlServerFixture();
        string id;
        using (var api = new LabApiScenario(fixture))
        {
            id = await api.Create();
            if (balance != "0.00") await LabApiScenario.Account(await api.Move(id, "deposits", balance), HttpStatusCode.OK, balance);
            await LabApiScenario.Error(await api.Move(id, operation, amount), HttpStatusCode.BadRequest, "invalid_amount");
        }
        using var reopened = new LabApiScenario(fixture);
        await reopened.Find(id, balance);
    }
    [Fact]
    [Trait("Fronteira", "N13")]
    public async Task FractionalZerosDoNotChangeTheAmount()
    {
        using var fixture = new SqlServerFixture();
        string id;
        using (var api = new LabApiScenario(fixture))
        {
            id = await api.Create();
            await LabApiScenario.Account(await api.Move(id, "deposits", "100"), HttpStatusCode.OK, "100.00");
            await LabApiScenario.Account(await api.Move(id, "withdrawals", "10.000"), HttpStatusCode.OK, "90.00");
        }
        using var reopened = new LabApiScenario(fixture);
        await reopened.Find(id, "90.00");
    }
}
