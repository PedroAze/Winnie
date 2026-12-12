using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Assistant.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System.Net;
using System.Net.Http.Json;

namespace Finance.Api.Tests.Assistant;

public sealed class PostgreSqlFactAttribute : FactAttribute
{
    public PostgreSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("FINANCE_TEST_POSTGRES")))
            Skip = "Set FINANCE_TEST_POSTGRES to run the PostgreSQL integration tests.";
    }
}

public class PostgreSqlIntegrationTests
{
    [PostgreSqlFact]
    [Trait("Banco", "PostgreSql")]
    public async Task PersonalMigrationStoresAmountAndVersionInATemporaryDatabase()
    {
        var origin = Environment.GetEnvironmentVariable("FINANCE_TEST_POSTGRES")!;
        var bankName = "finance_tests_" + Guid.NewGuid().ToString("N");
        var admin = new NpgsqlConnectionStringBuilder(origin) { Database = "postgres", Pooling = false };
        var target = new NpgsqlConnectionStringBuilder(origin) { Database = bankName, Pooling = false };

        await using var connection = new NpgsqlConnection(admin.ConnectionString);
        await connection.OpenAsync();
        await using (var create = new NpgsqlCommand($"CREATE DATABASE \"{bankName}\"", connection))
            await create.ExecuteNonQueryAsync();

        try
        {
            var options = new DbContextOptionsBuilder<AssistantDbContext>()
                .UseNpgsql(target.ConnectionString).Options;
            await using var db = new AssistantDbContext(options);
            await db.Database.MigrateAsync();

            var person = new ApplicationUser { UserName = "teste@example.test", NormalizedUserName = "TESTE@EXAMPLE.TEST" };
            var profile = new Person(person.Id, "Pessoa de teste");
            var installation = new Installation(Guid.NewGuid(), person.Id);
            var now = DateTimeOffset.UtcNow;
            var observation = new CapturedNotification(Guid.NewGuid(), person.Id, installation.Id, Guid.NewGuid(), "itau", "fixture.postgres", now, now, "hmac-fixture");
            observation.AwaitReview("formato_nao_validado");
            var movement = observation.Confirm(new(123.45m, "BRL", "outflow", new DateOnly(2026, 10, 23)), now);

            db.Users.Add(person);
            db.People.Add(profile);
            db.Installations.Add(installation);
            db.CapturedNotifications.Add(observation);
            db.PersonalTransactions.Add(PersonalTransactionRecord.From(movement));
            await db.SaveChangesAsync();

            var saved = await db.PersonalTransactions.IgnoreQueryFilters().SingleAsync();
            Assert.Equal(123.45m, saved.ToDomain().Amount);
            Assert.Equal(8, saved.Version.Length);
        }
        finally
        {
            await using var remove = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{bankName}\" WITH (FORCE)", connection);
            await remove.ExecuteNonQueryAsync();
        }
    }

    [PostgreSqlFact]
    [Trait("Banco", "PostgreSql")]
    public async Task ApiAuthenticatesIsolatesPeopleAndRejectsConcurrentConfirmations()
    {
        using var fixture = new AssistantFixture();
        using var api = new AssistantApiScenario(fixture);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        using var bia = await api.PreparePerson(fixture.PersonB, fixture, "Bia");

        var anaProfile = await ana.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/assistant/profile");
        var biaProfile = await bia.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/assistant/profile");
        Assert.Equal("Ana", anaProfile.GetProperty("displayName").GetString());
        Assert.Equal("Bia", biaProfile.GetProperty("displayName").GetString());

        var pendingReviewId = await SeedPendingReview(api, fixture);
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistant/pending-reviews/{pendingReviewId}")).StatusCode);

        var detail = await ana.GetAsync($"/api/assistant/pending-reviews/{pendingReviewId}");
        var etag = detail.Headers.ETag!.ToString();
        var input = new { amount = "12.34", currency = "BRL", type = "outflow", date = "2026-10-03", category = "food", source = "Teste", description = "Teste" };
        var responses = await Task.WhenAll(
            Confirm(ana, pendingReviewId, input, etag),
            Confirm(ana, pendingReviewId, input, etag));

        Assert.Single(responses, x => x.StatusCode == HttpStatusCode.OK);
        Assert.All(responses.Where(x => x.StatusCode != HttpStatusCode.OK), x => Assert.Contains(x.StatusCode, new[] { HttpStatusCode.PreconditionFailed, HttpStatusCode.NotFound }));
        await using var db = fixture.Context();
        Assert.Single(await db.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
    }

    // The domain names the C# property; the response must name the field of the JSON that was sent.
    [PostgreSqlFact]
    [Trait("Banco", "PostgreSql")]
    public async Task InvalidConfirmationPointsToTheRequestField()
    {
        using var fixture = new AssistantFixture();
        using var api = new AssistantApiScenario(fixture);
        using var ana = await api.PreparePerson(fixture.PersonA, fixture, "Ana");
        var pendingReviewId = await SeedPendingReview(api, fixture);
        var etag = (await ana.GetAsync($"/api/assistant/pending-reviews/{pendingReviewId}")).Headers.ETag!.ToString();

        var cases = new (object Input, string Code, string Campo)[]
        {
            (new { amount = (string?)null, currency = "BRL", type = "outflow", date = "2026-10-03" }, "invalid_amount", "amount"),
            (new { amount = "12.34", currency = "BRL", type = "outflow", date = "03/10/2026" }, "invalid_input", "date"),
            (new { amount = "12.34", currency = "BRL", type = "outflow", date = "2026-10-03", category = "inexistente" }, "invalid_input", "category"),
            (new { amount = "12.34", currency = "USD", type = "outflow", date = "2026-10-03" }, "invalid_input", "currency"),
        };
        foreach (var (input, code, field) in cases)
        {
            var response = await Confirm(ana, pendingReviewId, input, etag);
            var problem = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal(code, problem.GetProperty("code").GetString());
            Assert.Equal($"Campo invalido: {field}.", problem.GetProperty("detail").GetString());
        }
    }

    private static async Task<Guid> SeedPendingReview(AssistantApiScenario api, AssistantFixture fixture)
    {
        await using var db = fixture.Context();
        var person = await db.Users.SingleAsync(x => x.Email == fixture.PersonA.Email);
        var installation = new Installation(Guid.NewGuid(), person.Id);
        var now = fixture.Clock.GetUtcNow();
        var observation = new CapturedNotification(Guid.NewGuid(), person.Id, installation.Id, Guid.NewGuid(), "nubank", "fixture.postgres", now, now, "hmac-fixture");
        observation.AwaitReview("formato_nao_validado");
        db.Installations.Add(installation);
        db.CapturedNotifications.Add(observation);
        using var scope = api.Factory.Services.CreateScope();
        var protection = scope.ServiceProvider.GetRequiredService<NotificationTextProtector>();
        db.Entry(observation).Property<string?>("ProtectedText").CurrentValue = protection.Protect(person.Id, observation.Id, "evidencia sintetica");
        await db.SaveChangesAsync();
        return observation.Id;
    }

    private static Task<HttpResponseMessage> Confirm(HttpClient client, Guid id, object input, string etag)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation") { Content = JsonContent.Create(input) };
        request.Headers.TryAddWithoutValidation("If-Match", etag);
        return client.SendAsync(request);
    }
}
