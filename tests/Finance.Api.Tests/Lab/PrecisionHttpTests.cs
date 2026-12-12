using System.Net;

namespace Finance.Api.Tests.Lab;

public class PrecisionHttpTests
{
    public static TheoryData<string, string, string> ExactDeposits => new()
    {
        { "0.00", "0.01", "0.01" },
        { "0.99", "0.01", "1.00" },
        { "0.00", "79228162514264337593543950335", "79228162514264337593543950335.00" },
        { "792281625142643375935439503.35", "0.05", "792281625142643375935439503.40" }
    };

    [Theory]
    [MemberData(nameof(ExactDeposits))]
    [Trait("Fronteira", "N01")]
    [Trait("Fronteira", "N02")]
    [Trait("Fronteira", "N04")]
    [Trait("Fronteira", "N11")]
    [Trait("Cenario", "EC-02")]
    public async Task DepositAtExactBoundariesKeepsDigits(string balance, string amount, string expected)
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        var id = await api.Create();
        if (balance != "0.00")
            await LabApiScenario.Account(await api.Move(id, "deposits", balance), HttpStatusCode.OK, balance);
        await LabApiScenario.Account(await api.Move(id, "deposits", amount), HttpStatusCode.OK, expected);
        api.Dispose();
        using var reopened = new LabApiScenario(fixture);
        await reopened.Find(id, expected);
    }

    [Theory]
    [InlineData("79228162514264337593543950335.00", "1", "capacity_exceeded")]
    [InlineData("79228162514264337593543950335.00", "0.01", "capacity_exceeded")]
    [InlineData("792281625142643375935439503.35", "0.01", "insufficient_precision")]
    [Trait("Cenario", "US2-AC05")]
    [Trait("Fronteira", "N05")]
    [Trait("Fronteira", "N06")]
    [Trait("Fronteira", "N10")]
    public async Task DepositWithAnInvalidResultKeepsState(string balance, string amount, string code)
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        var id = await api.Create();
        await LabApiScenario.Account(await api.Move(id, "deposits", balance), HttpStatusCode.OK, balance);
        await LabApiScenario.Error(await api.Move(id, "deposits", amount), HttpStatusCode.UnprocessableEntity, code);
        api.Dispose();
        using var reopened = new LabApiScenario(fixture);
        await reopened.Find(id, balance);
    }

    [Theory]
    [InlineData("10.00", "0.01", "9.99")]
    [InlineData("79228162514264337593543950335.00", "1", "79228162514264337593543950334.00")]
    [InlineData("79228162514264337593543950335.00", "79228162514264337593543950335", "0.00")]
    [Trait("Fronteira", "N03")]
    [Trait("Fronteira", "N08")]
    [Trait("Fronteira", "N09")]
    public async Task WithdrawalAtExactBoundariesKeepsDigits(string balance, string amount, string expected)
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        var id = await api.Create();
        await LabApiScenario.Account(await api.Move(id, "deposits", balance), HttpStatusCode.OK, balance);
        await LabApiScenario.Account(await api.Move(id, "withdrawals", amount), HttpStatusCode.OK, expected);
        api.Dispose();
        using var reopened = new LabApiScenario(fixture);
        await reopened.Find(id, expected);
    }

    [Fact]
    [Trait("Cenario", "US3-AC06")]
    [Trait("Fronteira", "N07")]
    public async Task WithdrawalWithAnInexactResultKeepsState()
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        var id = await api.Create();
        const string maxValue = "79228162514264337593543950335.00";
        await LabApiScenario.Account(await api.Move(id, "deposits", maxValue), HttpStatusCode.OK, maxValue);
        await LabApiScenario.Error(await api.Move(id, "withdrawals", "0.01"), HttpStatusCode.UnprocessableEntity, "insufficient_precision");
        api.Dispose();
        using var reopened = new LabApiScenario(fixture);
        await reopened.Find(id, maxValue);
    }
    [Theory]
    [InlineData("0", "deposits", "0.01", "0.01", true)]
    [InlineData("0.99", "deposits", "0.01", "1.00", true)]
    [InlineData("10", "withdrawals", "0.01", "9.99", true)]
    [InlineData("0", "deposits", "79228162514264337593543950335", "79228162514264337593543950335", true)]
    [InlineData("79228162514264337593543950335", "deposits", "1", "79228162514264337593543950335", false)]
    [InlineData("79228162514264337593543950335", "deposits", "0.01", "79228162514264337593543950335", false)]
    [InlineData("79228162514264337593543950335", "withdrawals", "0.01", "79228162514264337593543950335", false)]
    [InlineData("79228162514264337593543950335", "withdrawals", "1", "79228162514264337593543950334", true)]
    [InlineData("79228162514264337593543950335", "withdrawals", "79228162514264337593543950335", "0", true)]
    [InlineData("792281625142643375935439503.35", "deposits", "0.01", "792281625142643375935439503.35", false)]
    [InlineData("792281625142643375935439503.35", "deposits", "0.05", "792281625142643375935439503.40", true)]
    [InlineData("0", "deposits", "10.005", "0", false)]
    [InlineData("0", "withdrawals", "10.005", "0", false)]
    [InlineData("100", "deposits", "10.005", "100", false)]
    [InlineData("100", "withdrawals", "10.005", "100", false)]
    [InlineData("100", "withdrawals", "10.000", "90", true)]
    public async Task HistoryKeepsBoundariesN01ToN13(string initial, string op, string amount, string expected, bool accepted)
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        var id = await api.Create();
        if (initial != "0") Assert.True((await api.Move(id,"deposits",initial)).IsSuccessStatusCode);
        using var db = fixture.Context();
        var before = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.CountAsync(db.Movements);
        Assert.Equal(accepted, (await api.Move(id,op,amount)).IsSuccessStatusCode);
        var rows = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(db.Movements.OrderBy(x=>x.Sequence));
        Assert.Equal(before+(accepted?1:0), rows.Count);
        var rebuilt=Finance.Domain.Entities.Account.Restore("Ana",0m);
        var culture=System.Globalization.CultureInfo.InvariantCulture;
        foreach(var r in rows) {
            var v=r.AmountWhole+r.AmountCents/100m;
            if(r.Type==1) rebuilt.Deposit(v); else rebuilt.Withdraw(v);
            Assert.Equal(rebuilt.Balance, r.ResultingBalanceWhole+r.ResultingBalanceCents/100m);
        }
        var balance=decimal.Parse(expected,culture);
        Assert.Equal(balance,rebuilt.Balance);
        var statement=await StatementHttpTests.Read(api,$"/api/accounts/{id}/statement");
        Assert.Equal(balance.ToString("F2",culture),statement.GetProperty("positionBalance").GetString());
        if(accepted) Assert.Equal(decimal.Parse(amount,culture).ToString("F2",culture),statement.GetProperty("movements")[0].GetProperty("amount").GetString());
    }}
