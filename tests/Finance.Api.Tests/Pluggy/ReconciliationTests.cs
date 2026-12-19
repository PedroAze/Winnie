using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.Api.Tests.Assistant;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Pluggy;

/// <summary>
/// Scenario with Pluggy's real conventions (spec 019): on a bank account DEBIT is negative and
/// CREDIT positive; on a card a purchase is a positive DEBIT and the bill payment a negative CREDIT.
/// </summary>
public sealed class ReconciliationTests
{
    private const string Route = "/api/assistant/open-finance";
    private const string September = "startDate=2026-09-01&endDate=2026-09-30";

    private static readonly Dictionary<string, (string Id, int Day, string Description, decimal Amount, string Type)[]> Statements = new()
    {
        ["acc-a"] =
        [
            ("a1", 1, "SALARIO EMPRESA X", 5000m, "CREDIT"),
            ("a2", 2, "TRANSF ENVIADA CONTA B", -1000m, "DEBIT"),
            ("a3", 5, "SUPERMERCADO BOM", -200m, "DEBIT"),
            ("a4", 10, "PAGAMENTO FATURA CARTAO", -300m, "DEBIT"),
        ],
        ["acc-b"] = [("b1", 2, "TRANSF RECEBIDA CONTA A", 1000m, "CREDIT")],
        // Ordering scenario: the 400 tie between account Y and card Z (same day); the 700 reach
        // account Y two days later but card Z on the same day, which is the closest.
        ["acc-x"] = [("x1", 15, "TRANSF ENVIADA", -400m, "DEBIT"), ("x2", 20, "PAGAMENTO FATURA", -700m, "DEBIT")],
        ["acc-y"] = [("y1", 15, "TRANSF RECEBIDA", 400m, "CREDIT"), ("y2", 22, "TRANSF RECEBIDA", 700m, "CREDIT")],
        ["acc-z"] = [("z1", 15, "PAGAMENTO RECEBIDO", -400m, "CREDIT"), ("z2", 20, "PAGAMENTO RECEBIDO", -700m, "CREDIT")],
        // Investment: deposit and redemption on the account leave the totals; "APLICATIVO" and
        // "RESGATE" on the card (purchases) are still spending.
        ["acc-inv"] =
        [
            ("i1", 5, "APLIC RDB", -500m, "DEBIT"),
            ("i2", 8, "RESGATE RDB", 300m, "CREDIT"),
            ("i3", 9, "PAGAMENTO APLICATIVO", -40m, "DEBIT"),
        ],
        ["acc-cartao-inv"] = [("k1", 6, "RESGATE PONTOS LOJA", 60m, "DEBIT")],
        ["acc-cartao"] =
        [
            ("c1", 3, "CINEMA CENTRO", 100m, "DEBIT"),
            ("c2", 4, "RESTAURANTE SABOR", 250m, "DEBIT"),
            ("c3", 11, "PAGAMENTO RECEBIDO", -300m, "CREDIT"),
        ],
    };

    [Fact]
    public async Task SummariesCountCardPurchasesAsSpendingAndIgnoreInternalMovements()
    {
        using var fixture = new AssistantFixture();
        var (api, ana, accounts) = await PrepareAnaAsync(fixture);
        using var _ = api;

        // One account at a time, as in the app: a pair only appears once both sides are imported.
        Assert.Equal(0, await SyncAsync(ana, accounts["acc-a"]));
        Assert.Equal(1, await SyncAsync(ana, accounts["acc-b"]));
        Assert.Equal(1, await SyncAsync(ana, accounts["acc-cartao"]));

        // Real spending: grocery (200), cinema (100) and restaurant (250). Neither the transfer nor
        // the bill payment counts; the payment received on the card is not spending.
        Assert.Equal(550m, await CategoryTotalAsync(ana, "all"));
        Assert.Equal(200m, await CategoryTotalAsync(ana, "accounts"));
        Assert.Equal(350m, await CategoryTotalAsync(ana, "cards"));

        var monthly = await ana.GetFromJsonAsync<JsonElement>($"{Route}/history/monthly-summary?source=all&months=2");
        var september = monthly.GetProperty("summary").EnumerateArray().Single(x => x.GetProperty("month").GetString() == "2026-09");
        Assert.Equal(5000m, september.GetProperty("inflows").GetDecimal());
        Assert.Equal(550m, september.GetProperty("outflows").GetDecimal());

        var history = await ana.GetFromJsonAsync<JsonElement>($"{Route}/history/transactions?{September}");
        var items = history.GetProperty("transactions").EnumerateArray()
            .ToDictionary(x => x.GetProperty("description").GetString()!);
        Assert.True(items["TRANSF ENVIADA CONTA B"].GetProperty("isInternalMovement").GetBoolean());
        Assert.True(items["PAGAMENTO RECEBIDO"].GetProperty("isInternalMovement").GetBoolean());
        Assert.False(items["CINEMA CENTRO"].GetProperty("isInternalMovement").GetBoolean());
        Assert.Equal("outflow", items["CINEMA CENTRO"].GetProperty("direction").GetString());
        Assert.Equal(-100m, items["CINEMA CENTRO"].GetProperty("signedAmount").GetDecimal());
        Assert.Equal(100m, items["CINEMA CENTRO"].GetProperty("amount").GetDecimal()); // as the bank sent it

        var outgoings = await ana.GetFromJsonAsync<JsonElement>($"{Route}/history/transactions?{September}&direction=outflow");
        Assert.Contains(outgoings.GetProperty("transactions").EnumerateArray(), x => x.GetProperty("description").GetString() == "CINEMA CENTRO");
    }

    [Fact]
    public async Task UnpairReturnsBothToTotalsAndDoesNotPairAgain()
    {
        using var fixture = new AssistantFixture();
        var (api, ana, accounts) = await PrepareAnaAsync(fixture);
        using var _ = api;
        foreach (var account in accounts.Values) await SyncAsync(ana, account);
        Guid transfer;
        await using (var db = fixture.Context())
            transfer = await db.OpenFinanceTransactions.IgnoreQueryFilters()
                .Where(x => x.ProviderTransactionId == "a2").Select(x => x.Id).SingleAsync();

        var unpair = await ana.DeleteAsync($"{Route}/transactions/{transfer}/internal-movement");
        Assert.Equal(HttpStatusCode.NoContent, unpair.StatusCode);
        Assert.Equal(1550m, await CategoryTotalAsync(ana, "all"));

        // Neither on-demand reconciliation nor a new sync restores the rejected pair.
        var reprocess = await ana.PostAsJsonAsync($"{Route}/history/reconciliation", new { });
        Assert.Equal(0, (await reprocess.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("pairs").GetInt32());
        await SyncAsync(ana, accounts["acc-b"]);
        Assert.Equal(1550m, await CategoryTotalAsync(ana, "all"));

        var again = await ana.DeleteAsync($"{Route}/transactions/{transfer}/internal-movement");
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task InvestmentStaysOutOfTotalsUntilThePersonRejectsIt()
    {
        using var fixture = new AssistantFixture();
        var fake = new PluggyFake { Transactions = Statement };
        using var api = Api(fixture, fake);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        var account = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-inv", "BANK");
        var card = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-cartao-inv", "CREDIT");
        await SyncAsync(ana, account);
        await SyncAsync(ana, card);

        // Only the app purchase (40) and the card purchase (60) are spending.
        Assert.Equal(100m, await CategoryTotalAsync(ana, "all"));
        var monthly = await ana.GetFromJsonAsync<JsonElement>($"{Route}/history/monthly-summary?source=accounts&months=2");
        var september = monthly.GetProperty("summary").EnumerateArray().Single(x => x.GetProperty("month").GetString() == "2026-09");
        Assert.Equal(0m, september.GetProperty("inflows").GetDecimal());
        Assert.Equal(40m, september.GetProperty("outflows").GetDecimal());

        var history = await ana.GetFromJsonAsync<JsonElement>($"{Route}/history/transactions?{September}");
        var types = history.GetProperty("transactions").EnumerateArray().ToDictionary(
            x => x.GetProperty("description").GetString()!, x => x.GetProperty("internalMovementType").GetString());
        Assert.Equal("investment", types["APLIC RDB"]);
        Assert.Equal("investment", types["RESGATE RDB"]);
        Assert.Null(types["PAGAMENTO APLICATIVO"]);
        Assert.Null(types["RESGATE PONTOS LOJA"]);

        Guid application;
        await using (var db = fixture.Context())
            application = await db.OpenFinanceTransactions.IgnoreQueryFilters()
                .Where(x => x.ProviderTransactionId == "i1").Select(x => x.Id).SingleAsync();
        var reject = await ana.DeleteAsync($"{Route}/transactions/{application}/internal-movement");
        Assert.Equal(HttpStatusCode.NoContent, reject.StatusCode);
        Assert.Equal(600m, await CategoryTotalAsync(ana, "all"));

        await SyncAsync(ana, account); // the rejection holds for the next runs
        Assert.Equal(600m, await CategoryTotalAsync(ana, "all"));
        Assert.Equal(HttpStatusCode.NotFound,
            (await ana.DeleteAsync($"{Route}/transactions/{application}/internal-movement")).StatusCode);
    }

    [Theory]
    [InlineData("acc-x", "acc-y", "acc-z")]
    [InlineData("acc-z", "acc-y", "acc-x")]
    [InlineData("acc-y", "acc-z", "acc-x")]
    public async Task SyncOrderDoesNotChangeThePairs(string first, string segunda, string third)
    {
        using var fixture = new AssistantFixture();
        var fake = new PluggyFake { Transactions = Statement };
        using var api = Api(fixture, fake);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        var accounts = new Dictionary<string, OpenFinanceAccount>
        {
            ["acc-x"] = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-x", "BANK"),
            ["acc-y"] = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-y", "BANK"),
            ["acc-z"] = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-z", "CREDIT"),
        };

        foreach (var account in new[] { first, segunda, third })
            await SyncAsync(ana, accounts[account]);

        // The 400 tie (Y and Z on the same day): nobody pairs. The 700 go to the card, the closest.
        await using var db = fixture.Context();
        var pairs = await db.OpenFinanceTransactions.IgnoreQueryFilters()
            .Where(x => x.CounterpartId != null && x.SignedAmount < 0)
            .Join(db.OpenFinanceTransactions.IgnoreQueryFilters(), x => x.CounterpartId, y => y.Id,
                (outgoing, input) => outgoing.ProviderTransactionId + "-" + input.ProviderTransactionId)
            .ToListAsync();
        Assert.Equal(["x2-z2"], pairs);
        Assert.False(await db.OpenFinanceTransactions.IgnoreQueryFilters().AnyAsync(x => x.CounterpartRejected));
    }

    [Fact]
    public async Task OldPairThatBecomesATieIsUnpairedOnTheNextSync()
    {
        using var fixture = new AssistantFixture();
        var fake = new PluggyFake { Transactions = Statement };
        using var api = Api(fixture, fake);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        var x = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-x", "BANK");
        var y = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-y", "BANK");
        var z = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-z", "CREDIT");
        await SyncAsync(ana, x);
        Assert.Equal(2, await SyncAsync(ana, y)); // x1-y1 and x2-y2, for now

        var response = await ana.PostAsJsonAsync($"{Route}/accounts/{z.Id}/transactions/sync", new { });
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(1, body.GetProperty("reconciled").GetInt32());   // x2-z2
        Assert.Equal(2, body.GetProperty("pairsUndone").GetInt32()); // x1-y1 (tie) and x2-y2 (swap)
    }

    [Fact]
    public async Task AnotherPersonNeitherUnpairsNorPairsAnasTransactions()
    {
        using var fixture = new AssistantFixture();
        var fake = new PluggyFake();
        using var api = Api(fixture, fake);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        using var bia = await api.PreparePerson(fixture.PersonB, fixture, "Bia");
        fake.Transactions = Statement;
        var anaAccount = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-a", "BANK");
        // Bia receives exactly the amount that left Ana's account, on the same day.
        var biaAccount = await CreateAccountAsync(fixture, fake, fixture.PersonB.Email, "acc-b", "BANK");
        await SyncAsync(ana, anaAccount);
        Assert.Equal(0, await SyncAsync(bia, biaAccount));

        await using var db = fixture.Context();
        Assert.False(await db.OpenFinanceTransactions.IgnoreQueryFilters().AnyAsync(x => x.CounterpartId != null));
        var anas = await db.OpenFinanceTransactions.IgnoreQueryFilters().Where(x => x.ProviderTransactionId == "a2").Select(x => x.Id).SingleAsync();
        Assert.Equal(HttpStatusCode.NotFound, (await bia.DeleteAsync($"{Route}/transactions/{anas}/internal-movement")).StatusCode);
    }

    [Fact]
    public async Task RemovingAConnectionUnpairsTheOtherSideAndLaterSyncsStillWork()
    {
        using var fixture = new AssistantFixture();
        var (api, ana, accounts) = await PrepareAnaAsync(fixture);
        using var _ = api;
        await SyncAsync(ana, accounts["acc-a"]);
        Assert.Equal(1, await SyncAsync(ana, accounts["acc-b"])); // a2-b1

        var removed = await ana.DeleteAsync($"{Route}/connections/{accounts["acc-b"].ConnectionId}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);

        await using (var db = fixture.Context())
            Assert.Null(await db.OpenFinanceTransactions.IgnoreQueryFilters()
                .Where(x => x.ProviderTransactionId == "a2").Select(x => x.CounterpartId).SingleAsync());
        // Before the fix this sync failed (500): reconciliation looked up the deleted side of the pair.
        Assert.Equal(0, await SyncAsync(ana, accounts["acc-a"]));
    }

    [Fact]
    public async Task APairLeftDanglingByOldDataIsClearedInsteadOfBreakingTheSync()
    {
        using var fixture = new AssistantFixture();
        var (api, ana, accounts) = await PrepareAnaAsync(fixture);
        using var _ = api;
        await SyncAsync(ana, accounts["acc-a"]);
        Assert.Equal(1, await SyncAsync(ana, accounts["acc-b"])); // a2-b1
        // What a connection removed by an older version left behind: one side gone, the other still pointing at it.
        await using (var db = fixture.Context())
            await db.OpenFinanceTransactions.IgnoreQueryFilters().Where(x => x.ProviderTransactionId == "b1").ExecuteDeleteAsync();

        Assert.Equal(0, await SyncAsync(ana, accounts["acc-a"]));

        await using var after = fixture.Context();
        Assert.Null(await after.OpenFinanceTransactions.IgnoreQueryFilters()
            .Where(x => x.ProviderTransactionId == "a2").Select(x => x.CounterpartId).SingleAsync());
    }

    [Fact]
    public async Task MigrationFillsSignedAmountOfAlreadyImportedTransactions()
    {
        using var fixture = new AssistantFixture();
        var (api, ana, accounts) = await PrepareAnaAsync(fixture);
        using var _ = api;
        await SyncAsync(ana, accounts["acc-cartao"]);

        // Migrates down past the migration (the column goes away) and up again: the amount must be recomputed.
        await using (var db = fixture.Context())
        {
            var migrator = db.GetService<IMigrator>();
            await migrator.MigrateAsync("20261023141750_CriarAssistentePostgreSql");
            await migrator.MigrateAsync();
        }

        await using var after = fixture.Context();
        var values = await after.OpenFinanceTransactions.IgnoreQueryFilters()
            .ToDictionaryAsync(x => x.ProviderTransactionId, x => x.SignedAmount);
        Assert.Equal(-100m, values["c1"]);
        Assert.Equal(300m, values["c3"]);
    }

    private static async Task<(AssistantApiScenario Api, HttpClient Ana, Dictionary<string, OpenFinanceAccount> Accounts)> PrepareAnaAsync(AssistantFixture fixture)
    {
        var fake = new PluggyFake { Transactions = Statement };
        var api = Api(fixture, fake);
        var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        var accounts = new Dictionary<string, OpenFinanceAccount>
        {
            ["acc-a"] = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-a", "BANK"),
            ["acc-b"] = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-b", "BANK"),
            ["acc-cartao"] = await CreateAccountAsync(fixture, fake, fixture.PersonA.Email, "acc-cartao", "CREDIT"),
        };
        return (api, ana, accounts);
    }

    private static AssistantApiScenario Api(AssistantFixture fixture, PluggyFake fake) => new(fixture, services =>
    {
        services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
    });

    private static PluggyTransactionsResponse Statement(string accountId, string? cursor)
    {
        var items = Statements[accountId].Select(x => new PluggyTransaction(x.Id, accountId,
            new DateTimeOffset(2026, 9, x.Day, 12, 0, 0, TimeSpan.Zero), x.Description, x.Amount, "BRL", "POSTED", x.Type)).ToList();
        return new(items.Count, items, null);
    }

    private static async Task<OpenFinanceAccount> CreateAccountAsync(AssistantFixture fixture, PluggyFake fake, string email, string accountId, string type)
    {
        await using var db = fixture.Context();
        var person = (await db.Users.SingleAsync(x => x.Email == email)).Id;
        var itemId = "item-" + accountId + "-" + person.ToString("N")[..6];
        fake.Items.Add(new(itemId, null, "UPDATED", null, person.ToString()));
        var connection = new OpenFinanceConnection(Guid.NewGuid(), person, itemId, "Banco", "UPDATED", DateTimeOffset.UtcNow);
        var account = new OpenFinanceAccount(Guid.NewGuid(), person, connection.Id, accountId, type, null, null, accountId, null, 0m, "BRL", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(connection);
        db.OpenFinanceAccounts.Add(account);
        await db.SaveChangesAsync();
        return account;
    }

    private static async Task<int> SyncAsync(HttpClient client, OpenFinanceAccount account)
    {
        var response = await client.PostAsJsonAsync($"{Route}/accounts/{account.Id}/transactions/sync", new { });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.TryGetProperty("reconciled", out var reconciled) ? reconciled.GetInt32() : -1;
    }

    private static async Task<decimal> CategoryTotalAsync(HttpClient client, string source)
        => (await client.GetFromJsonAsync<JsonElement>($"{Route}/history/category-summary?source={source}&{September}"))
            .GetProperty("total").GetDecimal();
}
