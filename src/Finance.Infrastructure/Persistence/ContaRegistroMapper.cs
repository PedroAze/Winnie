using Finance.Domain.Entities;
using Finance.Infrastructure.Exceptions;
namespace Finance.Infrastructure.Persistence;
internal static class ContaRegistroMapper
{
    public static Conta Restaurar(ContaRegistro registro)
    {
        try
        {
            if (registro.Id == Guid.Empty) throw new EstadoPersistidoInvalidoException();
            return Conta.Restaurar(registro.Titular,
                ValorMonetarioPersistido.Restaurar(registro.SaldoInteiro, registro.SaldoCentavos));
        }
        catch (Exception erro) when (erro is ArgumentException or ArithmeticException)
        { throw new EstadoPersistidoInvalidoException(); }
    }
    public static void Atualizar(ContaRegistro registro, Conta conta)
    {
        registro.Titular = conta.Titular;
        (registro.SaldoInteiro, registro.SaldoCentavos) = ValorMonetarioPersistido.Separar(conta.Saldo);
    }
}
