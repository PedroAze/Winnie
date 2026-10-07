using Finance.Domain.Assistente;
namespace Finance.Domain.Tests.Assistente;
public class AutorizacaoCapturaTests
{
    [Fact] public void OrigemInvalidaNaoAlteraAutorizacaoAnterior()
    {
        var i=new Instalacao(Guid.NewGuid(),Guid.NewGuid());var now=DateTimeOffset.UtcNow;
        i.Configurar(new[]{"nubank"},true,now);
        Assert.Throws<ArgumentException>(()=>i.Configurar(new[]{"outro"},false,now.AddHours(1)));
        Assert.True(i.Autoriza("nubank"));Assert.Equal(now,i.ConsentimentoEm);Assert.False(i.Autoriza("itau"));
    }
    [Fact] public void PausaImpedeCapturaESemOrigensNaoAtiva()
    {
        var i=new Instalacao(Guid.NewGuid(),Guid.NewGuid());
        Assert.Throws<ArgumentException>(()=>i.Configurar(Array.Empty<string>(),true,DateTimeOffset.UtcNow));
        i.Configurar(new[]{"itau"},true,DateTimeOffset.UtcNow);i.Configurar(new[]{"itau"},false,DateTimeOffset.UtcNow);
        Assert.False(i.Autoriza("itau"));
    }
}
