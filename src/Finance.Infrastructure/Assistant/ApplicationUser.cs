using Microsoft.AspNetCore.Identity;

namespace Finance.Infrastructure.Assistant;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public ApplicationUser() => Id = Guid.NewGuid();
}
