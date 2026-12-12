namespace Finance.Domain.Assistant;

/// <summary>The app installed on a phone, and which banks' notifications the person allowed it to capture.</summary>
public sealed class Installation
{
    public Guid Id { get; private set; }
    public Guid PersonId { get; private set; }
    public bool IsActive { get; private set; }
    /// <summary>Allowed banks, sorted and comma separated.</summary>
    public string Sources { get; private set; } = "";
    public DateTimeOffset? ConsentedAt { get; private set; }

    private Installation() { }

    public Installation(Guid id, Guid personId)
    {
        if (id == Guid.Empty || personId == Guid.Empty) throw new ArgumentException("Ids are required.");
        Id = id;
        PersonId = personId;
        IsActive = false;
    }

    public void Configure(string[] sources, bool isActive, DateTimeOffset now)
    {
        if (sources is null || sources.Any(x => !CapturedNotification.SupportedBanks.Contains(x)) || sources.Distinct().Count() != sources.Length)
            throw new ArgumentException("Invalid sources.", nameof(sources));
        if (isActive && sources.Length == 0) throw new ArgumentException("Choose at least one source.", nameof(sources));
        Sources = string.Join(",", sources.OrderBy(x => x, StringComparer.Ordinal));
        IsActive = isActive;
        ConsentedAt = now;
    }

    public bool Authorizes(string bank) => IsActive && Sources.Split(',').Contains(bank, StringComparer.Ordinal);
}
