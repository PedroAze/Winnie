namespace Finance.Domain.Entities;
public sealed class Movement
{
    public MovementType Type { get; }
    public decimal Amount { get; }
    public decimal ResultingBalance { get; }
    public DateTimeOffset OccurredAt { get; }
    public Movement(MovementType type, decimal amount, decimal resultingBalance, DateTimeOffset occurredAt)
    {
        if (type is not (MovementType.Deposit or MovementType.Withdrawal))
            throw new ArgumentOutOfRangeException(nameof(type));
        if (amount <= 0 || !HasWholeCents(amount)) throw new ArgumentOutOfRangeException(nameof(amount));
        if (resultingBalance < 0 || !HasWholeCents(resultingBalance)) throw new ArgumentOutOfRangeException(nameof(resultingBalance));
        if (occurredAt == default) throw new ArgumentOutOfRangeException(nameof(occurredAt));
        Type = type; Amount = amount; ResultingBalance = resultingBalance;
        OccurredAt = occurredAt.ToUniversalTime();
    }
    private static bool HasWholeCents(decimal amount)
    {
        var fraction = (amount - decimal.Truncate(amount)) * 100m;
        return fraction == decimal.Truncate(fraction);
    }
}
