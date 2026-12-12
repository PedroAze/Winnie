using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Finance.Api.Tests.Lab;

internal sealed class LabApiScenario : IDisposable
{
    public WebApplicationFactory<Program> Factory { get; }
    private readonly SqlServerFixture? _owned;
    public HttpClient Client { get; }

    public LabApiScenario(SqlServerFixture? fixture = null, Action<IServiceCollection>? services = null,
        string? connection = null)
    {
        if (fixture is null && connection is null) fixture = _owned = new SqlServerFixture();
        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ModoAplicacao", "Laboratorio");
            builder.UseSetting("ConnectionStrings:Finance", connection ?? fixture!.ConnectionString);
            if (services is not null) builder.ConfigureServices(services);
        });
        Client = Factory.CreateClient();
    }

    public static void Intercept(IServiceCollection services, SqlServerFixture fixture, params IInterceptor[] interceptors)
    {
        services.RemoveAll<DbContextOptions<FinanceDbContext>>();
        services.RemoveAll<IDbContextFactory<FinanceDbContext>>();
        services.RemoveAll<FinanceDbContext>();
        services.AddDbContextFactory<FinanceDbContext>(options =>
            options.UseSqlServer(fixture.ConnectionString).AddInterceptors(interceptors));
    }

    public Task<HttpResponseMessage> Post(string path, string json, string mediaType = "application/json") =>
        Client.PostAsync(path, new StringContent(json, Encoding.UTF8, mediaType));

    public async Task<string> Create(string holder = "Ana")
    {
        var response = await Client.PostAsJsonAsync("/api/contas", new { titular = holder });
        var account = await Account(response, HttpStatusCode.Created, "0.00", holder.Trim());
        var id = account.GetProperty("id").GetString()!;
        Assert.Equal("/api/contas/" + id, response.Headers.Location?.OriginalString);
        return id;
    }

    public Task<HttpResponseMessage> Move(string id, string operation, string amount) =>
        Client.PostAsJsonAsync($"/api/contas/{id}/{operation}", new { valor = amount });

    public async Task Find(string id, string balance, string holder = "Ana")
    {
        var response = await Client.GetAsync("/api/contas/" + id);
        var account = await Account(response, HttpStatusCode.OK, balance, holder);
        Assert.Equal(id.ToLowerInvariant(), account.GetProperty("id").GetString());
    }

    public static async Task<JsonElement> Account(HttpResponseMessage response, HttpStatusCode status,
        string balance, string holder = "Ana")
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var json = document.RootElement;
        var id = json.GetProperty("id").GetString();
        Assert.True(Guid.TryParseExact(id, "D", out var guid));
        Assert.NotEqual(Guid.Empty, guid);
        Assert.Equal(guid.ToString("D"), id);
        Assert.Equal(holder, json.GetProperty("titular").GetString());
        Assert.Equal(balance, json.GetProperty("saldo").GetString());
        Assert.Equal("BRL", json.GetProperty("moeda").GetString());
        Assert.Equal(4, json.EnumerateObject().Count());
        return json.Clone();
    }

    public static async Task Error(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("about:blank", json.RootElement.GetProperty("type").GetString());
        Assert.Equal((int)status, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(code, json.RootElement.GetProperty("codigo").GetString());
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("title").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("detail").GetString()));
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
        _owned?.Dispose();
    }
}
