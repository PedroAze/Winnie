using System.Threading.RateLimiting;
using Finance.Infrastructure.Assistente;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

public static class IdentidadeEndpoints
{
    public static void Registrar(WebApplicationBuilder builder, string connection)
    {
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<IPessoaAtual, PessoaAtual>();
        builder.Services.AddDbContext<AssistenteDbContext>(options => options.UseSqlServer(connection));
        builder.Services.AddIdentityApiEndpoints<UsuarioIdentity>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        }).AddEntityFrameworkStores<AssistenteDbContext>();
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
        builder.Services.AddTransient<IEmailSender<UsuarioIdentity>, EmailSender>();
        builder.Services.AddRateLimiter(options =>
        {
            options.AddPolicy("identidade", context => RateLimitPartition.GetFixedWindowLimiter(
                (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText + ":" + (context.Connection.RemoteIpAddress?.ToString() ?? "local"),
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
            options.OnRejected = async (context, cancellation) =>
            {
                context.HttpContext.Response.Headers.RetryAfter = "60";
                await ProblemasAssistente.Erro(context.HttpContext, 429, "limite_solicitacoes", "Aguarde antes de tentar novamente.").ExecuteAsync(context.HttpContext);
            };
        });
    }

    public static void MapearIdentidade(this WebApplication app)
    {
        var auth = app.MapGroup("/api/assistente/auth").RequireRateLimiting("identidade");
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
        auth.MapIdentityApi<UsuarioIdentity>();
        auth.MapPost("/logout", async (HttpContext context, UserManager<UsuarioIdentity> users) =>
        {
            var user = await users.GetUserAsync(context.User);
            if (user is null) return Results.Unauthorized();
            var result = await users.UpdateSecurityStampAsync(user);
            return result.Succeeded ? Results.NoContent() : ProblemasAssistente.Interno(context);
        }).RequireAuthorization();
    }
}
