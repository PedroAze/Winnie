using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Finance.Api.Tests.Assistant;

// The migrations rename tables and columns by hand (so no data is lost); this test proves the
// result is the same schema the current model would create from scratch.
public class MigratedSchemaTests
{
    // No column_default: AddColumn on a table with rows needs a DEFAULT the model does not declare.
    private const string Columns = """
        SELECT table_name || '.' || column_name || ' ' || data_type || ' null=' || is_nullable
        FROM information_schema.columns
        WHERE table_schema = 'public' AND table_name <> '__EFMigrationsHistory'
        """;

    private const string Constraints = """
        SELECT rel.relname || ' ' || con.conname || ' ' || pg_get_constraintdef(con.oid)
        FROM pg_constraint con
        JOIN pg_class rel ON rel.oid = con.conrelid
        JOIN pg_namespace ns ON ns.oid = rel.relnamespace
        WHERE ns.nspname = 'public' AND rel.relname <> '__EFMigrationsHistory'
        """;

    private const string Indexes = """
        SELECT indexdef FROM pg_indexes
        WHERE schemaname = 'public' AND tablename <> '__EFMigrationsHistory'
        """;

    [Fact]
    public async Task MigratedDatabaseHasTheSameColumnsAsTheCurrentModel()
    {
        var (migrated, created) = await ReadFromBothDatabasesAsync(Columns);
        AssertSameSchema(created, migrated);
    }

    [Fact]
    public async Task MigratedDatabaseHasTheSameConstraintsAsTheCurrentModel()
    {
        var (migrated, created) = await ReadFromBothDatabasesAsync(Constraints);
        AssertSameSchema(created, migrated);
    }

    [Fact]
    public async Task MigratedDatabaseHasTheSameIndexesAsTheCurrentModel()
    {
        var (migrated, created) = await ReadFromBothDatabasesAsync(Indexes);
        AssertSameSchema(created, migrated);
    }

    private static void AssertSameSchema(List<string> created, List<string> migrated)
    {
        Assert.Empty(created.Except(migrated));
        Assert.Empty(migrated.Except(created));
    }

    private static async Task<(List<string> Migrated, List<string> Created)> ReadFromBothDatabasesAsync(string query)
    {
        using var migrated = new AssistantFixture();
        using var created = new AssistantFixture(migrate: false);
        await using (var db = created.Context())
        {
            await db.Database.EnsureCreatedAsync();
        }

        return (await ReadAsync(migrated.ConnectionString, query), await ReadAsync(created.ConnectionString, query));
    }

    private static async Task<List<string>> ReadAsync(string connectionString, string query)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<string>();
        while (await reader.ReadAsync())
        {
            rows.Add(reader.GetString(0));
        }

        rows.Sort(StringComparer.Ordinal);
        return rows;
    }
}
