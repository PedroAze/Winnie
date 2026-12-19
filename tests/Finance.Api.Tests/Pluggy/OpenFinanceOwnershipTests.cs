using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.OpenFinance;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.Options;

namespace Finance.Api.Tests.Pluggy;

// The ownership rule and the page reader are neutral (spec 022); these tests drive them through
// the Pluggy adapter, so the legacy-owner cases still cover the configuration that feeds them.
public sealed class OpenFinanceOwnershipTests
{
    private sealed record FakeCurrentPerson(Guid Id) : ICurrentPerson;

    private static PluggyProvider Provider(PluggyFake fake, PluggyOptions? options = null) =>
        new(fake, Options.Create(options ?? new PluggyOptions()));

    [Fact]
    public async Task ListsOnlyTheUsersItemsWithoutExposingOthersTotals()
    {
        var person = new FakeCurrentPerson(Guid.NewGuid());
        var fake = new PluggyFake();
        fake.Items.Add(new("meu", null, null, null, person.Id.ToString()));
        fake.Items.Add(new("outro", null, null, null, Guid.NewGuid().ToString()));
        fake.Items.Add(new("sem-dono", null, null, null));
        var result = await new OpenFinanceService(Provider(fake), person, new OpenFinanceOwnership(person)).ListConnectionsAsync(default);
        Assert.Equal(1, result.Total);
        Assert.Equal("meu", Assert.Single(result.Connections).Id);
        Assert.Equal("MeuPluggy", result.Connections[0].Origin);
    }

    [Fact]
    public async Task LegacyRequiresAdminLinkAndNeverReplacesTheProviderOwner()
    {
        var person = new FakeCurrentPerson(Guid.NewGuid());
        var options = new PluggyOptions();
        options.LegacyItemOwners["legado"] = person.Id;
        options.LegacyItemOwners["legado-com-dono"] = person.Id;
        var fake = new PluggyFake();
        fake.Items.Add(new("legado", null, null, null));
        fake.Items.Add(new("unknown", null, null, null));
        fake.Items.Add(new("legado-com-dono", null, null, null, Guid.NewGuid().ToString()));
        var provider = Provider(fake, options);
        var rule = new OpenFinanceOwnership(person);

        Assert.True(rule.BelongsToCurrentPerson(await provider.GetConnectionAsync("legado", default)));
        Assert.False(rule.BelongsToCurrentPerson(await provider.GetConnectionAsync("unknown", default)));
        Assert.False(rule.BelongsToCurrentPerson(await provider.GetConnectionAsync("legado-com-dono", default)));
        Assert.False(new OpenFinanceOwnership(new FakeCurrentPerson(Guid.Empty))
            .BelongsToCurrentPerson(await provider.GetConnectionAsync("legado", default)));
    }

    [Fact]
    public async Task ReadsMoreThan20PagesAndAcceptsAnEmptyPageWithContinuation()
    {
        var calls = 0;
        var fake = new PluggyFake { Transactions = (_, cursor) =>
        {
            var page = cursor is null ? 0 : int.Parse(cursor);
            calls++;
            return new(0, [], page < 24 ? (page + 1).ToString() : null);
        }};
        await foreach (var _ in ProviderTransactionReader.ReadAllAsync(Provider(fake), "conta", default)) { }
        Assert.Equal(25, calls);
    }

    [Fact]
    public async Task RepeatedCursorFailsWithoutInfiniteLoop()
    {
        var fake = new PluggyFake { Transactions = (_, _) => new(0, [], "repetido") };
        await Assert.ThrowsAsync<OpenFinanceProviderException>(async () =>
        {
            await foreach (var _ in ProviderTransactionReader.ReadAllAsync(Provider(fake), "conta", default)) { }
        });
    }
}
