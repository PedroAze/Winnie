namespace Finance.Domain.Exceptions;

public sealed class MonetaryPrecisionException : ArithmeticException
{
    public MonetaryPrecisionException()
        : base("The monetary result cannot be represented exactly.")
    {
    }
}