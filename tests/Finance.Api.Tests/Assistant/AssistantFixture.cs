using Finance.Infrastructure.Assistant;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Collections.Concurrent;

namespace Finance.Api.Tests.Assistant;

internal interface IAssistantFixture
{
    string ConnectionString { get; }
    TestClock Clock { get; }
    TestMailbox Emails { get; }
}

// Each scenario gets its own throwaway PostgreSQL database; the personal database is never used.
internal sealed class AssistantFixture : IDisposable, IAssistantFixture
{
    private readonly NpgsqlConnectionStringBuilder _admin;
    private bool _created;
    public string DatabaseName { get; } = "finance_tests_" + Guid.NewGuid().ToString("N");
    public string ConnectionString { get; }
    public TestClock Clock { get; } = new();
    public TestMailbox Emails { get; } = new();
    public TestPerson PersonA { get; } = TestPerson.New();
    public TestPerson PersonB { get; } = TestPerson.New();

    public AssistantFixture(bool migrate = true)
    {
        var origin = Environment.GetEnvironmentVariable("FINANCE_TEST_POSTGRES")
            ?? throw new InvalidOperationException("Set FINANCE_TEST_POSTGRES to run the assistant tests against a local PostgreSQL.");
        _admin = new NpgsqlConnectionStringBuilder(origin) { Database = "postgres", Pooling = false };
        ConnectionString = new NpgsqlConnectionStringBuilder(origin) { Database = DatabaseName, Pooling = false }.ConnectionString;

        using var connection = new NpgsqlConnection(_admin.ConnectionString);
        connection.Open();
        using var command = new NpgsqlCommand($"CREATE DATABASE \"{DatabaseName}\"", connection);
        command.ExecuteNonQuery();
        _created = true;
        if (migrate)
        {
            try
            {
                using var db = MigrationContext();
                db.Database.Migrate();
            }
            catch
            {
                Dispose();
                throw;
            }
        }
    }

    private AssistantDbContext MigrationContext() => Context();

    public AssistantDbContext Context() => new(
        new DbContextOptionsBuilder<AssistantDbContext>().UseNpgsql(ConnectionString).Options);

    public void ValidateOwnership(string database)
    {
        if (!_created || !string.Equals(database, DatabaseName, StringComparison.Ordinal)
            || !database.StartsWith("finance_tests_", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The fixture may only drop the PostgreSQL database it created.");
        }
    }

    public void Dispose()
    {
        if (!_created) return;
        ValidateOwnership(DatabaseName);
        using var connection = new NpgsqlConnection(_admin.ConnectionString);
        connection.Open();
        using var command = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{DatabaseName}\" WITH (FORCE)", connection);
        command.ExecuteNonQuery();
        _created = false;
    }
}

internal sealed record TestPerson(string Email, string Password)
{
    public static TestPerson New() => new($"pessoa-{Guid.NewGuid():N}@example.test", "Teste!" + Guid.NewGuid().ToString("N") + "Aa1");
}

internal sealed class TestClock : TimeProvider
{
    private DateTimeOffset _utcNow = new(2026, 10, 3, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => _utcNow;
    public void Advance(TimeSpan time)
    {
        if (time < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(time));
        _utcNow += time;
    }
}

internal sealed class TestMailbox
{
    private readonly ConcurrentQueue<(string Email, string Purpose, string Content)> _messages = new();
    public void Receive(string email, string purpose, string content) => _messages.Enqueue((email, purpose, content));
    public string[] Read(string email, string purpose) => _messages
        .Where(m => m.Email == email && m.Purpose == purpose).Select(m => m.Content).ToArray();
}

internal sealed class TestEmailSender<TUser>(TestMailbox mailbox) : IEmailSender<TUser> where TUser : class
{
    public Task SendConfirmationLinkAsync(TUser user, string email, string confirmationLink)
    { mailbox.Receive(email, "confirmacao", confirmationLink); return Task.CompletedTask; }
    public Task SendPasswordResetLinkAsync(TUser user, string email, string resetLink)
    { mailbox.Receive(email, "recuperacao-link", resetLink); return Task.CompletedTask; }
    public Task SendPasswordResetCodeAsync(TUser user, string email, string resetCode)
    { mailbox.Receive(email, "recuperacao-codigo", resetCode); return Task.CompletedTask; }
}
