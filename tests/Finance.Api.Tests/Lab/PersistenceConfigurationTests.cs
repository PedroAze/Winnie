using System.Collections.Concurrent;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Finance.Api.Tests.Lab;
public class PersistenceConfigurationTests
{
    [Theory]
    [InlineData("")]
    [InlineData("Password=SEGREDO_CONFIG;ChaveInexistente=1")]
    [InlineData("Server=.\\SQLEXPRESS")]
    public void InvalidConfigurationBlocksStartupWithoutExposingSecrets(string connection)
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(
            builder => builder.UseSetting("ModoAplicacao", "Laboratorio")
                .UseSetting("ConnectionStrings:Finance", connection));
        var exception = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
        Assert.DoesNotContain("SEGREDO_CONFIG", exception.ToString());
        Assert.Contains("configur", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Cenario", "003-US4-AC03")]
    public async Task UnavailabilityIsNot404NorMemoryAndLogsHideTheConnection()
    {
        var logs = new LogCapture();
        const string connection = "Server=tcp:127.0.0.1,1;Database=FinanceIndisponivel;User ID=teste;Password=SEGREDO_CONFIG;Connect Timeout=1;ConnectRetryCount=0;Encrypt=True;TrustServerCertificate=True";
        using var api = new LabApiScenario(services: services => services.AddSingleton<ILoggerProvider>(logs), connection: connection);
        Assert.Equal(HttpStatusCode.OK, (await api.Client.GetAsync("/")).StatusCode);
        var paths = new[] { "/api/accounts", "/api/accounts/" + Guid.NewGuid() + "/deposits" };
        foreach (var path in paths)
        {
            var response = await api.Post(path, path.EndsWith("deposits") ? "{\"amount\":\"10\"}" : "{\"holder\":\"Ana\"}");
            await LabApiScenario.Error(response, HttpStatusCode.ServiceUnavailable, "persistence_unavailable");
            Assert.DoesNotContain("SEGREDO_CONFIG", await response.Content.ReadAsStringAsync());
        }
        await LabApiScenario.Error(await api.Client.GetAsync("/api/accounts/" + Guid.NewGuid()),
            HttpStatusCode.ServiceUnavailable, "persistence_unavailable");
        await LabApiScenario.Error(await api.Post("/api/accounts", "{\"holder\":\" \"}"),
            HttpStatusCode.BadRequest, "invalid_holder");
        await LabApiScenario.Error(await api.Post("/api/accounts/" + Guid.NewGuid() + "/withdrawals", "{\"amount\":10}"),
            HttpStatusCode.BadRequest, "invalid_amount");
        await LabApiScenario.Error(await api.Client.GetAsync("/api/accounts/" + Guid.NewGuid() + "/statement"), HttpStatusCode.ServiceUnavailable, "persistence_unavailable");
        Assert.DoesNotContain("SEGREDO_CONFIG", string.Join("\n", logs.Messages));
        Assert.DoesNotContain("User ID=teste", string.Join("\n", logs.Messages));
    }
    [Fact]
    public async Task MissingSchemaReturns500()
    {
        using var fixture = new SqlServerFixture();
        using (var db = fixture.Context()) await db.Database.ExecuteSqlRawAsync("DROP TABLE dbo.Movements; DROP TABLE dbo.Accounts");
        using var api = new LabApiScenario(fixture);
        await LabApiScenario.Error(await api.Client.GetAsync("/api/accounts/" + Guid.NewGuid()),
            HttpStatusCode.InternalServerError, "internal_error");
    }

    private sealed class LogCapture : ILoggerProvider
    {
        public ConcurrentQueue<string> Messages { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Logger(Messages);
        public void Dispose() { }
        private sealed class Logger(ConcurrentQueue<string> messages) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter) => messages.Enqueue(formatter(state, exception) + exception?.ToString());
        }
    }
}
