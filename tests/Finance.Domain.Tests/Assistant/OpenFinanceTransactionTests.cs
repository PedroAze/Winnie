using Finance.Domain.Assistant;

namespace Finance.Domain.Tests.Assistant;

public sealed class OpenFinanceTransactionTests
{
    // Conventions measured on real Pluggy data (spec 019): the type is consistent across
    // bank and card accounts; the sign of the amount is not.
    [Theory]
    [InlineData(-100, "DEBIT", -100)]   // bank account: money out
    [InlineData(250, "CREDIT", 250)]    // bank account: money in
    [InlineData(80, "DEBIT", -80)]      // card: purchases arrive positive
    [InlineData(-900, "CREDIT", 900)]   // card: the bill payment arrives negative
    [InlineData(-30, "debit", -30)]     // type is case-insensitive
    [InlineData(-45, null, -45)]        // no type: the sign wins
    [InlineData(45, "TRANSFER", 45)]    // unknown type: the sign wins
    public void Signed_amount_follows_the_type_not_the_sign(decimal amount, string? type, decimal expected)
        => Assert.Equal(expected, NewTransaction(amount, type).SignedAmount);

    [Fact]
    public void Update_recalculates_the_signed_amount()
    {
        var transaction = NewTransaction(-10m, "DEBIT");

        transaction.Update(transaction.Date, "COMPRA", 75m, "BRL", "POSTED", "DEBIT", DateTimeOffset.UtcNow);

        Assert.Equal(-75m, transaction.SignedAmount);
    }

    private static OpenFinanceTransaction NewTransaction(decimal amount, string? type) => new(
        Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid().ToString("N"),
        new DateTimeOffset(2026, 11, 10, 12, 0, 0, TimeSpan.Zero), "TESTE", amount, "BRL", "POSTED", type,
        DateTimeOffset.UtcNow);
}
