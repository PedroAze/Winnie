namespace Finance.Infrastructure.Persistence;
public sealed class MovimentacaoRegistro
{
    public Guid Id { get; set; }
    public Guid ContaId { get; set; }
    public long Sequencia { get; set; }
    public byte Tipo { get; set; }
    public decimal ValorInteiro { get; set; }
    public byte ValorCentavos { get; set; }
    public decimal SaldoResultanteInteiro { get; set; }
    public byte SaldoResultanteCentavos { get; set; }
    public DateTimeOffset OcorridaEm { get; set; }
}
