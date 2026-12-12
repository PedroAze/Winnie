namespace Finance.Domain.Assistant;

public sealed class OpenFinanceConnection
{
    public Guid Id { get; private set; }
    public Guid PersonId { get; private set; }
    // Stored values.
    private const string UnknownStatus = "desconhecido";

    public string Provider { get; private set; } = "pluggy";
    public string ProviderItemId { get; private set; } = "";
    public string? Institution { get; private set; }
    public string Status { get; private set; } = "";
    public DateTimeOffset? ProviderUpdatedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private OpenFinanceConnection() { }

    public OpenFinanceConnection(
        Guid id,
        Guid personId,
        string providerItemId,
        string? institution,
        string status,
        DateTimeOffset createdAt)
    {
        if (id == Guid.Empty || personId == Guid.Empty)
            throw new ArgumentException("Ids are required.");
        ValidateProviderItemId(providerItemId);

        Id = id;
        PersonId = personId;
        ProviderItemId = providerItemId.Trim();
        Institution = DomainText.Optional(institution, 200);
        Status = DomainText.Optional(status, 50) ?? UnknownStatus;
        CreatedAt = createdAt;
    }

    public void Update(
        string? institution,
        string status,
        DateTimeOffset? providerUpdatedAt)
    {
        Institution = DomainText.Optional(institution, 200);
        Status = DomainText.Optional(status, 50) ?? UnknownStatus;
        ProviderUpdatedAt = providerUpdatedAt;
    }

    private static void ValidateProviderItemId(string providerItemId)
    {
        if (string.IsNullOrWhiteSpace(providerItemId) || providerItemId.Trim().Length > 200)
            throw new ArgumentException("Invalid provider item id.", nameof(providerItemId));
    }
}
