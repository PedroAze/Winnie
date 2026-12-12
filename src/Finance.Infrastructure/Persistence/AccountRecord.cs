namespace Finance.Infrastructure.Persistence;
public sealed class AccountRecord
{
    public Guid Id { get; set; }
    public string Holder { get; set; } = "";
    public decimal BalanceWhole { get; set; }
    public byte BalanceCents { get; set; }
    public byte[] Version { get; set; } = [];
    public decimal ReferenceBalanceWhole { get; set; }
    public byte ReferenceBalanceCents { get; set; }
    public DateTimeOffset TrackingStartedAt { get; set; }
    public bool PartialHistory { get; set; }
    public long LastSequence { get; set; }
}
