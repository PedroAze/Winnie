using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.Options;

namespace Finance.Api.Tests.Pluggy;

public sealed class OpenFinanceOwnershipTests
{
    private sealed record FakeCurrentPerson(Guid Id) : ICurrentPerson;

    [Fact]
    public async Task ListsOnlyTheUsersItemsWithoutExposingOthersTotals()
    {
        var person = new FakeCurrentPerson(Guid.NewGuid());
        var fake = new PluggyFake();
        fake.Items.Add(new("meu", null, null, null, person.Id.ToString()));
        fake.Items.Add(new("outro", null, null, null, Guid.NewGuid().ToString()));
        fake.Items.Add(new("sem-dono", null, null, null));
        var rule = new OpenFinanceOwnership(Options.Create(new PluggyOptions()), person);
        var result = await new OpenFinanceService(fake, person, rule).ListConnectionsAsync(default);
        Assert.Equal(1, result.Total);
        Assert.Equal("meu", Assert.Single(result.Connections).Id);
    }

    [Fact]
    public void LegacyRequiresAdminLinkAndNeverReplacesTheProviderOwner()
    {
        var person = new FakeCurrentPerson(Guid.NewGuid());
        var options = new PluggyOptions();
        options.LegacyItemOwners["legado"] = person.Id;
        var rule = new OpenFinanceOwnership(Options.Create(options), person);
        Assert.True(rule.BelongsToCurrentPerson(new("legado", null, null, null)));
        Assert.False(rule.BelongsToCurrentPerson(new("unknown", null, null, null)));
        Assert.False(rule.BelongsToCurrentPerson(new("legado", null, null, null, Guid.NewGuid().ToString())));
        Assert.False(new OpenFinanceOwnership(Options.Create(options), new FakeCurrentPerson(Guid.Empty))
            .BelongsToCurrentPerson(new("legado", null, null, null)));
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
        await foreach (var _ in PluggyTransactionReader.ReadAllAsync(fake, "conta", default)) { }
        Assert.Equal(25, calls);
    }

    [Fact]
    public async Task RepeatedCursorFailsWithoutInfiniteLoop()
    {
        var fake = new PluggyFake { Transactions = (_, _) => new(0, [], "repetido") };
        await Assert.ThrowsAsync<PluggyDependencyException>(async () =>
        {
            await foreach (var _ in PluggyTransactionReader.ReadAllAsync(fake, "conta", default)) { }
        });
    }
}
