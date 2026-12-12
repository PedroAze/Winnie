using Finance.Api.Assistente;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Finance.Api.Endpoints;
using Finance.Api.Errors;
using Finance.Api.Services;
using Finance.Infrastructure.Pluggy;

var builder = WebApplication.CreateBuilder(args);
var modoAssistente = ConfiguracaoAssistente.SelecionarModo(builder.Configuration);
if (modoAssistente)
{
    var persistenciaAssistente = ConfiguracaoAssistente.ValidarConexao(builder.Configuration);
    IdentidadeEndpoints.Registrar(builder, persistenciaAssistente);
    builder.Services.AddScoped<Finance.Infrastructure.Assistant.NotificationImportService>();
    ProtecaoAssistente.Registrar(builder);
    builder.Services.AddScoped<Finance.Infrastructure.Assistant.NotificationTextProtector>();
    builder.Services.AddScoped<Finance.Infrastructure.Assistant.ReviewService>();
    builder.Services.AddScoped<Finance.Infrastructure.Assistant.ReconciliationService>();
    builder.Services.AddScoped<Finance.Infrastructure.Assistant.OpenFinanceService>();
    builder.Services.AddScoped<Finance.Infrastructure.Assistant.OpenFinanceOwnership>();
    builder.Services.AddScoped<EnriquecimentoCnpjService>();
    builder.Services.AddHostedService<Finance.Infrastructure.Assistant.PendingReviewExpirationService>();
    builder.Services.Configure<PluggyOptions>(
        builder.Configuration.GetSection(PluggyOptions.SectionName));
    builder.Services.AddHttpClient<IPluggyClient, PluggyClient>()
        .ConfigureHttpClient((serviceProvider, client) =>
    {
        var options = serviceProvider.GetRequiredService<
            Microsoft.Extensions.Options.IOptions<PluggyOptions>>().Value;
        client.BaseAddress = new Uri(options.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(30);
    });
    builder.Services.AddHttpClient<IConsultaCnpj, BrasilApiCnpjClient>(client =>
    {
        client.BaseAddress = new Uri("https://brasilapi.com.br/");
        client.Timeout = TimeSpan.FromSeconds(5);
    });
    builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.None);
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

if (modoAssistente)
{
    app.Use(async (context, next) =>
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return Task.CompletedTask;
        });
        await next(context);
    });
}
app.UseExceptionHandler(error => error.Run(async context =>
{
    var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    var result = modoAssistente ? (exception is Finance.Infrastructure.Assistant.EmailUnavailableException
        ? ProblemasAssistente.Erro(context, 503, "dependencia_indisponivel", "Email indisponivel. Configure o envio e tente novamente.")
        : ProblemasAssistente.Interno(context)) : exception switch
    {
        Finance.Infrastructure.Exceptions.PersistenciaIndisponivelException => ProblemasHttp.PersistenciaIndisponivel(),
        Finance.Infrastructure.Exceptions.ConcorrenciaPersistenteException => ProblemasHttp.ConcorrenciaPersistente(),
        _ => ProblemasHttp.Interno()
    };
    app.Logger.LogError("Falha de operação. Categoria: {Categoria}; Correlacao: {Correlacao}",
        exception?.GetType().Name ?? "Desconhecida", context.TraceIdentifier);
    await result.ExecuteAsync(context);
}));
if (modoAssistente)
{
    app.UseAuthentication();
    app.Use(AutorizacaoPessoal.ValidarStamp);
    app.UseAuthorization();
    app.UseRateLimiter();
    app.MapearIdentidade();
    app.MapearPerfil();
    app.MapearOrigens();
    app.MapearObservacoes();
    app.MapearRevisao();
    app.MapearPluggy();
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
