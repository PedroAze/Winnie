using Finance.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Finance.Api.Tests.Lab;

internal sealed class SqlServerFixture : IDisposable
{
    private readonly string _admin;
    private readonly HashSet<string> _owned = [];
    public string DatabaseName { get; } = "FinanceTests_" + Guid.NewGuid().ToString("N");
    public string ConnectionString { get; }

    public SqlServerFixture(string? migration = null)
    {
        _admin = ValidateAdminConnection(Environment.GetEnvironmentVariable("FINANCE_TEST_SQLSERVER"));
        var builder = new SqlConnectionStringBuilder(_admin) { InitialCatalog = DatabaseName, Pooling = false };
        ConnectionString = builder.ConnectionString;
        using var connection = new SqlConnection(_admin);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE [{DatabaseName}]";
        command.ExecuteNonQuery();
        _owned.Add(DatabaseName);
        try { using var db = Context(); db.GetService<Microsoft.EntityFrameworkCore.Migrations.IMigrator>().Migrate(migration); }
        catch { Dispose(); throw; }
    }

    public static string ValidateAdminConnection(string? connection)
    {
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Set FINANCE_TEST_SQLSERVER to a real SQL Server and the master catalog.");
        var builder = new SqlConnectionStringBuilder(connection);
        if (!string.Equals(builder.InitialCatalog, "master", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Tests require the master admin catalog, never the manual database.");
        builder.Pooling = false;
        return builder.ConnectionString;
    }

    public FinanceDbContext Context() => new(new DbContextOptionsBuilder<FinanceDbContext>()
        .UseSqlServer(ConnectionString).Options);

    public void ValidateOwnership(string database)
    {
        if (!Regex.IsMatch(database, @"\AFinanceTests_[0-9a-f]{32}\z") || !_owned.Contains(database))
            throw new InvalidOperationException("Cleanup may only drop databases created by this fixture.");
    }

    public void Dispose()
    {
        if (!_owned.Contains(DatabaseName)) return;
        ValidateOwnership(DatabaseName);
        using var connection = new SqlConnection(_admin);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{DatabaseName}]";
        command.ExecuteNonQuery();
        _owned.Remove(DatabaseName);
    }
}
