using System.Net;

namespace Finance.Api.Tests.Lab;

public class AccountMovementHttpTests
{
    [Fact]
    [Trait("Cenario", "US2-AC01")]
    public async Task DepositAccumulatesAndTheBalanceCanBeQueried()
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Account(await api.Move(id, "deposits", "100.00"), HttpStatusCode.OK, "100.00");
        await api.Find(id, "100.00");
        await LabApiScenario.Account(await api.Move(id, "deposits", "25.50"), HttpStatusCode.OK, "125.50");
        await api.Find(id, "125.50");
    }

    public static TheoryData<string, string> InvalidDeposits => new()
    {
        { "0.00", "0" }, { "0.00", "-10" }, { "0.00", "0.001" }, { "0.00", "10.005" },
        { "100.00", "0" }, { "100.00", "-10" }, { "100.00", "0.001" }, { "100.00", "10.005" }
    };

    [Theory]
    [MemberData(nameof(InvalidDeposits))]
    [Trait("Cenario", "US2-AC02")]
    [Trait("Fronteira", "N12")]
    public async Task InvalidDepositKeepsState(string balance, string amount)
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        if (balance != "0.00")
            await LabApiScenario.Account(await api.Move(id, "deposits", balance), HttpStatusCode.OK, balance);
        await LabApiScenario.Error(await api.Move(id, "deposits", amount), HttpStatusCode.BadRequest, "invalid_amount");
        await api.Find(id, balance);
    }

    [Fact]
    [Trait("Cenario", "US2-AC03")]
    public async Task DepositDecimalsAndTrailingZerosAreExact()
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Account(await api.Move(id, "deposits", "0.10"), HttpStatusCode.OK, "0.10");
        await LabApiScenario.Account(await api.Move(id, "deposits", "0.20"), HttpStatusCode.OK, "0.30");
        var other = await api.Create();
        await LabApiScenario.Account(await api.Move(other, "deposits", "00010.000"), HttpStatusCode.OK, "10.00");
    }

    [Fact]
    [Trait("Cenario", "US2-AC04")]
    public async Task DepositOnANamesakeDoesNotChangeTheOtherAccount()
    {
        using var api = new LabApiScenario();
        var first = await api.Create();
        var second = await api.Create();
        await LabApiScenario.Account(await api.Move(first, "deposits", "50.00"), HttpStatusCode.OK, "50.00");
        await api.Find(second, "0.00");
    }

    [Fact]
    [Trait("Cenario", "US2-AC06")]
    public async Task DepositToAMissingAccountDoesNotCreateIt()
    {
        using var api = new LabApiScenario();
        var id = Guid.NewGuid().ToString("D");
        await LabApiScenario.Error(await api.Move(id, "deposits", "10"), HttpStatusCode.NotFound, "account_not_found");
        await LabApiScenario.Error(await api.Client.GetAsync("/api/accounts/" + id), HttpStatusCode.NotFound, "account_not_found");
    }

    [Fact]
    [Trait("Cenario", "EC-05")]
    public async Task TwoEqualDepositRequestsAreTwoOperations()
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Account(await api.Move(id, "deposits", "10"), HttpStatusCode.OK, "10.00");
        await LabApiScenario.Account(await api.Move(id, "deposits", "10"), HttpStatusCode.OK, "20.00");
        await api.Find(id, "20.00");
    }

    [Fact]
    [Trait("Cenario", "US3-AC01")]
    public async Task PartialAndFullWithdrawalsUpdateTheBalance()
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Account(await api.Move(id, "deposits", "100"), HttpStatusCode.OK, "100.00");
        await LabApiScenario.Account(await api.Move(id, "withdrawals", "40"), HttpStatusCode.OK, "60.00");
        await api.Find(id, "60.00");
        await LabApiScenario.Account(await api.Move(id, "withdrawals", "60"), HttpStatusCode.OK, "0.00");
        await api.Find(id, "0.00");
    }

    [Theory]
    [InlineData("0.00", "0.01")]
    [InlineData("100.00", "100.01")]
    [Trait("Cenario", "US3-AC02")]
    public async Task WithdrawalWithInsufficientBalanceKeepsState(string balance, string amount)
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        if (balance != "0.00")
            await LabApiScenario.Account(await api.Move(id, "deposits", balance), HttpStatusCode.OK, balance);
        await LabApiScenario.Error(await api.Move(id, "withdrawals", amount), HttpStatusCode.Conflict, "insufficient_balance");
        await api.Find(id, balance);
    }

    [Theory]
    [MemberData(nameof(InvalidDeposits))]
    [Trait("Cenario", "US3-AC03")]
    [Trait("Fronteira", "N12")]
    public async Task InvalidWithdrawalTakesPrecedenceOverAvailability(string balance, string amount)
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        if (balance != "0.00")
            await LabApiScenario.Account(await api.Move(id, "deposits", balance), HttpStatusCode.OK, balance);
        await LabApiScenario.Error(await api.Move(id, "withdrawals", amount), HttpStatusCode.BadRequest, "invalid_amount");
        await api.Find(id, balance);
    }

    [Fact]
    [Trait("Cenario", "US3-AC04")]
    public async Task WithdrawalAfterARejectionUsesTheKeptBalance()
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Account(await api.Move(id, "deposits", "100"), HttpStatusCode.OK, "100.00");
        await LabApiScenario.Account(await api.Move(id, "deposits", "25.50"), HttpStatusCode.OK, "125.50");
        await LabApiScenario.Error(await api.Move(id, "withdrawals", "200"), HttpStatusCode.Conflict, "insufficient_balance");
        await api.Find(id, "125.50");
        await LabApiScenario.Account(await api.Move(id, "withdrawals", "40"), HttpStatusCode.OK, "85.50");
        await api.Find(id, "85.50");
    }

    [Theory]
    [InlineData("100.00", "10.000", "90.00")]
    [InlineData("25.50", "0.01", "25.49")]
    [Trait("Cenario", "US3-AC05")]
    [Trait("Fronteira", "N13")]
    public async Task WithdrawalCentsAndTrailingZerosAreExact(string balance, string amount, string expected)
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Account(await api.Move(id, "deposits", balance), HttpStatusCode.OK, balance);
        await LabApiScenario.Account(await api.Move(id, "withdrawals", amount), HttpStatusCode.OK, expected);
        await api.Find(id, expected);
    }

    [Fact]
    [Trait("Cenario", "US3-AC07")]
    public async Task WithdrawalFromAMissingAccountDoesNotAffectAnother()
    {
        using var api = new LabApiScenario();
        var existing = await api.Create();
        var missing = Guid.NewGuid().ToString("D");
        await LabApiScenario.Error(await api.Move(missing, "withdrawals", "10"), HttpStatusCode.NotFound, "account_not_found");
        await LabApiScenario.Error(await api.Client.GetAsync("/api/accounts/" + missing), HttpStatusCode.NotFound, "account_not_found");
        await api.Find(existing, "0.00");
    }
}
