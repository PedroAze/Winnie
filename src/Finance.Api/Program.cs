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
        throw new InvalidOperationException("Configure ConnectionStrings:Finance para usar a persistência.");
    try
    {
        var parsed = new SqlConnectionStringBuilder(connection);
        if (string.IsNullOrWhiteSpace(parsed.DataSource) || string.IsNullOrWhiteSpace(parsed.InitialCatalog))
            throw new ArgumentException("Informe servidor e banco.", nameof(connection));
    }
    catch (ArgumentException)
    {
        throw new InvalidOperationException("A configuração de persistência é inválida. Informe servidor e banco.");
    }
    builder.Services.AddDbContextFactory<FinanceDbContext>(options => options.UseSqlServer(connection));
    builder.Services.AddScoped<Finance.Infrastructure.Services.ContasSqlServer>();
    builder.Services.AddScoped<ContasService>();
    builder.Services.AddScoped<Finance.Infrastructure.Services.ExtratosSqlServer>();
    builder.Services.AddScoped<Finance.Infrastructure.Services.ListagemContasSqlServer>();
}
builder.Services.AddSingleton(TimeProvider.System);
// O diagnóstico da aplicação não registra SQL, parâmetros nem exceções do provedor.
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.None);
builder.Logging.AddFilter("Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware", LogLevel.None);

var app = builder.Build();

// Esta rota existe para verificações de disponibilidade do proxy e da VM.
// Ela não consulta dados pessoais, não exige autenticação e não expõe configuração.
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();

if (isAssistant) app.UseNoStoreCache();
app.UseExceptionHandler(error => error.Run(async context =>
{
    var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    var result = isAssistant ? (exception is Finance.Infrastructure.Assistant.EmailUnavailableException
        ? AssistantProblems.Error(context, 503, "dependencia_indisponivel", "Email indisponivel. Configure o envio e tente novamente.")
        : AssistantProblems.Internal(context)) : exception switch
    {
        Finance.Infrastructure.Exceptions.PersistenciaIndisponivelException => ProblemasHttp.PersistenciaIndisponivel(),
        Finance.Infrastructure.Exceptions.ConcorrenciaPersistenteException => ProblemasHttp.ConcorrenciaPersistente(),
        _ => ProblemasHttp.Interno()
    };
    app.Logger.LogError("Falha de operação. Categoria: {Categoria}; Correlacao: {Correlacao}",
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
    app.MapearContas();
    app.MapearExtratos();
    app.MapearListagemContas();
}
app.Run();

public partial class Program;
