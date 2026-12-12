using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Finance.Infrastructure.Assistant;

/// <summary>A validated connection to the assistant's PostgreSQL database.</summary>
public sealed record AssistantDatabase(string ConnectionString, string DatabaseName)
{
    public void Configure(DbContextOptionsBuilder options) => options.UseNpgsql(ConnectionString);
}

public static class AssistantDatabaseConfiguration
{
    // The study lab lives in FinanceEstudos; the others are PostgreSQL system catalogs.
    private static readonly string[] ReservedDatabases =
        ["FinanceEstudos", "postgres", "template0", "template1"];

    public static AssistantDatabase Create(IConfiguration configuration) =>
        Create(configuration.GetConnectionString("Assistente"), configuration["Assistente:Banco:Provedor"]);

    /// <param name="providerName">
    /// Optional, and only "PostgreSql" is accepted. It is still read so that an old
    /// configuration with "SqlServer" fails at startup instead of being silently ignored.
    /// </param>
    public static AssistantDatabase Create(string? connectionString, string? providerName)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configure ConnectionStrings:Assistente to use the personal mode.");

        EnsurePostgreSql(providerName);

        try
        {
            var databaseName = new NpgsqlConnectionStringBuilder(connectionString).Database;
            if (string.IsNullOrWhiteSpace(databaseName) || ReservedDatabases.Contains(databaseName, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("Use a separate personal database.");

            return new(connectionString, databaseName);
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException("The personal database configuration is invalid. Inform host and database.");
        }
    }

    public static AssistantDatabase CreateForMigrations() => Create(
        Environment.GetEnvironmentVariable("ConnectionStrings__Assistente"),
        Environment.GetEnvironmentVariable("Assistente__Banco__Provedor"));

    private static void EnsurePostgreSql(string? providerName)
    {
        switch (providerName?.Trim())
        {
            case null or "" or "PostgreSql":
                return;
            case "SqlServer":
                throw new InvalidOperationException(
                    "The assistant uses only PostgreSQL since 2026-12-06. Remove Assistente:Banco:Provedor=SqlServer and point ConnectionStrings:Assistente to PostgreSQL.");
            default:
                throw new InvalidOperationException("Assistente:Banco:Provedor, when set, must be PostgreSql.");
        }
    }
}
