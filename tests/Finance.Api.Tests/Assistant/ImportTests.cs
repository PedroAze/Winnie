using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
namespace Finance.Api.Tests.Assistant;
public class ImportTests
{
    private static object NewEnvelope(Guid installation, Guid notificationEvent, string text = "Compra sintetica") => new
    {
        installationId = installation, eventId = notificationEvent, bank = "nubank", package = "com.nu.production",
        notificationKey = "synthetic-key", postTime = 1L, firstReceivedAt = "2026-10-04T09:00:00-03:00",
        localReceivedDate = "2026-10-04", title = "Teste sintetico", text = text
    };
    [Fact] public async Task RedeliveryKeepsThePendingReviewAndConflictDoesNotOverwrite()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "Pessoa A");
        var installation = Guid.NewGuid(); var notificationEvent = Guid.NewGuid();
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync($"/api/assistant/installations/{installation}", new { sources = new[] { "nubank" }, captureEnabled = true })).StatusCode);
        var first = await client.PostAsJsonAsync("/api/assistant/notifications", NewEnvelope(installation, notificationEvent));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("pending", (await first.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("status").GetString());
        for (var i = 0; i < 10; i++) Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/assistant/notifications", NewEnvelope(installation, notificationEvent))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/assistant/notifications", NewEnvelope(installation, notificationEvent, "Outro texto"))).StatusCode);
        var list = await client.GetFromJsonAsync<JsonElement>("/api/assistant/pending-reviews");
        Assert.Single(list.GetProperty("items").EnumerateArray());
        var id = list.GetProperty("items")[0].GetProperty("id").GetString();
        var detail = await client.GetAsync("/api/assistant/pending-reviews/" + id);
        using var request = new HttpRequestMessage(HttpMethod.Delete, "/api/assistant/pending-reviews/" + id);
        request.Headers.IfMatch.Add(detail.Headers.ETag!);
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(request)).StatusCode);
        var retry = await client.PostAsJsonAsync("/api/assistant/notifications", NewEnvelope(installation, notificationEvent));
        Assert.Equal("discarded", (await retry.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("status").GetString());
    }
    // The app reads these names; renaming a C# property must not change them silently.
    [Fact]
    public async Task ImportResponseKeepsTheNamesTheAppReads()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "Pessoa A");
        var installation = Guid.NewGuid(); var notificationEvent = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistant/installations/{installation}", new { sources = new[] { "nubank" }, captureEnabled = true });

        var response = await (await client.PostAsJsonAsync("/api/assistant/notifications", NewEnvelope(installation, notificationEvent)))
            .Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(notificationEvent, response.GetProperty("eventId").GetGuid());
        Assert.NotEqual(Guid.Empty, response.GetProperty("notificationId").GetGuid());
        Assert.Equal(["eventId", "notificationId", "status"], response.EnumerateObject().Select(x => x.Name));
    }

    [Fact] public async Task InstallationIsNotTransferredBetweenPeopleAndDisabledCaptureIsIgnored()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var a = await api.PreparePerson(fixture.PersonA, fixture, "A"); using var b = await api.PreparePerson(fixture.PersonB, fixture, "B");
        var id = Guid.NewGuid(); var config = new { sources = new[] { "nubank" }, captureEnabled = false };
        Assert.Equal(HttpStatusCode.OK, (await a.PutAsJsonAsync($"/api/assistant/installations/{id}", config)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await b.PutAsJsonAsync($"/api/assistant/installations/{id}", config)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await a.PostAsJsonAsync("/api/assistant/notifications", NewEnvelope(id, Guid.NewGuid()))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await b.PostAsJsonAsync("/api/assistant/notifications", NewEnvelope(id, Guid.NewGuid()))).StatusCode);
    }
    [Fact] public async Task RacingResendsCreateOnlyOnePendingReview()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "A");
        var id = Guid.NewGuid(); var notificationEvent = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistant/installations/{id}", new { sources = new[] { "nubank" }, captureEnabled = true });
        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => client.PostAsJsonAsync("/api/assistant/notifications", NewEnvelope(id, notificationEvent))));
        Assert.Single(results, x => x.StatusCode == HttpStatusCode.Created);
        Assert.All(results, x => Assert.True(x.StatusCode is HttpStatusCode.Created or HttpStatusCode.OK));
    }
    [Theory]
    [InlineData("package", "outro.app", 403)]
    [InlineData("localReceivedDate", "2026-10-05", 400)]
    [InlineData("status", "confirmed", 400)]
    [InlineData("relatedEventId", "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa", 400)]
    public async Task InvalidEnvelopeCreatesNoPendingReview(string field, string amount, int expected)
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "A");
        var id = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistant/installations/{id}", new { sources = new[] { "nubank" }, captureEnabled = true });
        var json = JsonSerializer.SerializeToNode(NewEnvelope(id, Guid.NewGuid()))!;
        json[field] = amount;
        Assert.Equal(expected, (int)(await client.PostAsJsonAsync("/api/assistant/notifications", json)).StatusCode);
        var list = await client.GetFromJsonAsync<JsonElement>("/api/assistant/pending-reviews");
        Assert.Empty(list.GetProperty("items").EnumerateArray());
    }

    // An envelope with the old (Portuguese) names may still be in the phone queue when the Api
    // is updated: it is rejected with 400, no pending review is created, and the app drops it.
    [Fact]
    public async Task EnvelopeWithOldNamesIsRejectedWithoutCreatingAPendingReview()
    {
        using var fixture = new AssistantFixture(); using var api = new AssistantApiScenario(fixture);
        using var client = await api.PreparePerson(fixture.PersonA, fixture, "A");
        var id = Guid.NewGuid();
        await client.PutAsJsonAsync($"/api/assistant/installations/{id}", new { sources = new[] { "nubank" }, captureEnabled = true });
        var old = new
        {
            instalacaoId = id, eventoId = Guid.NewGuid(), banco = "nubank", pacote = "com.nu.production",
            chaveNotificacao = "synthetic-key", postTime = 1L, primeiroRecebimento = "2026-10-04T09:00:00-03:00",
            dataLocalRecebimento = "2026-10-04", titulo = "Teste sintetico", texto = "Compra sintetica",
        };

        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/assistant/notifications", old)).StatusCode);
        var list = await client.GetFromJsonAsync<JsonElement>("/api/assistant/pending-reviews");
        Assert.Empty(list.GetProperty("items").EnumerateArray());
    }
}
