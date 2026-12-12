namespace Finance.Infrastructure.Persistence;
public sealed class MovementRecord
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public long Sequence { get; set; }
    public byte Type { get; set; }
    public decimal AmountWhole { get; set; }
    public byte AmountCents { get; set; }
    public decimal ResultingBalanceWhole { get; set; }
    public byte ResultingBalanceCents { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}
