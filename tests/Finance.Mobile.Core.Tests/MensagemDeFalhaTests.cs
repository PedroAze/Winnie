using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Apresentacao;

namespace Finance.Mobile.Core.Tests;

public class MensagemDeFalhaTests
{
    [Fact]
    public void SessaoInvalidaTemOrientacaoPropria() =>
        Assert.Equal(MensagemDeFalha.SessaoExpirada, MensagemDeFalha.Para(new FalhaApi(HttpStatusCode.Unauthorized)));

    [Fact]
    public void FalhaDeRedeTemOrientacaoDeConexao() =>
        Assert.Equal(MensagemDeFalha.SemConexao, MensagemDeFalha.Para(new HttpRequestException()));

    [Fact]
    public void OutroErroHttpPreservaMensagemSeguraDaApi() =>
        Assert.Equal("Muitas tentativas. Aguarde um minuto.", MensagemDeFalha.Para(new FalhaApi(HttpStatusCode.TooManyRequests)));
}
