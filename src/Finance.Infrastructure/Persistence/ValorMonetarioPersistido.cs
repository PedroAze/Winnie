using Finance.Infrastructure.Exceptions;
namespace Finance.Infrastructure.Persistence;
internal static class ValorMonetarioPersistido
{
    public static (decimal Inteiro, byte Centavos) Separar(decimal valor) =>
        (decimal.Truncate(valor), checked((byte)((valor - decimal.Truncate(valor)) * 100m)));
    public static decimal Restaurar(decimal inteiro, byte centavos)
    {
        try
        {
            if (inteiro < 0 || inteiro != decimal.Truncate(inteiro) || centavos > 99
                || (inteiro == decimal.MaxValue && centavos != 0)) throw new EstadoPersistidoInvalidoException();
            var fracao = centavos / 100m;
            var valor = inteiro + fracao;
            if (decimal.Truncate(valor) != inteiro || valor - inteiro != fracao)
                throw new EstadoPersistidoInvalidoException();
            return valor;
        }
        catch (ArithmeticException) { throw new EstadoPersistidoInvalidoException(); }
    }
}
