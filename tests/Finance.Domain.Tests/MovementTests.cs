using Finance.Domain.Entities;
namespace Finance.Domain.Tests;
public class MovementTests
{
    [Theory]
    [InlineData(MovementType.Deposit)]
    [InlineData(MovementType.Withdrawal)]
    public void KeepsValuesAndNormalizesTheInstant(MovementType type)
    {
        var data = new DateTimeOffset(2026, 10, 2, 8, 0, 0, TimeSpan.FromHours(-3));
        var m = new Movement(type, decimal.MaxValue, 0m, data);
        Assert.Equal(type, m.Type);
        Assert.Equal(decimal.MaxValue, m.Amount);
        Assert.Equal(0m, m.ResultingBalance);
        Assert.Equal(data, m.OccurredAt);
        Assert.Equal(TimeSpan.Zero, m.OccurredAt.Offset);
    }
    [Theory]
    [InlineData(0, 1, 0)]
    [InlineData(3, 1, 0)]
    [InlineData(1, 0, 0)]
    [InlineData(1, -1, 0)]
    [InlineData(1, 0.001, 0)]
    [InlineData(1, 1, -1)]
    [InlineData(1, 1, 0.001)]
    public void RejectsAnInvalidState(int type, decimal amount, decimal balance) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Movement((MovementType)type, amount, balance, DateTimeOffset.UtcNow));
    [Fact]
    public void RejectsAMissingDate() => Assert.Throws<ArgumentOutOfRangeException>(
        () => new Movement(MovementType.Deposit, 1m, 1m, default));
}
