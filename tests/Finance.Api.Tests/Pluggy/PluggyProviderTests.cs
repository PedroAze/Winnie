using System.Net;
using Finance.Infrastructure.OpenFinance;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.Options;

namespace Finance.Api.Tests.Pluggy;

public sealed class PluggyProviderTests
{
    private static PluggyProvider Provider(PluggyFake fake, PluggyOptions? options = null) =>
        new(fake, Options.Create(options ?? new PluggyOptions()));

    [Fact]
    public async Task AnItemBecomesAConnectionWithTheConnectorAsInstitution()
    {
        var updated = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
        var owner = Guid.NewGuid().ToString();
        var fake = new PluggyFake();
        fake.Items.Add(new("item-1", new PluggyConnector("Banco Teste"), "UPDATED", updated, owner));

        var connection = await Provider(fake).GetConnectionAsync("item-1", default);

        Assert.Equal(new ProviderConnection("item-1", "Banco Teste", "UPDATED", updated, owner), connection);
    }

    [Fact]
    public async Task AccountsKeepEveryFieldTheSyncSaves()
    {
        var fake = new PluggyFake();
        fake.Accounts.Add(new("acc-1", "CREDIT", "CREDIT_CARD", "1234", "Cartão", "Platinum", -300m, "item-1", "BRL"));
        fake.Accounts.Add(new("acc-2", "BANK", null, null, null, null, null, "item-2", null));

        var accounts = await Provider(fake).ListAccountsAsync("item-1", default);

        Assert.Equal(new ProviderAccount("acc-1", "item-1", "CREDIT", "CREDIT_CARD", "1234", "Cartão", "Platinum", -300m, "BRL"),
            Assert.Single(accounts));
    }

    [Fact]
    public async Task TransactionsKeepTheSignAndTheCursor()
    {
        var date = new DateTimeOffset(2026, 12, 2, 0, 0, 0, TimeSpan.Zero);
        var fake = new PluggyFake
        {
            Transactions = (account, cursor) => new(1,
                [new("t-1", account, date, "Mercado", -50.25m, "BRL", "POSTED", "DEBIT")], cursor is null ? "next" : null),
        };

        var page = await Provider(fake).ListTransactionsAsync("acc-1", null, default);

        Assert.Equal("next", page.NextCursor);
        Assert.Equal(new ProviderTransaction("t-1", "acc-1", date, "Mercado", -50.25m, "BRL", "POSTED", "DEBIT"), Assert.Single(page.Items));
    }

    [Fact]
    public async Task TheConnectTokenIsBoundToThePerson()
    {
        Assert.Equal("fake", await Provider(new PluggyFake()).CreateConnectTokenAsync(Guid.NewGuid(), default));
    }

    [Theory]
    [InlineData(null, "legacy")]          // no link at Pluggy: the administrator's list decides
    [InlineData("", "legacy")]
    [InlineData("not-a-guid", "explicit")] // a broken explicit link is kept, so ownership fails closed
    public async Task TheOwnerComesFromPluggyAndOnlyThenFromTheLegacyList(string? clientUserId, string expected)
    {
        var legacy = Guid.NewGuid();
        var options = new PluggyOptions();
        options.LegacyItemOwners["item-1"] = legacy;
        var fake = new PluggyFake();
        fake.Items.Add(new("item-1", null, null, null, clientUserId));

        var connection = await Provider(fake, options).GetConnectionAsync("item-1", default);

        Assert.Equal(expected == "legacy" ? legacy.ToString() : clientUserId, connection.OwnerId);
    }

    [Fact]
    public async Task WithoutAnyLinkTheOwnerIsUnknown()
    {
        var fake = new PluggyFake();
        fake.Items.Add(new("item-1", null, null, null));

        Assert.Null((await Provider(fake).GetConnectionAsync("item-1", default)).OwnerId);
    }

    [Fact]
    public async Task APluggyFailureBecomesAProviderFailureWithItsDetails()
    {
        var inner = new PluggyDependencyException("down", null, HttpStatusCode.BadGateway, "get item");
        var fake = new ThrowingPluggy(inner);

        var failure = await Assert.ThrowsAsync<OpenFinanceProviderException>(() => Provider(fake.Inner).GetConnectionAsync("x", default));

        Assert.Equal(HttpStatusCode.BadGateway, failure.ProviderStatusCode);
        Assert.Equal("get item", failure.Operation);
        Assert.Same(inner, failure.InnerException);
    }

    private sealed class ThrowingPluggy(PluggyDependencyException failure)
    {
        public PluggyFake Inner { get; } = new() { Unavailable = true, Failure = failure };
    }
}
