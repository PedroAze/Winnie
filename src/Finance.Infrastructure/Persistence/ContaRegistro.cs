namespace Finance.Infrastructure.Persistence;
public sealed class ContaRegistro
{
    public Guid Id { get; set; }
    public string Titular { get; set; } = "";
    public decimal SaldoInteiro { get; set; }
    public byte SaldoCentavos { get; set; }
    public byte[] Versao { get; set; } = [];
    public decimal SaldoReferenciaInteiro { get; set; }
    public byte SaldoReferenciaCentavos { get; set; }
    public DateTimeOffset InicioAcompanhamento { get; set; }
    public bool HistoricoParcial { get; set; }
    public long UltimaSequencia { get; set; }
}
