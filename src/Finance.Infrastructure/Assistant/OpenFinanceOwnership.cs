using Finance.Infrastructure.OpenFinance;

namespace Finance.Infrastructure.Assistant;

public sealed class OpenFinanceOwnership(ICurrentPerson person)
{
    /// <summary>
    /// True only when the provider names the logged-in person as the owner. How the provider
    /// knows the owner (its own field, a legacy list) is the adapter's business.
    /// </summary>
    public bool BelongsToCurrentPerson(ProviderConnection connection) =>
        person.Id != Guid.Empty
        && Guid.TryParse(connection.OwnerId, out var owner)
        && owner == person.Id;
}
