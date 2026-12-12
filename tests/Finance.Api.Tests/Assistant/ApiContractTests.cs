using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Finance.Api.Tests.Pluggy;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Assistant;

/// <summary>
/// Snapshot of the JSON contract with the app: walks the assistant routes and saves the field
/// paths of each response (e.g. <c>transactions[].account.maskedNumber</c>).
/// </summary>
/// <remarks>
/// JSON names often come from a C# variable or property name (<c>new { imported }</c>),
/// so a rename changes the contract without a compile error. An internal refactor must not
/// change this file. An intended contract change rewrites it (UPDATE_API_CONTRACT=1) and the
/// diff shows exactly what the app will see.
/// </remarks>
public sealed class ApiContractTests
{
    private const string Base = "/api/assistant";
    private const string OpenFinance = Base + "/open-finance";
    private readonly StringBuilder _snapshot = new();

    [Fact]
    public async Task ResponsesKeepTheFieldsTheAppReads()
    {
        using var fixture = new AssistantFixture();
        var pluggy = new PluggyFake { Transactions = Statement };
        using var api = new AssistantApiScenario(fixture, services =>
        {
            services.RemoveAll<IPluggyClient>();
            services.AddSingleton<IPluggyClient>(pluggy);
        });
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");

        var personId = (await Record("GET /profile", ana.GetAsync(Base + "/profile"))).GetProperty("id").GetGuid();
        await Record("PUT /profile", ana.PutAsJsonAsync(Base + "/profile", new { displayName = "Ana" }));

        await WalkCaptureAndReviewAsync(ana);
        await WalkOpenFinanceAsync(ana, pluggy, personId);
        await Record("problema (404)", ana.GetAsync($"{Base}/pending-reviews/{Guid.NewGuid()}"), HttpStatusCode.NotFound);

        CompareWithSavedSnapshot(_snapshot.ToString());
    }

    private async Task WalkCaptureAndReviewAsync(HttpClient ana)
    {
        await Record("GET /sources", ana.GetAsync(Base + "/sources"));
        var installation = Guid.NewGuid();
        await Record("PUT /installations/{id}", ana.PutAsJsonAsync($"{Base}/installations/{installation}",
            new { sources = new[] { "nubank" }, captureEnabled = true }));

        await Record("POST /notifications", ana.PostAsJsonAsync(Base + "/notifications", NewEnvelope(installation)), HttpStatusCode.Created);
        var pendingReviews = await Record("GET /pending-reviews", ana.GetAsync(Base + "/pending-reviews"));
        var pendingReviewId = pendingReviews.GetProperty("items")[0].GetProperty("id").GetString();

        var detail = await ana.GetAsync($"{Base}/pending-reviews/{pendingReviewId}");
        await Record("GET /pending-reviews/{id}", Task.FromResult(detail));
        var confirmation = await SendWithVersion(ana, HttpMethod.Post, $"{Base}/pending-reviews/{pendingReviewId}/confirmation", detail.Headers.ETag!,
            new { amount = "12.34", currency = "BRL", type = "outflow", date = "2026-10-03", category = "food" });
        var movementId = (await Record("POST /pending-reviews/{id}/confirmation", Task.FromResult(confirmation))).GetProperty("id").GetString();

        var movement = await ana.GetAsync($"{Base}/transactions/{movementId}");
        await Record("GET /transactions/{id}", Task.FromResult(movement));
        await Record("PUT /transactions/{id}", SendWithVersion(ana, HttpMethod.Put, $"{Base}/transactions/{movementId}", movement.Headers.ETag!,
            new { amount = "20.00", currency = "BRL", type = "outflow", date = "2026-10-02", category = "food", source = "Mercado" }));
    }

    private async Task WalkOpenFinanceAsync(HttpClient ana, PluggyFake pluggy, Guid personId)
    {
        pluggy.Items.Add(new("item-1", new PluggyConnector("Banco Teste"), "UPDATED", new DateTimeOffset(2026, 9, 30, 0, 0, 0, TimeSpan.Zero), personId.ToString()));
        pluggy.Accounts.Add(new("acc-conta", "BANK", "CHECKING_ACCOUNT", "12345-6", "Conta Corrente", null, 1000m, "item-1", "BRL"));
        pluggy.Accounts.Add(new("acc-cartao", "CREDIT", "CREDIT_CARD", "9876", "Cartao", "Cartao Gold", -80m, "item-1", "BRL"));

        await Record("POST /open-finance/connect-token", ana.PostAsJsonAsync(OpenFinance + "/connect-token", new { }));
        var connectionId = (await Record("POST /open-finance/connections",
            ana.PostAsJsonAsync(OpenFinance + "/connections", new { itemId = "item-1" }))).GetProperty("id").GetGuid();
        await Record("GET /open-finance/connections", ana.GetAsync(OpenFinance + "/connections"));
        await Record("GET /open-finance/saved-connections", ana.GetAsync(OpenFinance + "/saved-connections"));
        await Record("GET /open-finance/local-connections", ana.GetAsync(OpenFinance + "/local-connections"));

        await Record("POST /open-finance/connections/{id}/accounts/sync",
            ana.PostAsJsonAsync($"{OpenFinance}/connections/{connectionId}/accounts/sync", new { }));
        var accounts = await Record("GET /open-finance/connections/{id}/accounts", ana.GetAsync($"{OpenFinance}/connections/{connectionId}/accounts"));
        var accountIds = accounts.GetProperty("accounts").EnumerateArray()
            .ToDictionary(x => x.GetProperty("accountId").GetString()!, x => x.GetProperty("id").GetGuid());

        await Record("POST /open-finance/accounts/{id}/transactions/sync",
            ana.PostAsJsonAsync($"{OpenFinance}/accounts/{accountIds["acc-cartao"]}/transactions/sync", new { }));
        await ana.PostAsJsonAsync($"{OpenFinance}/accounts/{accountIds["acc-conta"]}/transactions/sync", new { });
        var transactions = await Record("GET /open-finance/accounts/{id}/transactions",
            ana.GetAsync($"{OpenFinance}/accounts/{accountIds["acc-conta"]}/transactions"));
        var pixId = transactions.GetProperty("transactions").EnumerateArray()
            .Single(x => x.GetProperty("transactionId").GetString() == "t-pix").GetProperty("id").GetGuid();

        await Record("PATCH /open-finance/transactions/{id}/review", ana.PatchAsJsonAsync(
            $"{OpenFinance}/transactions/{pixId}/review", new { review = "confirmed", category = "leisure", personalDescription = "Show" }));

        await WalkHistoryAsync(ana);
        await WalkCategoriesAsync(ana);

        await Record("POST /open-finance/history/reconciliation", ana.PostAsJsonAsync(OpenFinance + "/history/reconciliation", new { }));
        await Record("DELETE /open-finance/connections/{id}", ana.DeleteAsync($"{OpenFinance}/connections/{connectionId}"), HttpStatusCode.NoContent);
    }

    private async Task WalkHistoryAsync(HttpClient ana)
    {
        const string period = "startDate=2026-09-01&endDate=2026-09-30";
        await Record("GET /open-finance/history/filter-options", ana.GetAsync(OpenFinance + "/history/filter-options"));
        await Record("GET /open-finance/history/transactions", ana.GetAsync($"{OpenFinance}/history/transactions?{period}"));
        await Record("GET /open-finance/history/category-summary", ana.GetAsync($"{OpenFinance}/history/category-summary?{period}"));
        await Record("GET /open-finance/history/monthly-summary", ana.GetAsync(OpenFinance + "/history/monthly-summary"));
    }

    private async Task WalkCategoriesAsync(HttpClient ana)
    {
        await Record("POST /open-finance/history/categories/suggest", ana.PostAsJsonAsync(OpenFinance + "/history/categories/suggest", new { }));
        await Record("POST /open-finance/history/merchants/enrich",
            ana.PostAsJsonAsync(OpenFinance + "/history/merchants/enrich", new { }));
        await Record("GET /open-finance/history/category-rules", ana.GetAsync(OpenFinance + "/history/category-rules"));
        await Record("POST /open-finance/history/category-rules/reapply",
            ana.PostAsJsonAsync(OpenFinance + "/history/category-rules/reapply", new { }));
    }

    // Descriptions without a CNPJ: enrichment never calls the real BrasilAPI.
    private static PluggyTransactionsResponse Statement(string accountId, string? cursor)
    {
        (string Id, int Day, string Description, decimal Amount, string Type)[] rows = accountId == "acc-conta"
            ? [("t-salario", 1, "SALARIO EMPRESA", 1000m, "CREDIT"), ("t-pix", 5, "PIX ENVIADO SHOW", -100m, "DEBIT"),
               ("t-fatura", 10, "PAGAMENTO FATURA CARTAO", -300m, "DEBIT"), ("t-aplicacao", 12, "APLICACAO RDB", -50m, "DEBIT")]
            : [("c-mercado", 6, "MERCADO CENTRAL", 80m, "DEBIT"), ("c-pagamento", 10, "PAGAMENTO RECEBIDO", -300m, "CREDIT")];
        var items = rows.Select(x => new PluggyTransaction(x.Id, accountId, new DateTimeOffset(2026, 9, x.Day, 12, 0, 0, TimeSpan.Zero),
            x.Description, x.Amount, "BRL", "POSTED", x.Type)).ToList();
        return new(items.Count, items, null);
    }

    private static object NewEnvelope(Guid installation) => new
    {
        installationId = installation, eventId = Guid.NewGuid(), bank = "nubank", package = "com.nu.production",
        notificationKey = "synthetic-key", postTime = 1L, firstReceivedAt = "2026-10-03T09:00:00-03:00",
        localReceivedDate = "2026-10-03", title = "Teste sintetico", text = "Compra sintetica"
    };

    private static Task<HttpResponseMessage> SendWithVersion(HttpClient client, HttpMethod method, string route, EntityTagHeaderValue version, object body)
    {
        var request = new HttpRequestMessage(method, route) { Content = JsonContent.Create(body) };
        request.Headers.IfMatch.Add(version);
        return client.SendAsync(request);
    }

    private async Task<JsonElement> Record(string route, Task<HttpResponseMessage> call, HttpStatusCode expected = HttpStatusCode.OK)
    {
        using var response = await call;
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{route}: expected {(int)expected}, got {(int)response.StatusCode}. {body}");

        _snapshot.AppendLine($"{route} -> {(int)response.StatusCode}");
        if (body.Length == 0) return default;
        var json = JsonDocument.Parse(body).RootElement.Clone();
        var paths = new SortedSet<string>(StringComparer.Ordinal);
        CollectPaths(json, "", paths);
        foreach (var path in paths) _snapshot.AppendLine("  " + path);
        return json;
    }

    private static void CollectPaths(JsonElement element, string path, SortedSet<string> paths)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                var child = path.Length == 0 ? property.Name : path + "." + property.Name;
                paths.Add(child);
                CollectPaths(property.Value, child, paths);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray()) CollectPaths(item, path + "[]", paths);
        }
    }

    private static void CompareWithSavedSnapshot(string current, [CallerFilePath] string testFile = "")
    {
        var saved = Path.Combine(Path.GetDirectoryName(testFile)!, "ApiContract.txt");
        if (Environment.GetEnvironmentVariable("UPDATE_API_CONTRACT") == "1") File.WriteAllText(saved, current);
        Assert.True(File.Exists(saved), "Generate the snapshot with UPDATE_API_CONTRACT=1 and review the file before committing.");
        Assert.Equal(File.ReadAllText(saved).ReplaceLineEndings(), current.ReplaceLineEndings());
    }
}
