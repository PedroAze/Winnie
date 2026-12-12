using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.Options;

namespace Finance.Infrastructure.Assistant;

public sealed class OpenFinanceOwnership(IOptions<PluggyOptions> options, ICurrentPerson person)
{
    public bool BelongsToCurrentPerson(PluggyItem item)
    {
        if (person.Id == Guid.Empty) return false;
        // An explicit link at the provider can never be overridden by the local fallback.
        if (!string.IsNullOrWhiteSpace(item.ClientUserId))
            return Guid.TryParse(item.ClientUserId, out var owner) && owner == person.Id;
        return options.Value.LegacyItemOwners.TryGetValue(item.Id, out var legacyOwner)
            && legacyOwner == person.Id;
    }
}
