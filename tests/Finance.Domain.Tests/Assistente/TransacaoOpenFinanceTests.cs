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

    [Fact]
    public void ParearLigaAsDuasPontasEDesfazerImpedeNovoPareamento()
    {
        var saida = Nova(-500m, "DEBIT");
        var entrada = Nova(500m, "CREDIT");

        TransacaoOpenFinance.Parear(saida, entrada);
        Assert.Equal(entrada.Id, saida.ContrapartidaId);
        Assert.Equal(saida.Id, entrada.ContrapartidaId);

        TransacaoOpenFinance.Desfazer(saida, entrada);
        Assert.Null(saida.ContrapartidaId);
        Assert.Null(entrada.ContrapartidaId);
        Assert.True(saida.ContrapartidaRecusada);
        Assert.True(entrada.ContrapartidaRecusada);
        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Parear(saida, entrada));
    }

    [Fact]
    public void SepararDesfazOParSemVirarRecusa()
    {
        var saida = Nova(-500m, "DEBIT");
        var entrada = Nova(500m, "CREDIT");
        TransacaoOpenFinance.Parear(saida, entrada);

        TransacaoOpenFinance.Separar(entrada, saida);

        Assert.Null(saida.ContrapartidaId);
        Assert.False(saida.ContrapartidaRecusada);
        Assert.False(entrada.ContrapartidaRecusada);
        TransacaoOpenFinance.Parear(saida, entrada); // a conciliação pode voltar a pareá-las
        Assert.Equal(entrada.Id, saida.ContrapartidaId);
        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Separar(saida, Nova(500m, "CREDIT")));
    }

    [Fact]
    public void NaoPareiaConsigoMesmaNemQuemJaTemPar()
    {
        var saida = Nova(-500m, "DEBIT");
        var entrada = Nova(500m, "CREDIT");
        var outra = Nova(500m, "CREDIT");

        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Parear(saida, saida));
        TransacaoOpenFinance.Parear(saida, entrada);
        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Parear(saida, outra));
    }

    [Fact]
    public void DesfazerExigeQueOsDoisSejamOParUmDoOutro()
    {
        var saida = Nova(-500m, "DEBIT");
        var entrada = Nova(500m, "CREDIT");
        TransacaoOpenFinance.Parear(saida, entrada);

        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Desfazer(saida, Nova(500m, "CREDIT")));
    }

    [Fact]
    public void NuncaPareiaTransacoesDePessoasDiferentes()
    {
        var daAna = Nova(-500m, "DEBIT");
        var daBia = Nova(500m, "CREDIT", pessoa: Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Parear(daAna, daBia));
    }

    private static readonly Guid Ana = Guid.NewGuid();

    private static TransacaoOpenFinance Nova(decimal valor, string? tipo, Guid? pessoa = null) => new(
        Guid.NewGuid(), pessoa ?? Ana, Guid.NewGuid(), Guid.NewGuid().ToString("N"),
        new DateTimeOffset(2026, 11, 10, 12, 0, 0, TimeSpan.Zero), "TESTE", valor, "BRL", "POSTED", tipo,
        DateTimeOffset.UtcNow);
}
