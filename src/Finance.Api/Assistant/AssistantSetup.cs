using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.OpenFinance;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.Options;

namespace Finance.Api.Assistant;

public static class AssistantSetup
{
    public static void AddAssistant(this WebApplicationBuilder builder)
    {
        var database = AssistantConfiguration.ValidateDatabase(builder.Configuration);
        IdentityEndpoints.AddAssistantIdentity(builder, database);
        AssistantDataProtection.AddKeyRing(builder);

        builder.Services.AddScoped<NotificationImportService>();
        builder.Services.AddScoped<NotificationTextProtector>();
        builder.Services.AddScoped<ReviewService>();
        builder.Services.AddScoped<ReconciliationService>();
        builder.Services.AddScoped<OpenFinanceService>();
        builder.Services.AddScoped<OpenFinanceOwnership>();
        builder.Services.AddScoped<CnpjEnrichmentService>();
        builder.Services.AddHostedService<PendingReviewExpirationService>();

        builder.Services.Configure<PluggyOptions>(builder.Configuration.GetSection(PluggyOptions.SectionName));
        builder.Services.AddHttpClient<IPluggyClient, PluggyClient>().ConfigureHttpClient((services, client) =>
        {
            var options = services.GetRequiredService<IOptions<PluggyOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        // The only place the API names the aggregator (spec 022): everything else uses IOpenFinanceProvider.
        builder.Services.AddScoped<IOpenFinanceProvider, PluggyProvider>();
        builder.Services.AddHttpClient<ICnpjLookup, BrasilApiCnpjClient>(client =>
        {
            client.BaseAddress = new Uri("https://brasilapi.com.br/");
            client.Timeout = TimeSpan.FromSeconds(5);
        });
        // Request logs carry paths with personal ids; the assistant does not write them.
        builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.None);
    }

    // Personal data must never be cached by a proxy or by the device.
    public static void UseNoStoreCache(this WebApplication app) => app.Use(async (context, next) =>
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return Task.CompletedTask;
        });
        await next(context);
    });

    public static void MapAssistant(this WebApplication app)
    {
        app.UseAuthentication();
        app.Use(SecurityStampValidation.ValidateSecurityStampAsync);
        app.UseAuthorization();
        app.UseRateLimiter();
        app.MapIdentity();
        app.MapProfile();
        app.MapSources();
        app.MapNotifications();
        app.MapReview();
        app.MapOpenFinance();
    }
}
