namespace Finance.Domain.Assistant;

public sealed class OpenFinanceAccount
{
    public Guid Id { get; private set; }
    public Guid PersonId { get; private set; }
    public Guid ConnectionId { get; private set; }
    public string ProviderAccountId { get; private set; } = "";
    public string Type { get; private set; } = "";
    public string? Subtype { get; private set; }
    public string? Number { get; private set; }
    public string? Name { get; private set; }
    public string? MarketingName { get; private set; }
    public decimal? Balance { get; private set; }
    public string? Currency { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private OpenFinanceAccount() { }

    public OpenFinanceAccount(
        Guid id,
        Guid personId,
        Guid connectionId,
        string providerAccountId,
        string type,
        string? subtype,
        string? number,
        string? name,
        string? marketingName,
        decimal? balance,
        string? currency,
        DateTimeOffset updatedAt)
    {
        if (id == Guid.Empty || personId == Guid.Empty || connectionId == Guid.Empty)
            throw new ArgumentException("Ids are required.");
        if (string.IsNullOrWhiteSpace(providerAccountId) || providerAccountId.Trim().Length > 200)
            throw new ArgumentException("Invalid provider account id.", nameof(providerAccountId));

        Id = id;
        PersonId = personId;
        ConnectionId = connectionId;
        ProviderAccountId = providerAccountId.Trim();
        Update(type, subtype, number, name, marketingName, balance, currency, updatedAt);
    }

    public void Update(
        string type,
        string? subtype,
        string? number,
        string? name,
        string? marketingName,
        decimal? balance,
        string? currency,
        DateTimeOffset updatedAt)
    {
        Type = DomainText.Required(type, 30, nameof(type));
        Subtype = DomainText.Optional(subtype, 50);
        Number = DomainText.Optional(number, 100);
        Name = DomainText.Optional(name, 200);
        MarketingName = DomainText.Optional(marketingName, 200);
        Balance = balance;
        Currency = DomainText.Optional(currency, 3);
        UpdatedAt = updatedAt;
    }
}
