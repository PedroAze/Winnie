namespace Finance.Domain.Exceptions;

public sealed class PrecisaoMonetariaException : ArithmeticException
{
    public PrecisaoMonetariaException()
        : base("O resultado monetário não pode ser representado exatamente.")
    {
    }
}