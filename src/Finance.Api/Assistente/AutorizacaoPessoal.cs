using System.Security.Claims;
using Finance.Infrastructure.Assistant;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
namespace Finance.Api.Assistente;

public sealed class PessoaAtual(IHttpContextAccessor accessor) : ICurrentPerson
{
    public Guid Id => Guid.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
}

public static class AutorizacaoPessoal
{
    public static async Task ValidarStamp(HttpContext context, RequestDelegate next)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var signIn = context.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>();
            if (await signIn.ValidateSecurityStampAsync(context.User) is null)
            {
                await context.ChallengeAsync(IdentityConstants.BearerScheme);
                return;
            }
        }
        await next(context);
    }
}
