namespace Finance.Domain.Assistant;

/// <summary>Review states of a transaction. The values are stored and are part of the API contract.</summary>
public static class ReviewStates
{
    public const string Pending = "pending";
    public const string Confirmed = "confirmed";
    public const string Discarded = "discarded";
    public const string NeedsReconciliation = "needs_reconciliation";

    public static bool IsValid(string review) => review is Pending or Confirmed or Discarded or NeedsReconciliation;
}

public sealed class OpenFinanceTransaction
{
    public Guid Id { get; private set; }
    public Guid PersonId { get; private set; }
    public Guid AccountId { get; private set; }
    public string ProviderTransactionId { get; private set; } = "";
    public DateTimeOffset Date { get; private set; }
    public string Description { get; private set; } = "";
    /// <summary>Amount as the bank sent it. Its sign depends on the account type (card purchases come positive).</summary>
    public decimal Amount { get; private set; }
    /// <summary>
    /// Amount from the person's point of view, on any account type: negative when money left,
    /// positive when it arrived. This is what the summaries add up.
    /// </summary>
    public decimal SignedAmount { get; private set; }
    public string Currency { get; private set; } = "";
    public string? Status { get; private set; }
    public string? Type { get; private set; }
    public string? PersonalCategory { get; private set; }
    public string? PersonalDescription { get; private set; }
    public string Review { get; private set; } = ReviewStates.Pending;
    public bool NeedsReconciliation { get; private set; }
    public bool ReconciliationSetByPerson { get; private set; }
    /// <summary>The other side of an internal transfer (between own accounts or a card bill payment).</summary>
    public Guid? CounterpartId { get; private set; }
    public bool CounterpartRejected { get; private set; }
    /// <summary>Money moved into or out of the person's own investments; left out of the totals, like a pair.</summary>
    public bool IsInvestment { get; private set; }
    public bool InvestmentRejected { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>Transfer between own accounts, card bill payment or investment: left out of the totals.</summary>
    public bool IsInternalMovement => CounterpartId is not null || IsInvestment;

    private OpenFinanceTransaction() { }

    public OpenFinanceTransaction(
        Guid id, Guid personId, Guid accountId, string providerTransactionId,
        DateTimeOffset date, string description, decimal amount, string currency,
        string? status, string? type, DateTimeOffset updatedAt)
    {
        if (id == Guid.Empty || personId == Guid.Empty || accountId == Guid.Empty)
            throw new ArgumentException("Ids are required.");
        if (string.IsNullOrWhiteSpace(providerTransactionId) || providerTransactionId.Trim().Length > 200)
            throw new ArgumentException("Invalid provider transaction id.", nameof(providerTransactionId));
        Id = id;
        PersonId = personId;
        AccountId = accountId;
        ProviderTransactionId = providerTransactionId.Trim();
        Review = ReviewStates.Pending;
        Update(date, description, amount, currency, status, type, updatedAt);
    }

    public void Update(
        DateTimeOffset date, string description, decimal amount, string currency,
        string? status, string? type, DateTimeOffset updatedAt)
    {
        Date = date;
        Description = DomainText.Required(description, 500, nameof(description));
        Amount = amount;
        Currency = DomainText.Required(currency, 3, nameof(currency));
        Status = DomainText.Optional(status, 30);
        Type = DomainText.Optional(type, 50);
        SignedAmount = ToSignedAmount(amount, Type);
        if (!ReconciliationSetByPerson)
            NeedsReconciliation = RequiresReconciliation(status, type);
        UpdatedAt = updatedAt;
    }

    public void ApplyReview(string review, string? personalCategory, string? personalDescription, bool? needsReconciliation)
    {
        if (!ReviewStates.IsValid(review))
            throw new ArgumentException("Invalid review state.", nameof(review));
        Review = review;
        PersonalCategory = DomainText.Optional(personalCategory, 100);
        PersonalDescription = DomainText.Optional(personalDescription, 500);
        if (needsReconciliation.HasValue)
        {
            NeedsReconciliation = needsReconciliation.Value;
            ReconciliationSetByPerson = true;
        }
    }

    /// <summary>Sets the category only when the person has not chosen one. Returns whether it was set.</summary>
    public bool SuggestCategory(string? category)
    {
        if (!string.IsNullOrWhiteSpace(PersonalCategory)) return false;
        var suggested = DomainText.Optional(category, 100);
        if (suggested is null) return false;
        PersonalCategory = suggested;
        return true;
    }

    /// <summary>Links two transactions of the same person as the two sides of an internal transfer.</summary>
    public static void Pair(OpenFinanceTransaction outgoing, OpenFinanceTransaction incoming)
    {
        if (outgoing.Id == incoming.Id || outgoing.PersonId != incoming.PersonId)
            throw new InvalidOperationException("Only two different transactions of the same person can be paired.");
        if (outgoing.CounterpartId is not null || incoming.CounterpartId is not null)
            throw new InvalidOperationException("The transaction is already paired.");
        if (outgoing.CounterpartRejected || incoming.CounterpartRejected)
            throw new InvalidOperationException("The person already rejected a pair for this transaction.");
        outgoing.CounterpartId = incoming.Id;
        incoming.CounterpartId = outgoing.Id;
    }

    /// <summary>
    /// Breaks an automatic pair that no longer holds after reconciliation ran again (for example,
    /// a new transaction now ties with it). Both transactions can be paired again later.
    /// </summary>
    public static void Unpair(OpenFinanceTransaction one, OpenFinanceTransaction other)
    {
        if (one.CounterpartId != other.Id || other.CounterpartId != one.Id)
            throw new InvalidOperationException("The transactions are not paired with each other.");
        one.CounterpartId = null;
        other.CounterpartId = null;
    }

    /// <summary>
    /// Clears a link whose other side is gone (or no longer points back), so the transaction can
    /// be paired again. Data left by older versions: removing a connection did not unpair the
    /// transactions of other connections.
    /// </summary>
    public void ForgetBrokenPair() => CounterpartId = null;

    /// <summary>The person says the pair is wrong: it is broken and neither side is paired automatically again.</summary>
    public static void RejectPair(OpenFinanceTransaction one, OpenFinanceTransaction other)
    {
        Unpair(one, other);
        one.CounterpartRejected = true;
        other.CounterpartRejected = true;
    }

    /// <summary>Marks or unmarks the transaction as an investment movement, unless the person rejected the mark.</summary>
    public void ApplyInvestmentRecognition(bool recognized)
        => IsInvestment = recognized && !InvestmentRejected;

    /// <summary>The person says it is not an investment: it goes back into the totals and is never marked again.</summary>
    public void RejectInvestment()
    {
        if (!IsInvestment) throw new InvalidOperationException("The transaction is not marked as an investment.");
        IsInvestment = false;
        InvestmentRejected = true;
    }

    // Measured on Pluggy data (spec 019): DEBIT is always money out and CREDIT always money in,
    // but the sign of the amount flips on credit cards. Without a known type, the sign is used.
    private static decimal ToSignedAmount(decimal amount, string? type) => type?.ToUpperInvariant() switch
    {
        "DEBIT" => -Math.Abs(amount),
        "CREDIT" => Math.Abs(amount),
        _ => amount
    };

    private static bool RequiresReconciliation(string? status, string? type)
        => string.Equals(type, "TRANSFER", StringComparison.OrdinalIgnoreCase)
            || string.Equals(status, "PENDING", StringComparison.OrdinalIgnoreCase);
}
