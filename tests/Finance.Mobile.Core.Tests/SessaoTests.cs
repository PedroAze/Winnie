using Finance.Mobile.Core.Api;
namespace Finance.Mobile.Core.Tests;
public class SessaoTests
{
    private sealed class Memoria : ICredenciais
    {
        public Tokens? Valor;
        public Tokens? Ler() => Valor;
        public void Salvar(Tokens tokens) => Valor = tokens;
        public void Limpar() => Valor = null;
    }
    [Fact] public async Task LogoutLimpaAntesDaRedeEInformaFalhaOffline()
    {
        var store = new Memoria(); var sessao = new Sessao(store);
        sessao.Entrar(new("acesso", "refresh"));
        await sessao.Sair(tokens => { Assert.Null(sessao.Atual); throw new HttpRequestException(); });
        Assert.Null(store.Valor); Assert.True(sessao.RevogacaoPendente);
    }
    [Fact] public async Task LogoutOnlineEnviaTokenAnteriorELimpaSessao()
    {
        var sessao = new Sessao(new Memoria()); sessao.Entrar(new("anterior", "refresh"));
        await sessao.Sair(tokens => { Assert.Equal("anterior", tokens.AccessToken); return Task.CompletedTask; });
        Assert.Null(sessao.Atual); Assert.False(sessao.RevogacaoPendente);
    }
    [Fact] public void NovaPessoaNaoReutilizaCredenciaisAnteriores()
    {
        var sessao = new Sessao(new Memoria()); sessao.Entrar(new("A", "RA")); sessao.Entrar(new("B", "RB"));
        Assert.Equal("B", sessao.Atual!.AccessToken); Assert.Equal("RB", sessao.Atual.RefreshToken);
    }
    [Fact] public void TokenVazioNaoAlteraSessaoValida()
    {
        var sessao = new Sessao(new Memoria()); sessao.Entrar(new("A", "RA"));
        Assert.Throws<ArgumentException>(() => sessao.Entrar(new("", "RB")));
        Assert.Equal("A", sessao.Atual!.AccessToken);
    }
}
