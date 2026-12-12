namespace Finance.Domain.Exceptions;

public sealed class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException()
        : base("The available balance is not enough for the withdrawal.")
    {
    }
}