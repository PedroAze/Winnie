using Finance.Mobile.Core.Captura;
namespace Finance.Mobile.Core.Tests;
public class IdentidadeObservacaoTests
{
    [Fact] public void CallbackInalteradoPreservaIdentidadeEDiaOriginal()
    {
        var now = DateTimeOffset.Parse("2026-10-04T23:59:00-03:00");
        var first = IdentidadeObservacao.Receber(null, 1, "hash", now);
        Assert.Equal(first, IdentidadeObservacao.Receber(first, 1, "hash", now.AddDays(1)));
    }
    [Fact] public void RemocaoENovaPublicacaoNaoFundemComprasIguais()
    {
        var first = IdentidadeObservacao.Receber(null, 1, "hash", DateTimeOffset.Now);
        var second = IdentidadeObservacao.Receber(first with { Removida = true }, 1, "hash", DateTimeOffset.Now);
        Assert.NotEqual(first.EventoId, second.EventoId); Assert.Null(second.Relacionado);
    }
    [Fact] public void AtualizacaoGeraIdentidadeRelacionadaSemMudarAnterior()
    {
        var first = IdentidadeObservacao.Receber(null, 1, "hash", DateTimeOffset.Now);
        var next = IdentidadeObservacao.Receber(first, 2, "outro", DateTimeOffset.Now);
        Assert.NotEqual(first.EventoId, next.EventoId); Assert.Equal(first.EventoId, next.Relacionado);
        Assert.Equal("hash", first.Hash);
    }
}
