using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text.Json;

namespace Finance.Api.Tests.Lab;

public class InputContractTests
{
    [Fact]
    [Trait("Cenario", "EC-06")]
    public async Task UnexpectedFailureHidesInternalDetails()
    {
        using var fixture = new SqlServerFixture();
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ModoAplicacao", "Laboratorio");
            builder.UseEnvironment("Development");
            builder.UseSetting("ConnectionStrings:Finance", fixture.ConnectionString);
            builder.ConfigureServices(services => services.AddTransient<IStartupFilter, TestFailure>());
        });
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/falha-somente-no-host-de-teste");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var text = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("SEGREDO_INTERNO", text);
        Assert.DoesNotContain("InvalidOperationException", text);
        using var json = JsonDocument.Parse(text);
        Assert.Equal("internal_error", json.RootElement.GetProperty("code").GetString());
        Assert.Equal(500, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("about:blank", json.RootElement.GetProperty("type").GetString());
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("detail").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("title").GetString()));
    }

    private sealed class TestFailure : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.Run(_ => throw new InvalidOperationException("SEGREDO_INTERNO"));
        };
    }

    [Theory]
    [InlineData("")]
    [InlineData("{")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("42")]
    [InlineData("{\"Holder\":\"Ana\"}")]
    [InlineData("{\"holder\":\"Ana\",\"saldo\":100}")]
    [InlineData("{\"holder\":\"Ana\",\"id\":\"x\"}")]
    [InlineData("{\"holder\":\"Ana\",\"holder\":\"Maria\"}")]
    [Trait("Cenario", "EC-01")]
    [Trait("Cenario", "EC-03")]
    public async Task CreateRejectsAnInvalidStructure(string body)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Post("/api/accounts", body),
            HttpStatusCode.BadRequest, "invalid_request");
    }

    [Theory]
    [InlineData("text/plain")]
    [InlineData("application/xml")]
    public async Task CreateRejectsAnIncompatibleMediaType(string mediaType)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Post("/api/accounts", "{\"holder\":\"Ana\"}", mediaType),
            HttpStatusCode.UnsupportedMediaType, "invalid_content_type");
    }

    public static TheoryData<string, string> InvalidBodies => new()
    {
        { "", "invalid_request" }, { "{", "invalid_request" },
        { "[]", "invalid_request" }, { "null", "invalid_request" },
        { "{}", "invalid_amount" }, { "{\"amount\":null}", "invalid_amount" },
        { "{\"amount\":100.00}", "invalid_amount" }, { "{\"amount\":true}", "invalid_amount" },
        { "{\"amount\":\"1e2\"}", "invalid_amount" }, { "{\"amount\":\"10,00\"}", "invalid_amount" },
        { "{\"amount\":\"+10\"}", "invalid_amount" }, { "{\"amount\":\" 10\"}", "invalid_amount" },
        { "{\"amount\":\"NaN\"}", "invalid_amount" }, { "{\"amount\":\"Infinity\"}", "invalid_amount" },
        { "{\"amount\":\"10.\"}", "invalid_amount" }, { "{\"amount\":\".1\"}", "invalid_amount" },
        { "{\"amount\":\"-0.00\"}", "invalid_amount" }, { "{\"amount\":\"١\"}", "invalid_amount" },
        { "{\"amount\":\"79228162514264337593543950335.01\"}", "invalid_amount" },
        { "{\"amount\":\"0.01000000000000000000000000001\"}", "invalid_amount" },
        { "{\"amount\":\"10.00\",\"amount\":\"20.00\"}", "invalid_request" },
        { "{\"amount\":\"10\",\"saldo\":\"999\"}", "invalid_request" },
        { "{\"amount\":\"10\",\"holder\":\"Maria\"}", "invalid_request" },
        { "{\"Amount\":\"10\"}", "invalid_request" }
    };

    [Theory]
    [MemberData(nameof(InvalidBodies))]
    [Trait("Cenario", "EC-01")]
    [Trait("Cenario", "EC-02")]
    [Trait("Cenario", "EC-03")]
    public async Task DepositWithAnInvalidContractIsRejectedWithoutChanges(string body, string code)
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Error(await api.Post($"/api/accounts/{id}/deposits", body),
            HttpStatusCode.BadRequest, code);
        await api.Find(id, "0.00");
    }

    [Theory]
    [InlineData("{\"amount\":\"-10\"}", 404, "account_not_found")]
    [InlineData("{\"amount\":100}", 400, "invalid_amount")]
    [InlineData("{\"amount\":\"1e2\"}", 400, "invalid_amount")]
    [InlineData("{\"amount\":\"79228162514264337593543950335.01\"}", 404, "account_not_found")]
    public async Task DepositWithCombinedErrorsRespectsPrecedence(string body, int status, string code)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Post($"/api/accounts/{Guid.NewGuid():D}/deposits", body),
            (HttpStatusCode)status, code);
    }

    [Fact]
    public async Task DepositWithoutContentTypeIsRejected()
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        using var content = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes("{\"amount\":\"10\"}"));
        await LabApiScenario.Error(await api.Client.PostAsync($"/api/accounts/{id}/deposits", content),
            HttpStatusCode.UnsupportedMediaType, "invalid_content_type");
        await api.Find(id, "0.00");
    }

    [Theory]
    [MemberData(nameof(InvalidBodies))]
    [Trait("Cenario", "EC-01")]
    [Trait("Cenario", "EC-02")]
    [Trait("Cenario", "EC-03")]
    public async Task WithdrawalWithAnInvalidContractIsRejectedWithoutChanges(string body, string code)
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Error(await api.Post($"/api/accounts/{id}/withdrawals", body),
            HttpStatusCode.BadRequest, code);
        await api.Find(id, "0.00");
    }

    [Theory]
    [InlineData("deposits")]
    [InlineData("withdrawals")]
    public async Task MovementWithAnInvalidIdReturns400(string operation)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Post($"/api/accounts/abc/{operation}", "{\"amount\":\"10\"}"),
            HttpStatusCode.BadRequest, "invalid_id");
    }

    [Theory]
    [InlineData("text/plain")]
    [InlineData("application/xml")]
    public async Task WithdrawalRejectsAnIncompatibleMediaType(string mediaType)
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Error(await api.Post($"/api/accounts/{id}/withdrawals", "{\"amount\":\"10\"}", mediaType),
            HttpStatusCode.UnsupportedMediaType, "invalid_content_type");
        await api.Find(id, "0.00");
    }
}
