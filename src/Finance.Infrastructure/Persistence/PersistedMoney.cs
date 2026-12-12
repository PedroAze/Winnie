using Finance.Infrastructure.Exceptions;
namespace Finance.Infrastructure.Persistence;
internal static class PersistedMoney
{
    public static (decimal Whole, byte Cents) Split(decimal amount) =>
        (decimal.Truncate(amount), checked((byte)((amount - decimal.Truncate(amount)) * 100m)));
    public static decimal Restore(decimal whole, byte cents)
    {
        try
        {
            if (whole < 0 || whole != decimal.Truncate(whole) || cents > 99
                || (whole == decimal.MaxValue && cents != 0)) throw new InvalidPersistedStateException();
            var fraction = cents / 100m;
            var amount = whole + fraction;
            if (decimal.Truncate(amount) != whole || amount - whole != fraction)
                throw new InvalidPersistedStateException();
            return amount;
        }
        catch (ArithmeticException) { throw new InvalidPersistedStateException(); }
    }
}
