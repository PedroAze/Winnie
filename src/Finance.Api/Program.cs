using Finance.Api.Assistant;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Finance.Api.Endpoints;
using Finance.Api.Errors;
using Finance.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var isAssistant = AssistantConfiguration.IsAssistantMode(builder.Configuration);
if (isAssistant)
{
    builder.AddAssistant();
}
else
{
    var connection = builder.Configuration.GetConnectionString("Finance");
    if (string.IsNullOrWhiteSpace(connection))
        throw new InvalidOperationException("Configure ConnectionStrings:Finance to use persistence.");
    try
    {
        var parsed = new SqlConnectionStringBuilder(connection);
        if (string.IsNullOrWhiteSpace(parsed.DataSource) || string.IsNullOrWhiteSpace(parsed.InitialCatalog))
            throw new ArgumentException("Provide server and database.", nameof(connection));
    }
    catch (ArgumentException)
    {
        throw new InvalidOperationException("The persistence configuration is invalid. Provide server and database.");
    }
    builder.Services.AddDbContextFactory<FinanceDbContext>(options => options.UseSqlServer(connection));
    builder.Services.AddScoped<Finance.Infrastructure.Services.AccountsSqlServer>();
    builder.Services.AddScoped<AccountService>();
    builder.Services.AddScoped<Finance.Infrastructure.Services.StatementsSqlServer>();
    builder.Services.AddScoped<Finance.Infrastructure.Services.AccountListingSqlServer>();
}
builder.Services.AddSingleton(TimeProvider.System);
// Application diagnostics never log SQL, parameters or provider exceptions.
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.None);
builder.Logging.AddFilter("Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware", LogLevel.None);

var app = builder.Build();

// Availability check for the proxy and the VM. It reads no personal data,
// needs no authentication and exposes no configuration.
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();

if (isAssistant) app.UseNoStoreCache();
app.UseExceptionHandler(error => error.Run(async context =>
{
    var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    var result = isAssistant ? (exception is Finance.Infrastructure.Assistant.EmailUnavailableException
        ? AssistantProblems.Error(context, 503, "dependencia_indisponivel", "Email indisponivel. Configure o envio e tente novamente.")
        : AssistantProblems.Internal(context)) : exception switch
    {
        Finance.Infrastructure.Exceptions.PersistenceUnavailableException => LabProblems.PersistenceUnavailable(),
        Finance.Infrastructure.Exceptions.PersistentConcurrencyException => LabProblems.PersistentConcurrency(),
        _ => LabProblems.Internal()
    };
    app.Logger.LogError("Unhandled failure. Category: {Category}; CorrelationId: {CorrelationId}",
        exception?.GetType().Name ?? "Desconhecida", context.TraceIdentifier);
    await result.ExecuteAsync(context);
}));
if (isAssistant)
{
    app.MapAssistant();
}
else
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
    app.MapAccounts();
    app.MapStatements();
    app.MapAccountList();
}
app.Run();

public partial class Program;
