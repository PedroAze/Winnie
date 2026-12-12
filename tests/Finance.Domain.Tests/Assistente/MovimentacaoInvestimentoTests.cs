using Finance.Domain.Assistente;

namespace Finance.Domain.Tests.Assistente;

public sealed class MovimentacaoInvestimentoTests
{
    [Theory]
    [InlineData("APLIC RDB")]
    [InlineData("RESGATE RDB")]
    [InlineData("Aplicação CDB")]
    [InlineData("Resgate poupança")]
    [InlineData("Transferência para cofrinhos")]
    [InlineData("Guardado na caixinha")]
    public void ReconheceAplicacaoEResgate(string descricao)
        => Assert.True(MovimentacaoInvestimento.Reconhece(descricao));

    [Theory]
    [InlineData("PAGAMENTO APLICATIVO TRANSPORTE")] // "APLIC" só como palavra inteira
    [InlineData("RENDIMENTO")]                      // juros são renda de verdade
    [InlineData("PIX ENVIADO ACME INVESTIMENTO")]   // pode ser pagamento a empresa
    [InlineData("SUPERMERCADO")]
    [InlineData("")]
    [InlineData(null)]
    public void NaoReconheceOQueNaoETrocaDeLugar(string? descricao)
        => Assert.False(MovimentacaoInvestimento.Reconhece(descricao));

    [Fact]
    public void RecusaDaPessoaImpedeNovaMarcacao()
    {
        var transacao = new TransacaoOpenFinance(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "t1",
            DateTimeOffset.UtcNow, "APLIC RDB", -100m, "BRL", "POSTED", "DEBIT", DateTimeOffset.UtcNow);

        Assert.True(transacao.DefinirInvestimento(true));
        Assert.True(transacao.MovimentacaoInterna);
        transacao.RecusarInvestimento();

        Assert.False(transacao.DefinirInvestimento(true));
        Assert.False(transacao.Investimento);
        Assert.False(transacao.MovimentacaoInterna);
        Assert.Throws<InvalidOperationException>(transacao.RecusarInvestimento);
    }
}
