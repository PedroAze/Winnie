using System.Threading.RateLimiting;
using Finance.Infrastructure.Assistant;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static class IdentityEndpoints
{
    private const string IdentityRateLimitPolicy = "identidade";

    public static void AddAssistantIdentity(WebApplicationBuilder builder, AssistantDatabase database)
    {
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<ICurrentPerson, HttpCurrentPerson>();
        builder.Services.AddDbContext<AssistantDbContext>(database.Configure);
        builder.Services.AddIdentityApiEndpoints<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        }).AddEntityFrameworkStores<AssistantDbContext>();
        builder.Services.Configure<AuthenticationOptions>(options =>
        {
            options.DefaultAuthenticateScheme = IdentityConstants.BearerScheme;
            options.DefaultChallengeScheme = IdentityConstants.BearerScheme;
        });
        builder.Services.AddOptions<BearerTokenOptions>(IdentityConstants.BearerScheme).Configure<TimeProvider>((options, clock) =>
        {
            options.BearerTokenExpiration = TimeSpan.FromMinutes(30);
            options.RefreshTokenExpiration = TimeSpan.FromDays(7);
            options.TimeProvider = clock;
        });
        builder.Services.AddAuthorization(options => options.DefaultPolicy = new AuthorizationPolicyBuilder(IdentityConstants.BearerScheme).RequireAuthenticatedUser().Build());
        builder.Services.AddTransient<IEmailSender<ApplicationUser>, EmailSender>();
        builder.Services.AddRateLimiter(options =>
        {
            options.AddPolicy(IdentityRateLimitPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
                (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText + ":" + (context.Connection.RemoteIpAddress?.ToString() ?? "local"),
                // Five attempts per minute per route and client address: slows down password guessing.
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
            options.OnRejected = async (context, cancellation) =>
            {
                context.HttpContext.Response.Headers.RetryAfter = "60";
                await AssistantProblems.Error(context.HttpContext, 429, "limite_solicitacoes", "Aguarde antes de tentar novamente.").ExecuteAsync(context.HttpContext);
            };
        });
    }

    public static void MapIdentity(this WebApplication app)
    {
        var auth = app.MapGroup("/api/assistente/auth").RequireRateLimiting(IdentityRateLimitPolicy);
        // Only bearer tokens: cookie login is refused, and a failed login gets a generic 401
        // that does not tell whether the email exists.
        auth.AddEndpointFilter(async (context, next) =>
        {
            var request = context.HttpContext.Request;
            var login = (context.HttpContext.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText?.EndsWith("/login", StringComparison.Ordinal) == true;
            if (login
                && ((bool.TryParse(request.Query["useCookies"], out var cookies) && cookies)
                || (bool.TryParse(request.Query["useSessionCookies"], out var sessionCookies) && sessionCookies)))
                return Results.BadRequest();
            var result = await next(context);
            if (login
                && result is IStatusCodeHttpResult { StatusCode: 401 })
                return Results.Problem(statusCode: 401, title: "Acesso negado", detail: "Credenciais invalidas ou acesso indisponivel.");
            return result;
        });
        auth.MapIdentityApi<ApplicationUser>();
        auth.MapPost("/logout", async (HttpContext context, UserManager<ApplicationUser> users) =>
        {
            var user = await users.GetUserAsync(context.User);
            if (user is null) return Results.Unauthorized();
            var result = await users.UpdateSecurityStampAsync(user);
            return result.Succeeded ? Results.NoContent() : AssistantProblems.Internal(context);
        }).RequireAuthorization();
    }
}
