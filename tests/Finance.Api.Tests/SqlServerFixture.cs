using Finance.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Finance.Api.Tests;

internal sealed class SqlServerFixture : IDisposable
{
    private readonly string _admin;
    private readonly HashSet<string> _owned = [];
    public string DatabaseName { get; } = "FinanceTests_" + Guid.NewGuid().ToString("N");
    public string ConnectionString { get; }

    public SqlServerFixture(string? migration = null)
    {
        _admin = ValidarConexaoAdministrativa(Environment.GetEnvironmentVariable("FINANCE_TEST_SQLSERVER"));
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

    public static string ValidarConexaoAdministrativa(string? connection)
    {
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Defina FINANCE_TEST_SQLSERVER com SQL Server real e catálogo master.");
        var builder = new SqlConnectionStringBuilder(connection);
        if (!string.Equals(builder.InitialCatalog, "master", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Testes exigem catálogo administrativo master, nunca o banco manual.");
        builder.Pooling = false;
        return builder.ConnectionString;
    }

    public FinanceDbContext Context() => new(new DbContextOptionsBuilder<FinanceDbContext>()
        .UseSqlServer(ConnectionString).Options);

    public void ValidarPropriedade(string database)
    {
        if (!Regex.IsMatch(database, @"\AFinanceTests_[0-9a-f]{32}\z") || !_owned.Contains(database))
            throw new InvalidOperationException("A limpeza só pode atingir bancos criados por esta fixture.");
    }

    public void Dispose()
    {
        if (!_owned.Contains(DatabaseName)) return;
        ValidarPropriedade(DatabaseName);
        using var connection = new SqlConnection(_admin);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{DatabaseName}]";
        command.ExecuteNonQuery();
        _owned.Remove(DatabaseName);
    }
}
