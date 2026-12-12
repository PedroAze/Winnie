using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Assistant.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;

namespace Finance.Api.Tests.Assistant;

// The TraduzirValoresGravadosParaIngles migration turns the stored codes (states, types, reasons,
// categories) from Portuguese into English. The test migrates down past it, checks the data goes
// back to the old codes, seeds old values spelled differently and migrates up again.
public class StoredValuesMigrationTests
{
    private const string BeforeTranslation = "20261212143243_TraduzirEsquemaParaIngles";

    [Fact]
    public async Task MigrationTranslatesStoredCodesAndRevertsWithoutLosingAnything()
    {
        using var fixture = new AssistantFixture();
        await SeedWithNewCodesAsync(fixture);

        await MigrateAsync(fixture, BeforeTranslation);
        Assert.Equal(
            ["-|confirmada,atualizacao_possivelmente_relacionada|pendente", "pessoa|pessoa|saida|alimentacao", "confirmada|Saúde", "Transporte", "autorizada", "desconhecido"],
            await ReadValuesAsync(fixture));

        // Open Finance categories saved without accents or in upper case by old app versions.
        await ExecuteAsync(fixture, """UPDATE "OpenFinanceTransactions" SET "PersonalCategory" = 'saude'""");
        await ExecuteAsync(fixture, """UPDATE "MerchantCategoryRules" SET "Category" = 'TRANSPORTE'""");

        await MigrateAsync(fixture, null);
        Assert.Equal(
            ["-|confirmed,possibly_related_update|pending", "person|person|outflow|food", "confirmed|health", "transport", "authorized", "unknown"],
            await ReadValuesAsync(fixture));
    }

    [Fact]
    public async Task CategoryOutsideTheListIsNotChangedByTheMigration()
    {
        using var fixture = new AssistantFixture();
        await SeedWithNewCodesAsync(fixture);
        await MigrateAsync(fixture, BeforeTranslation);
        await ExecuteAsync(fixture, """UPDATE "OpenFinanceTransactions" SET "PersonalCategory" = 'Pets'""");

        await MigrateAsync(fixture, null);

        Assert.Equal("confirmed|Pets", (await ReadValuesAsync(fixture))[2]);
    }

    private static async Task SeedWithNewCodesAsync(AssistantFixture fixture)
    {
        await using var db = fixture.Context();
        var user = new ApplicationUser { UserName = "ana", NormalizedUserName = "ANA" };
        db.Users.Add(user);
        db.People.Add(new Person(user.Id, "Ana"));
        var installation = new Installation(Guid.NewGuid(), user.Id);
        db.Installations.Add(installation);

        var now = fixture.Clock.GetUtcNow();
        var notification = new CapturedNotification(Guid.NewGuid(), user.Id, installation.Id, Guid.NewGuid(), "itau", "fixture.sintetica", now, now, "hmac-fixture");
        notification.AwaitReview("unsupported_format"); // cleared on confirmation
        db.CapturedNotifications.Add(notification);
        var movement = notification.Confirm(new(10m, "BRL", "outflow", new DateOnly(2026, 10, 3), "food"), now);
        db.PersonalTransactions.Add(PersonalTransactionRecord.From(movement));
        var pending = new CapturedNotification(Guid.NewGuid(), user.Id, installation.Id, Guid.NewGuid(), "itau", "fixture.sintetica", now, now, "hmac-fixture");
        pending.AwaitReview("possibly_related_update");
        db.CapturedNotifications.Add(pending);

        var connection = new OpenFinanceConnection(Guid.NewGuid(), user.Id, "item-1", "Banco", "authorized", now);
        var account = new OpenFinanceAccount(Guid.NewGuid(), user.Id, connection.Id, "acc-1", "unknown", null, null, "Conta", null, 0m, "BRL", now);
        var transaction = new OpenFinanceTransaction(Guid.NewGuid(), user.Id, account.Id, "t-1", now, "FARMACIA", -20m, "BRL", "POSTED", "DEBIT", now);
        transaction.ApplyReview(ReviewStates.Confirmed, "health", null, null);
        db.OpenFinanceConnections.Add(connection);
        db.OpenFinanceAccounts.Add(account);
        db.OpenFinanceTransactions.Add(transaction);
        db.MerchantCategoryRules.Add(new MerchantCategoryRule(Guid.NewGuid(), user.Id, "UBER", "transport"));
        await db.SaveChangesAsync();
    }

    private static async Task MigrateAsync(AssistantFixture fixture, string? target)
    {
        await using var db = fixture.Context();
        await db.GetService<IMigrator>().MigrateAsync(target);
    }

    private static async Task<List<string>> ReadValuesAsync(AssistantFixture fixture)
    {
        string[] queries =
        [
            """SELECT string_agg(coalesce("Reason", '-') || '|' || "Status", ',' ORDER BY "Status") FROM "CapturedNotifications" """,
            """SELECT "Confirmation" || '|' || "DateSource" || '|' || "Type" || '|' || "Category" FROM "PersonalTransactions" """,
            """SELECT "Review" || '|' || "PersonalCategory" FROM "OpenFinanceTransactions" """,
            """SELECT "Category" FROM "MerchantCategoryRules" """,
            """SELECT "Status" FROM "OpenFinanceConnections" """,
            """SELECT "Type" FROM "OpenFinanceAccounts" """,
        ];
        var values = new List<string>();
        await using var connection = new NpgsqlConnection(fixture.ConnectionString);
        await connection.OpenAsync();
        foreach (var query in queries)
        {
            await using var command = new NpgsqlCommand(query, connection);
            values.Add((string)(await command.ExecuteScalarAsync())!);
        }
        return values;
    }

    private static async Task ExecuteAsync(AssistantFixture fixture, string sql)
    {
        await using var connection = new NpgsqlConnection(fixture.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
