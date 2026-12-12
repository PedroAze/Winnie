using System.Security.Claims;
using Finance.Infrastructure.Assistant;

namespace Finance.Api.Assistant;

public sealed class HttpCurrentPerson(IHttpContextAccessor accessor) : ICurrentPerson
{
    public Guid Id => Guid.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
}
