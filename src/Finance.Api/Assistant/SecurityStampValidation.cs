using Finance.Infrastructure.Assistant;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace Finance.Api.Assistant;

public static class SecurityStampValidation
{
    // A bearer token stays valid until it expires; checking the stamp on every request makes
    // logout (which rotates the stamp) take effect immediately.
    public static async Task ValidateSecurityStampAsync(HttpContext context, RequestDelegate next)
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
