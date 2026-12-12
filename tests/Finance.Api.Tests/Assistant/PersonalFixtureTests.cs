using System.Net;
using Npgsql;

namespace Finance.Api.Tests.Assistant;

public class PersonalFixtureTests
{
    [Fact]
    public async Task OwnDatabaseNeitherUsesOldSchemaNorCleansAnotherCatalog()
    {
        using var fixture = new AssistantFixture(migrate: false);
        Assert.Throws<InvalidOperationException>(() => fixture.ValidateOwnership("FinanceEstudos"));
        Assert.Throws<InvalidOperationException>(() => fixture.ValidateOwnership("FinanceAssistente"));
        Assert.NotEqual(fixture.PersonA.Email, fixture.PersonB.Email);
        using var connection = new NpgsqlConnection(fixture.ConnectionString);
        await connection.OpenAsync();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public'";
        Assert.Equal(0L, (long)(await command.ExecuteScalarAsync())!);
        using var api = new AssistantApiScenario(fixture);
        Assert.Equal(HttpStatusCode.NotFound, (await api.Client.GetAsync("/api/accounts")).StatusCode);
    }

    [Fact]
    public async Task MailboxAndClockAreNotSharedBetweenScenarios()
    {
        var first = new TestMailbox();
        var second = new TestMailbox();
        var sender = new TestEmailSender<object>(first);
        await sender.SendConfirmationLinkAsync(new object(), "a@example.test", "https://example.test/confirmacao");
        Assert.Single(first.Read("a@example.test", "confirmacao"));
        Assert.Empty(first.Read("b@example.test", "confirmacao"));
        Assert.Empty(second.Read("a@example.test", "confirmacao"));
        var clock = new TestClock();
        var other = new TestClock();
        clock.Advance(TimeSpan.FromMinutes(31));
        Assert.Equal(TimeSpan.FromMinutes(31), clock.GetUtcNow() - other.GetUtcNow());
    }
}
