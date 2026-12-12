using Finance.Domain.Assistente;

namespace Finance.Domain.Tests.Assistente;

public sealed class TransacaoOpenFinanceTests
{
    // Convenções medidas nos dados reais do Pluggy (spec 019): o tipo é consistente
    // nas duas contas; o sinal do valor, não.
    [Theory]
    [InlineData(-100, "DEBIT", -100)]   // conta: saída
    [InlineData(250, "CREDIT", 250)]    // conta: entrada
    [InlineData(80, "DEBIT", -80)]      // cartão: compra vem positiva
    [InlineData(-900, "CREDIT", 900)]   // cartão: pagamento da fatura vem negativo
    [InlineData(-30, "debit", -30)]     // tipo sem diferenciar maiúsculas
    [InlineData(-45, null, -45)]        // sem tipo: vale o sinal
    [InlineData(45, "TRANSFER", 45)]    // tipo desconhecido: vale o sinal
    public void ValorEfetivoSegueOTipoENaoOSinal(decimal valor, string? tipo, decimal esperado)
        => Assert.Equal(esperado, Nova(valor, tipo).ValorEfetivo);

    [Fact]
    public void AtualizarRecalculaOValorEfetivo()
    {
        var transacao = Nova(-10m, "DEBIT");

        transacao.Atualizar(transacao.Data, "COMPRA", 75m, "BRL", "POSTED", "DEBIT", DateTimeOffset.UtcNow);

        Assert.Equal(-75m, transacao.ValorEfetivo);
    }

    private static readonly Guid Ana = Guid.NewGuid();

    private static TransacaoOpenFinance Nova(decimal valor, string? tipo) => new(
        Guid.NewGuid(), Ana, Guid.NewGuid(), Guid.NewGuid().ToString("N"),
        new DateTimeOffset(2026, 11, 10, 12, 0, 0, TimeSpan.Zero), "TESTE", valor, "BRL", "POSTED", tipo,
        DateTimeOffset.UtcNow);
}
