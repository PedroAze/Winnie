using System.Net.Http.Json;
using System.Text.Json;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
namespace Finance.Api.Tests.Assistant;

public class ReviewIsolationTests
{
    [Theory]
    [InlineData("/api/assistant/pending-reviews")]
    [InlineData("/api/assistant/pending-reviews/11111111-1111-1111-1111-111111111111")]
    [InlineData("/api/assistant/transactions/11111111-1111-1111-1111-111111111111")]
    public async Task ReviewRequiresAuthentication(string route)
    {
        using var fixture = new AssistantFixture();
        using var api = new AssistantApiScenario(fixture);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.GetAsync(route)).StatusCode);
    }

    private static object TransactionBody(string amount = "12.34", string date = "2026-10-03") => new { amount = amount, currency = "BRL", type = "outflow", date = date, category = "food", source = "Mercado", description = "Compra de teste" };

    private static async Task<Guid> Seed(AssistantApiScenario api, AssistantFixture fixture, TestPerson person)
    {
        await using var db = fixture.Context();
        var personId = (await db.Users.SingleAsync(x => x.Email == person.Email)).Id;
        var installation = new Installation(Guid.NewGuid(), personId);
        var obs = new CapturedNotification(Guid.NewGuid(), personId, installation.Id, Guid.NewGuid(), "bradesco", "fixture.sintetica", fixture.Clock.GetUtcNow(), fixture.Clock.GetUtcNow(), Guid.NewGuid().ToString("N"));
        obs.AwaitReview("formato_nao_validado");
        db.Installations.Add(installation); db.CapturedNotifications.Add(obs);
        using var scope = api.Factory.Services.CreateScope();
        var protection = scope.ServiceProvider.GetRequiredService<NotificationTextProtector>();
        db.Entry(obs).Property<string?>("ProtectedText").CurrentValue = protection.Protect(personId, obs.Id, "EVIDENCIA_SINTETICA");
        await db.SaveChangesAsync();
        return obs.Id;
    }

    private static async Task<HttpResponseMessage> Send(HttpClient client, HttpMethod method, string url, object? body = null, string? etag = null)
    {
        using var request = new HttpRequestMessage(method, url);
        if (body is not null) request.Content = JsonContent.Create(body);
        if (etag is not null) request.Headers.TryAddWithoutValidation("If-Match", etag);
        return await client.SendAsync(request);
    }

    [Fact]
    public async Task TwoPeopleNeitherReadNorChangeEachOthersData()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        using var bia = await api.PreparePerson(fixture.PersonB, fixture, "Bia");
        var id = await Seed(api, fixture, fixture.PersonA);
        var before = await ana.GetAsync($"/api/assistant/pending-reviews/{id}");
        var etag = before.Headers.ETag!.ToString();
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistant/pending-reviews/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Send(bia, HttpMethod.Delete, $"/api/assistant/pending-reviews/{id}", etag: etag)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Send(bia, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", TransactionBody(), etag)).StatusCode);
        var after = await ana.GetAsync($"/api/assistant/pending-reviews/{id}");
        Assert.Equal(etag, after.Headers.ETag!.ToString());
        Assert.Equal(await before.Content.ReadAsStringAsync(), await after.Content.ReadAsStringAsync());
        var list = await bia.GetFromJsonAsync<JsonElement>("/api/assistant/pending-reviews");
        Assert.Equal(0, list.GetProperty("items").GetArrayLength());
        var confirmed = await Send(ana, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", TransactionBody(), etag);
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        var m = await confirmed.Content.ReadFromJsonAsync<JsonElement>();
        var mid = m.GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistant/transactions/{mid}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Send(bia, HttpMethod.Put, $"/api/assistant/transactions/{mid}", TransactionBody("200"), confirmed.Headers.ETag!.ToString())).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Send(bia, HttpMethod.Delete, $"/api/assistant/transactions/{mid}", etag: confirmed.Headers.ETag!.ToString())).StatusCode);
        var own = await ana.GetFromJsonAsync<JsonElement>($"/api/assistant/transactions/{mid}");
        Assert.Equal("12.34", own.GetProperty("amount").GetString());
    }

    [Fact]
    public async Task ReviewRejectsInvalidAndConflictWithoutChangesAndClearsEvidence()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        var id = await Seed(api, fixture, fixture.PersonA);
        var query = await client.GetAsync($"/api/assistant/pending-reviews/{id}");
        var etag = query.Headers.ETag!.ToString();
        Assert.Equal((HttpStatusCode)428, (await Send(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", TransactionBody())).StatusCode);
        foreach (var amount in new[] { "0", "-1", "0.001", "79228162514264337593543950335.01", "1e2" })
            Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Send(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", TransactionBody(amount), etag)).StatusCode);
        var untouched = await client.GetAsync($"/api/assistant/pending-reviews/{id}");
        Assert.Equal(etag, untouched.Headers.ETag!.ToString());
        Assert.Equal(await query.Content.ReadAsStringAsync(), await untouched.Content.ReadAsStringAsync());
        var response = await Send(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", TransactionBody(), etag);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var movement = await response.Content.ReadFromJsonAsync<JsonElement>();
        var mid = movement.GetProperty("id").GetGuid();
        var initialVersion = response.Headers.ETag!.ToString();
        var corrected = await Send(client, HttpMethod.Put, $"/api/assistant/transactions/{mid}", TransactionBody("10", "2026-09-30"), initialVersion);
        Assert.Equal(HttpStatusCode.OK, corrected.StatusCode);
        Assert.NotEqual(initialVersion, corrected.Headers.ETag!.ToString());
        Assert.Equal(HttpStatusCode.PreconditionFailed, (await Send(client, HttpMethod.Put, $"/api/assistant/transactions/{mid}", TransactionBody("999"), initialVersion)).StatusCode);
        await using (var db = fixture.Context())
        {
            var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync(x => x.Id == id);
            Assert.Null(db.Entry(obs).Property<string?>("ProtectedText").CurrentValue);
            var saved = await db.PersonalTransactions.IgnoreQueryFilters().SingleAsync();
            Assert.Equal(10m, saved.ToDomain().Amount);
            Assert.Equal(new DateOnly(2026, 9, 30), saved.Date);
        }
        Assert.Equal(HttpStatusCode.NoContent, (await Send(client, HttpMethod.Delete, $"/api/assistant/transactions/{mid}", etag: corrected.Headers.ETag!.ToString())).StatusCode);
        await using var after = fixture.Context();
        Assert.Empty(await after.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
        Assert.Equal("deleted", (await after.CapturedNotifications.IgnoreQueryFilters().SingleAsync()).Status);
    }

    [Fact]
    public async Task ExpirationBlocksConfirmationAndErasesText()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        var id = await Seed(api, fixture, fixture.PersonA);
        fixture.Clock.Advance(TimeSpan.FromDays(30));
        using var renewed = await api.LogIn(fixture.PersonA);
        Assert.Equal(HttpStatusCode.Gone, (await renewed.GetAsync($"/api/assistant/pending-reviews/{id}")).StatusCode);
        await using var db = fixture.Context();
        var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
        Assert.Equal("expired", obs.Status);
        Assert.Null(db.Entry(obs).Property<string?>("ProtectedText").CurrentValue);
        Assert.Empty(await db.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
    }

    [Fact]
    public async Task TwoConcurrentConfirmationsDoNotCreateTwoTransactions()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        var id = await Seed(api, fixture, fixture.PersonA);
        var query = await client.GetAsync($"/api/assistant/pending-reviews/{id}");
        var etag = query.Headers.ETag!.ToString();
        var responses = await Task.WhenAll(
            Send(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", TransactionBody(), etag),
            Send(client, HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation", TransactionBody(), etag));
        Assert.Single(responses, x => x.StatusCode == HttpStatusCode.OK);
        Assert.All(responses.Where(x => x.StatusCode != HttpStatusCode.OK), x => Assert.Contains(x.StatusCode, new[] { HttpStatusCode.PreconditionFailed, HttpStatusCode.NotFound }));
        await using var db = fixture.Context();
        Assert.Single(await db.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
    }

    [Fact]
    public async Task DiscardRemovesTextAndCreatesNoRecord()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        var id = await Seed(api, fixture, fixture.PersonA);
        var query = await client.GetAsync($"/api/assistant/pending-reviews/{id}");
        Assert.Equal(HttpStatusCode.NoContent, (await Send(client, HttpMethod.Delete, $"/api/assistant/pending-reviews/{id}", etag: query.Headers.ETag!.ToString())).StatusCode);
        await using var db = fixture.Context();
        var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
        Assert.Equal("discarded", obs.Status);
        Assert.Null(db.Entry(obs).Property<string?>("ProtectedText").CurrentValue);
        Assert.Empty(await db.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
    }

    [Fact]
    public async Task MaintenanceExpiresTextWithoutWaitingForThePersonToRead()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        await Seed(api, fixture, fixture.PersonA);
        fixture.Clock.Advance(TimeSpan.FromDays(30));
        var service = api.Factory.Services.GetServices<Microsoft.Extensions.Hosting.IHostedService>().OfType<PendingReviewExpirationService>().Single();
        Assert.Equal(1, await service.ExpireBatchAsync(CancellationToken.None));
        await using var db = fixture.Context();
        var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
        Assert.Equal("expired", obs.Status);
        Assert.Null(db.Entry(obs).Property<string?>("ProtectedText").CurrentValue);
    }

    [Fact]
    public async Task KeyLossNeitherErasesNorReinterpretsEvidence()
    {
        using var fixture = new AssistantFixture();
        Guid id;
        string protectedText;
        using (var api = new AssistantApiScenario(fixture))
        {
            using var client = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
            id = await Seed(api, fixture, fixture.PersonA);
            await using var db = fixture.Context();
            var obs = await db.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
            protectedText = db.Entry(obs).Property<string?>("ProtectedText").CurrentValue!;
            Assert.DoesNotContain("EVIDENCIA_SINTETICA", protectedText);
        } // The fixture removes this host's temporary keyring.
        using var withoutKey = new AssistantApiScenario(fixture);
        using var newLogin = await withoutKey.LogIn(fixture.PersonA);
        var response = await newLogin.GetAsync($"/api/assistant/pending-reviews/{id}");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain("EVIDENCIA_SINTETICA", await response.Content.ReadAsStringAsync());
        await using var untouched = fixture.Context();
        var record = await untouched.CapturedNotifications.IgnoreQueryFilters().SingleAsync();
        Assert.Equal("pending", record.Status);
        Assert.Equal(protectedText, untouched.Entry(record).Property<string?>("ProtectedText").CurrentValue);
    }
}
