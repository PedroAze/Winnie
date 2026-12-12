using System.Net;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Finance.Api.Tests.Lab;

// The rename migration was written by hand (EF scaffolded drop + create), so it gets its own
// round-trip test: data must survive going down to the Portuguese schema and back up again.
public class SchemaRenameMigrationTests
{
    private const string BeforeRename = "20261002124337_AdicionarMovimentacoesEReferencia";

    [Fact]
    public async Task RevertingAndReapplyingTheRenameKeepsAccountsMovementsAndConstraints()
    {
        using var fixture = new SqlServerFixture();
        using (var api = new LabApiScenario(fixture))
        {
            var id = await api.Create("Ana");
            await LabApiScenario.Account(await api.Move(id, "deposits", "60.25"), HttpStatusCode.OK, "60.25");
        }
        var constraintsBefore = await Scalar(fixture, ConstraintCount);

        using (var db = fixture.Context()) await db.GetService<IMigrator>().MigrateAsync(BeforeRename);
        Assert.Equal(1, await Scalar(fixture, "SELECT COUNT(*) FROM dbo.Contas WHERE Titular = N'Ana' AND SaldoInteiro = 60 AND SaldoCentavos = 25"));
        Assert.Equal(1, await Scalar(fixture, "SELECT COUNT(*) FROM dbo.Movimentacoes WHERE ValorInteiro = 60 AND ValorCentavos = 25"));
        Assert.Equal(constraintsBefore, await Scalar(fixture, ConstraintCount));

        using (var db = fixture.Context()) await db.Database.MigrateAsync();
        Assert.Equal(constraintsBefore, await Scalar(fixture, ConstraintCount));
        using var reopened = new LabApiScenario(fixture);
        var statement = await StatementHttpTests.Read(reopened, $"/api/accounts/{await SingleAccountId(fixture)}/statement");
        Assert.Single(statement.GetProperty("movements").EnumerateArray());
    }

    [Fact]
    public async Task CheckConstraintsStillRejectInvalidRowsAfterTheRename()
    {
        using var fixture = new SqlServerFixture();
        using var api = new LabApiScenario(fixture);
        await api.Create("Ana");
        await Assert.ThrowsAsync<SqlException>(() => Scalar(fixture, "UPDATE dbo.Accounts SET LastSequence = -1"));
        // A movement pointing at an account that does not exist: only the recreated foreign key stops it.
        await Assert.ThrowsAsync<SqlException>(() => Scalar(fixture,
            "INSERT dbo.Movements(Id,AccountId,Sequence,Type,AmountWhole,AmountCents,ResultingBalanceWhole,ResultingBalanceCents,OccurredAt) " +
            "VALUES (NEWID(), NEWID(), 1, 1, 1, 0, 1, 0, SYSDATETIMEOFFSET())"));
    }

    private const string ConstraintCount =
        "SELECT (SELECT COUNT(*) FROM sys.check_constraints) + (SELECT COUNT(*) FROM sys.foreign_keys) + (SELECT COUNT(*) FROM sys.indexes WHERE object_id IN (OBJECT_ID('dbo.Contas'), OBJECT_ID('dbo.Movimentacoes'), OBJECT_ID('dbo.Accounts'), OBJECT_ID('dbo.Movements')) AND name IS NOT NULL)";

    private static async Task<string> SingleAccountId(SqlServerFixture fixture)
    {
        await using var connection = new SqlConnection(fixture.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("SELECT Id FROM dbo.Accounts", connection);
        return ((Guid)(await command.ExecuteScalarAsync())!).ToString();
    }

    private static async Task<int> Scalar(SqlServerFixture fixture, string sql)
    {
        await using var connection = new SqlConnection(fixture.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        var result = await command.ExecuteScalarAsync();
        return result is int count ? count : 0;
    }
}
