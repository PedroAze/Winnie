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
        Assert.Equal("erro_interno", json.RootElement.GetProperty("codigo").GetString());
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
    [InlineData("{\"Titular\":\"Ana\"}")]
    [InlineData("{\"titular\":\"Ana\",\"saldo\":100}")]
    [InlineData("{\"titular\":\"Ana\",\"id\":\"x\"}")]
    [InlineData("{\"titular\":\"Ana\",\"titular\":\"Maria\"}")]
    [Trait("Cenario", "EC-01")]
    [Trait("Cenario", "EC-03")]
    public async Task CreateRejectsAnInvalidStructure(string body)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Post("/api/contas", body),
            HttpStatusCode.BadRequest, "requisicao_invalida");
    }

    [Theory]
    [InlineData("text/plain")]
    [InlineData("application/xml")]
    public async Task CreateRejectsAnIncompatibleMediaType(string mediaType)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Post("/api/contas", "{\"titular\":\"Ana\"}", mediaType),
            HttpStatusCode.UnsupportedMediaType, "tipo_conteudo_invalido");
    }

    public static TheoryData<string, string> InvalidBodies => new()
    {
        { "", "requisicao_invalida" }, { "{", "requisicao_invalida" },
        { "[]", "requisicao_invalida" }, { "null", "requisicao_invalida" },
        { "{}", "valor_invalido" }, { "{\"valor\":null}", "valor_invalido" },
        { "{\"valor\":100.00}", "valor_invalido" }, { "{\"valor\":true}", "valor_invalido" },
        { "{\"valor\":\"1e2\"}", "valor_invalido" }, { "{\"valor\":\"10,00\"}", "valor_invalido" },
        { "{\"valor\":\"+10\"}", "valor_invalido" }, { "{\"valor\":\" 10\"}", "valor_invalido" },
        { "{\"valor\":\"NaN\"}", "valor_invalido" }, { "{\"valor\":\"Infinity\"}", "valor_invalido" },
        { "{\"valor\":\"10.\"}", "valor_invalido" }, { "{\"valor\":\".1\"}", "valor_invalido" },
        { "{\"valor\":\"-0.00\"}", "valor_invalido" }, { "{\"valor\":\"١\"}", "valor_invalido" },
        { "{\"valor\":\"79228162514264337593543950335.01\"}", "valor_invalido" },
        { "{\"valor\":\"0.01000000000000000000000000001\"}", "valor_invalido" },
        { "{\"valor\":\"10.00\",\"valor\":\"20.00\"}", "requisicao_invalida" },
        { "{\"valor\":\"10\",\"saldo\":\"999\"}", "requisicao_invalida" },
        { "{\"valor\":\"10\",\"titular\":\"Maria\"}", "requisicao_invalida" },
        { "{\"Valor\":\"10\"}", "requisicao_invalida" }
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
        await LabApiScenario.Error(await api.Post($"/api/contas/{id}/depositos", body),
            HttpStatusCode.BadRequest, code);
        await api.Find(id, "0.00");
    }

    [Theory]
    [InlineData("{\"valor\":\"-10\"}", 404, "conta_nao_encontrada")]
    [InlineData("{\"valor\":100}", 400, "valor_invalido")]
    [InlineData("{\"valor\":\"1e2\"}", 400, "valor_invalido")]
    [InlineData("{\"valor\":\"79228162514264337593543950335.01\"}", 404, "conta_nao_encontrada")]
    public async Task DepositWithCombinedErrorsRespectsPrecedence(string body, int status, string code)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Post($"/api/contas/{Guid.NewGuid():D}/depositos", body),
            (HttpStatusCode)status, code);
    }

    [Fact]
    public async Task DepositWithoutContentTypeIsRejected()
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        using var content = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes("{\"valor\":\"10\"}"));
        await LabApiScenario.Error(await api.Client.PostAsync($"/api/contas/{id}/depositos", content),
            HttpStatusCode.UnsupportedMediaType, "tipo_conteudo_invalido");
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
        await LabApiScenario.Error(await api.Post($"/api/contas/{id}/saques", body),
            HttpStatusCode.BadRequest, code);
        await api.Find(id, "0.00");
    }

    [Theory]
    [InlineData("depositos")]
    [InlineData("saques")]
    public async Task MovementWithAnInvalidIdReturns400(string operation)
    {
        using var api = new LabApiScenario();
        await LabApiScenario.Error(await api.Post($"/api/contas/abc/{operation}", "{\"valor\":\"10\"}"),
            HttpStatusCode.BadRequest, "identificador_invalido");
    }

    [Theory]
    [InlineData("text/plain")]
    [InlineData("application/xml")]
    public async Task WithdrawalRejectsAnIncompatibleMediaType(string mediaType)
    {
        using var api = new LabApiScenario();
        var id = await api.Create();
        await LabApiScenario.Error(await api.Post($"/api/contas/{id}/saques", "{\"valor\":\"10\"}", mediaType),
            HttpStatusCode.UnsupportedMediaType, "tipo_conteudo_invalido");
        await api.Find(id, "0.00");
    }
}
