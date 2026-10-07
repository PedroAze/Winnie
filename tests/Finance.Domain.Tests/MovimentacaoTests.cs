using Finance.Domain.Entities;
namespace Finance.Domain.Tests;
public class MovimentacaoTests
{
    [Theory]
    [InlineData(TipoMovimentacao.Deposito)]
    [InlineData(TipoMovimentacao.Saque)]
    public void ConservaValoresENormalizaInstante(TipoMovimentacao tipo)
    {
        var data = new DateTimeOffset(2026, 10, 2, 8, 0, 0, TimeSpan.FromHours(-3));
        var m = new Movimentacao(tipo, decimal.MaxValue, 0m, data);
        Assert.Equal(tipo, m.Tipo);
        Assert.Equal(decimal.MaxValue, m.Valor);
        Assert.Equal(0m, m.SaldoResultante);
        Assert.Equal(data, m.OcorridaEm);
        Assert.Equal(TimeSpan.Zero, m.OcorridaEm.Offset);
    }
    [Theory]
    [InlineData(0, 1, 0)]
    [InlineData(3, 1, 0)]
    [InlineData(1, 0, 0)]
    [InlineData(1, -1, 0)]
    [InlineData(1, 0.001, 0)]
    [InlineData(1, 1, -1)]
    [InlineData(1, 1, 0.001)]
    public void RejeitaEstadoInvalido(int tipo, decimal valor, decimal saldo) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Movimentacao((TipoMovimentacao)tipo, valor, saldo, DateTimeOffset.UtcNow));
    [Fact]
    public void RejeitaDataAusente() => Assert.Throws<ArgumentOutOfRangeException>(
        () => new Movimentacao(TipoMovimentacao.Deposito, 1m, 1m, default));
}
