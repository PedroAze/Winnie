namespace Finance.Domain.Entities;
public sealed class Movimentacao
{
    public TipoMovimentacao Tipo { get; }
    public decimal Valor { get; }
    public decimal SaldoResultante { get; }
    public DateTimeOffset OcorridaEm { get; }
    public Movimentacao(TipoMovimentacao tipo, decimal valor, decimal saldoResultante, DateTimeOffset ocorridaEm)
    {
        if (tipo is not (TipoMovimentacao.Deposito or TipoMovimentacao.Saque))
            throw new ArgumentOutOfRangeException(nameof(tipo));
        if (valor <= 0 || !Centavos(valor)) throw new ArgumentOutOfRangeException(nameof(valor));
        if (saldoResultante < 0 || !Centavos(saldoResultante)) throw new ArgumentOutOfRangeException(nameof(saldoResultante));
        if (ocorridaEm == default) throw new ArgumentOutOfRangeException(nameof(ocorridaEm));
        Tipo = tipo; Valor = valor; SaldoResultante = saldoResultante;
        OcorridaEm = ocorridaEm.ToUniversalTime();
    }
    private static bool Centavos(decimal valor)
    {
        var fracao = (valor - decimal.Truncate(valor)) * 100m;
        return fracao == decimal.Truncate(fracao);
    }
}
