using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public class FailureMessageTests
{
    [Fact]
    public void InvalidSessionHasItsOwnGuidance() =>
        Assert.Equal(FailureMessage.SessionExpired, FailureMessage.Of(new ApiFailure(HttpStatusCode.Unauthorized)));

    [Fact]
    public void NetworkFailureHasConnectionGuidance() =>
        Assert.Equal(FailureMessage.Offline, FailureMessage.Of(new HttpRequestException()));

    [Fact]
    public void OtherHttpErrorKeepsTheApisSafeMessage() =>
        Assert.Equal("Muitas tentativas. Aguarde um minuto.", FailureMessage.Of(new ApiFailure(HttpStatusCode.TooManyRequests)));

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.UnprocessableEntity)]
    public void InvalidRequestPointsToTheFields(HttpStatusCode status) =>
        Assert.Equal("Não foi possível concluir. Confira os campos informados.", FailureMessage.Of(new ApiFailure(status)));

    // Regression: with the local database down, the API answered 500 and the app said
    // "Confira os campos informados", blaming the person for a server failure.
    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.BadGateway)]
    [InlineData(HttpStatusCode.GatewayTimeout)]
    public void ServerErrorSaysTheApiFailedAndNeverBlamesTheFields(HttpStatusCode status)
    {
        var message = FailureMessage.Of(new ApiFailure(status));

        Assert.StartsWith("A API encontrou um erro interno.", message);
        Assert.DoesNotContain("campos", message);
    }

    [Fact]
    public void ServiceUnavailableKeepsItsSpecificGuidance() =>
        Assert.Equal("Serviço indisponível. Verifique a API e o email local.",
            FailureMessage.Of(new ApiFailure(HttpStatusCode.ServiceUnavailable)));

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.Conflict)]
    [InlineData(HttpStatusCode.PreconditionRequired)]
    public void OtherClientErrorAsksToReloadWithoutBlamingTheFields(HttpStatusCode status) =>
        Assert.Equal("Não foi possível concluir agora. Recarregue a tela e tente novamente.", FailureMessage.Of(new ApiFailure(status)));
}
