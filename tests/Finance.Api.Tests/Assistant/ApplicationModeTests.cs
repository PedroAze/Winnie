using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Finance.Api.Tests.Assistant;

public class ApplicationModeTests
{
    private const string Lab = "Server=.\\SQLEXPRESS;Database=FinanceEstudos;Integrated Security=True;TrustServerCertificate=True";
    private const string Personal = "Host=localhost;Port=5432;Database=finance_mode_tests;Username=test;Password=test";

    private static WebApplicationFactory<Program> Factory(string? mode, string? personal = Personal) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ModoAplicacao", mode ?? "");
            builder.UseSetting("ConnectionStrings:Finance", Lab);
            builder.UseSetting("ConnectionStrings:Assistente", personal ?? "");
            builder.UseSetting("Assistente:Banco:Provedor", "PostgreSql");
        });

    [Theory]
    [InlineData("/api/accounts")]
    [InlineData("/")]
    [InlineData("/index.html")]
    public async Task AssistantDoesNotExposeTheLab(string route)
    {
        using var factory = Factory("Assistente");
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(route)).StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Laboratorio")]
    public async Task MissingModeKeepsTheLabPage(string? mode)
    {
        using var factory = Factory(mode);
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
    }

    [Theory]
    [InlineData("Assistente,Laboratorio")]
    [InlineData("unknown")]
    public void RejectsInvalidOrSimultaneousMode(string mode)
    {
        using var factory = Factory(mode);
        Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("nao e uma conexao")]
    [InlineData("Server=.\\SQLEXPRESS;Integrated Security=True")]
    public void AssistantRequiresItsOwnValidConnection(string? connection)
    {
        using var factory = Factory("Assistente", connection);
        Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
    }

    [Theory]
    [InlineData("FinanceEstudos")]
    [InlineData("financeestudos")]
    public void AssistantRejectsTheLabCatalog(string catalog)
    {
        using var factory = Factory("Assistente", $"Host=localhost;Database={catalog};Username=test;Password=test");
        Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
    }
}
