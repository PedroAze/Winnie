using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Tests.Assistant;

public sealed class AssistantPersistenceTests
{
    private const string PostgreSql = "Host=localhost;Port=5432;Database=finance_assistente;Username=finance_local;Password=teste";

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("PostgreSql")]
    public void UsesPostgreSqlWithOrWithoutDeclaredProvider(string? provider)
    {
        var persistence = AssistantDatabaseConfiguration.Create(PostgreSql, provider);

        Assert.Equal("finance_assistente", persistence.DatabaseName);
    }

    // An old configuration pointing at SQL Server must not be ignored silently.
    [Fact]
    public void OldSqlServerConfigurationFailsExplainingWhatChanged()
    {
        var error = Assert.Throws<InvalidOperationException>(() => AssistantDatabaseConfiguration.Create(
            "Server=.\\SQLEXPRESS;Database=FinanceAssistente;Integrated Security=True", "SqlServer"));

        Assert.Contains("only PostgreSQL", error.Message);
    }

    [Fact]
    public void RejectsUnknownProviderName()
    {
        Assert.Throws<InvalidOperationException>(() => AssistantDatabaseConfiguration.Create(PostgreSql, "OutroBanco"));
    }

    [Theory]
    [InlineData("postgres")]
    [InlineData("template1")]
    [InlineData("FinanceEstudos")]
    public void RejectsReservedOrLabDatabase(string fixture)
    {
        Assert.Throws<InvalidOperationException>(() => AssistantDatabaseConfiguration.Create(
            $"Host=localhost;Database={fixture};Username=x;Password=x", null));
    }

    // The personal database already has this migration applied; changing its ID would make EF try to recreate everything.
    [Fact]
    public void MigrationHistoryKeepsTheIdAlreadyAppliedToExistingDatabases()
    {
        using var db = new AssistantDbContext(new DbContextOptionsBuilder<AssistantDbContext>()
            .UseNpgsql("Host=localhost;Database=finance_verificacao").Options);

        var migrations = db.Database.GetMigrations();

        Assert.Equal("20261023141750_CriarAssistentePostgreSql", migrations.First());
    }
}
