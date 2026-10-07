namespace Finance.Domain.Exceptions;

public sealed class SaldoInsuficienteException : Exception
{
    public SaldoInsuficienteException()
        : base("O saldo disponível é insuficiente para realizar o saque.")
    {
    }
}