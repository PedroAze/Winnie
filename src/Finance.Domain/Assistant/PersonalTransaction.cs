namespace Finance.Domain.Assistant;

/// <summary>What the person confirmed or corrected about a captured notification.</summary>
public sealed record PersonalTransactionData(decimal Amount, string Currency, string Type, DateOnly Date,
    string Category = PersonalTransaction.UnidentifiedCategory, string? Source = null, string? Description = null);

/// <summary>A transaction the person confirmed from a captured bank notification.</summary>
public sealed class PersonalTransaction
{
    // Stored codes, part of the API contract. The app shows them with Portuguese labels.
    public const string UnidentifiedCategory = "unidentified";
    public const string ConfirmedByPerson = "person";
    private static readonly HashSet<string> Confirmations = new(StringComparer.Ordinal) { "automatic", ConfirmedByPerson };
    private static readonly HashSet<string> DateSources = new(StringComparer.Ordinal) { "notification", "estimated_from_receipt", ConfirmedByPerson };
    private static readonly HashSet<string> Types = new(StringComparer.Ordinal) { "inflow", "outflow" };
    private static readonly HashSet<string> Categories = new(StringComparer.Ordinal)
    {
        "food", "housing", "transport", "health", "leisure", "education", "shopping", "services", "income", "other",
        UnidentifiedCategory,
    };

    public Guid Id { get; private set; }
    public Guid PersonId { get; private set; }
    public Guid NotificationId { get; private set; }
    public string Bank { get; private set; } = "";
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "";
    public string Type { get; private set; } = "";
    public DateOnly Date { get; private set; }
    public string Category { get; private set; } = "";
    public string? Source { get; private set; }
    public string? Description { get; private set; }
    public string Confirmation { get; private set; } = "";
    public string DateSource { get; private set; } = "";

    public PersonalTransaction(Guid id, Guid personId, Guid notificationId, string bank,
        PersonalTransactionData data, string confirmation = ConfirmedByPerson, string dateSource = ConfirmedByPerson)
    {
        if (id == Guid.Empty || personId == Guid.Empty || notificationId == Guid.Empty)
            throw new ArgumentException("Ids are required.");
        if (!CapturedNotification.SupportedBanks.Contains(bank)) throw new ArgumentException("Unsupported bank.", nameof(bank));
        if (!Confirmations.Contains(confirmation)) throw new ArgumentException("Invalid confirmation.", nameof(confirmation));
        if (!DateSources.Contains(dateSource)) throw new ArgumentException("Invalid date source.", nameof(dateSource));
        Validate(data);
        Id = id;
        PersonId = personId;
        NotificationId = notificationId;
        Bank = bank;
        Apply(data);
        Confirmation = confirmation;
        DateSource = dateSource;
    }

    public void Correct(PersonalTransactionData data)
    {
        Validate(data);
        Apply(data);
        DateSource = ConfirmedByPerson;
    }

    // The parameter names below are mapped back to request fields by the API (RevisaoEndpoints).
    private static void Validate(PersonalTransactionData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(data.Amount), "The amount must be positive.");
        if (decimal.Round(data.Amount, 2) != data.Amount) throw new ArgumentException("At most two decimal places.", nameof(data.Amount));
        if (data.Currency != "BRL") throw new ArgumentException("Only BRL is supported.", nameof(data.Currency));
        if (!Types.Contains(data.Type)) throw new ArgumentException("Invalid type.", nameof(data.Type));
        if (!Categories.Contains(data.Category)) throw new ArgumentException("Invalid category.", nameof(data.Category));
        if (data.Source is not null && data.Source.Trim().Length is < 1 or > 200) throw new ArgumentException("Invalid source.", nameof(data.Source));
        if (data.Description?.Length > 500) throw new ArgumentException("Invalid description.", nameof(data.Description));
    }

    private void Apply(PersonalTransactionData data)
    {
        Amount = data.Amount;
        Currency = data.Currency;
        Type = data.Type;
        Date = data.Date;
        Category = data.Category;
        Source = data.Source?.Trim();
        Description = data.Description;
    }
}
