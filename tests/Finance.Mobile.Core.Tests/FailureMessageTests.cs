using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public class FailureMessageTests
{
    [Fact]
    public void SessaoInvalidaTemOrientacaoPropria() =>
        Assert.Equal(FailureMessage.SessionExpired, FailureMessage.Of(new ApiFailure(HttpStatusCode.Unauthorized)));

    [Fact]
    public void FalhaDeRedeTemOrientacaoDeConexao() =>
        Assert.Equal(FailureMessage.Offline, FailureMessage.Of(new HttpRequestException()));

    [Fact]
    public void OutroErroHttpPreservaMensagemSeguraDaApi() =>
        Assert.Equal("Muitas tentativas. Aguarde um minuto.", FailureMessage.Of(new ApiFailure(HttpStatusCode.TooManyRequests)));
}
