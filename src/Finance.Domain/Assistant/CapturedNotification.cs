namespace Finance.Domain.Assistant;

/// <summary>
/// A bank notification captured on the phone. It waits for the person's review and, once
/// confirmed, becomes a <see cref="PersonalTransaction"/>.
/// </summary>
public sealed class CapturedNotification
{
    /// <summary>Notification states. The values are stored and are part of the API contract.</summary>
    public static class States
    {
        public const string Received = "received";
        public const string Ignored = "ignored";
        public const string Pending = "pending";
        public const string Confirmed = "confirmed";
        public const string Discarded = "discarded";
        public const string Expired = "expired";
        public const string Deleted = "deleted";
    }

    public static readonly TimeSpan ReviewWindow = TimeSpan.FromDays(30);
    private const string ExpiredReason = "review_window_expired";

    public Guid Id { get; private set; }
    public Guid PersonId { get; private set; }
    public Guid InstallationId { get; private set; }
    public Guid EventId { get; private set; }
    public string Bank { get; private set; } = "";
    public string PackageName { get; private set; } = "";
    public DateTimeOffset FirstReceivedAt { get; private set; }
    public DateOnly LocalReceivedDate { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public string Hmac { get; private set; } = "";
    public string? Parser { get; private set; }
    public string? ParserVersion { get; private set; }
    public string Status { get; private set; } = States.Received;
    public string? Reason { get; private set; }

    private CapturedNotification() { }

    public CapturedNotification(Guid id, Guid personId, Guid installationId, Guid eventId, string bank,
        string packageName, DateTimeOffset firstReceivedAt, DateTimeOffset createdAt, string hmac)
    {
        if (id == Guid.Empty || personId == Guid.Empty || installationId == Guid.Empty || eventId == Guid.Empty)
            throw new ArgumentException("Ids are required.");
        if (!SupportedBanks.Contains(bank)) throw new ArgumentException("Unsupported bank.", nameof(bank));
        if (string.IsNullOrWhiteSpace(packageName) || packageName.Length > 256)
            throw new ArgumentException("Invalid package name.", nameof(packageName));
        if (string.IsNullOrWhiteSpace(hmac) || hmac.Length > 128) throw new ArgumentException("Invalid HMAC.", nameof(hmac));
        Id = id;
        PersonId = personId;
        InstallationId = installationId;
        EventId = eventId;
        Bank = bank;
        PackageName = packageName;
        FirstReceivedAt = firstReceivedAt;
        LocalReceivedDate = DateOnly.FromDateTime(firstReceivedAt.DateTime);
        CreatedAt = createdAt;
        Hmac = hmac;
    }

    public void Ignore()
    {
        EnsureStatus(States.Received);
        MoveTo(States.Ignored);
    }

    public void AwaitReview(string reason)
    {
        EnsureStatus(States.Received);
        if (string.IsNullOrWhiteSpace(reason) || reason.Length > 500) throw new ArgumentException("Invalid reason.", nameof(reason));
        MoveTo(States.Pending, reason);
    }

    public PersonalTransaction Confirm(PersonalTransactionData data, DateTimeOffset now)
    {
        if (!IsAwaitingReview(now)) throw new InvalidOperationException("The notification is no longer awaiting review.");
        var transaction = new PersonalTransaction(Guid.NewGuid(), PersonId, Id, Bank, data);
        MoveTo(States.Confirmed);
        return transaction;
    }

    public void Discard()
    {
        EnsureStatus(States.Pending);
        MoveTo(States.Discarded);
    }

    /// <summary>Expires a review left pending past the window. Returns whether it expired.</summary>
    public bool Expire(DateTimeOffset now)
    {
        if (Status != States.Pending || now < CreatedAt + ReviewWindow) return false;
        MoveTo(States.Expired, ExpiredReason);
        return true;
    }

    public void DeleteTransaction()
    {
        EnsureStatus(States.Confirmed);
        MoveTo(States.Deleted);
    }

    private bool IsAwaitingReview(DateTimeOffset now) => Status == States.Pending && now < CreatedAt + ReviewWindow;

    private void EnsureStatus(string expected)
    {
        if (Status != expected)
            throw new InvalidOperationException($"The notification is '{Status}', expected '{expected}'.");
    }

    private void MoveTo(string status, string? reason = null)
    {
        Status = status;
        Reason = reason;
    }

    internal static readonly HashSet<string> SupportedBanks = new(StringComparer.Ordinal) { "nubank", "itau", "bradesco" };
}
