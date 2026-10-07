using Finance.Mobile.Core.Apresentacao;

namespace Finance.Mobile.Core.Tests;

public sealed class DashboardModelsTests
{
    [Fact]
    public void AggregatorSeparatesAccountsCardsAndCurrencies()
    {
        var items = new[]
        {
            new AccountSummary("Nubank", "BANK", "Conta", "1234", 100m, "BRL", null),
            new AccountSummary("Nubank", "CREDIT", "Cartão", "5678", 20m, "BRL", null),
            new AccountSummary("Broker", "BANK", "Conta dólar", "9999", 5m, "USD", null)
        };

        var snapshot = DashboardAggregator.Create(items, 2, SyncState.Available, null);

        Assert.Equal(2, snapshot.Accounts.Count);
        Assert.Single(snapshot.Cards);
        Assert.Equal(2, snapshot.Totals.Count);
        Assert.Equal(2, snapshot.Pending.Total);
    }

    [Theory]
    [InlineData("123456", "•••• 3456")]
    [InlineData("1234", "1234")]
    [InlineData(null, "não informado")]
    public void MaskKeepsOnlySafeSuffix(string? value, string expected)
        => Assert.Equal(expected, DashboardAggregator.Mask(value));
}
