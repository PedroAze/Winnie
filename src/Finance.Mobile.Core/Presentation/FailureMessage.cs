using System.Net;
using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

public static class FailureMessage
{
    public const string Offline = "Sem conexão com a API. Confira se a API está em execução no PC e se o celular está conectado ao PC pelo ADB (USB ou depuração sem fio) com a ponte ativa.";
    public const string SessionExpired = "Sua sessão expirou. Entre novamente para continuar.";

    public static string Of(Exception exception) => exception switch
    {
        ApiFailure { Status: HttpStatusCode.Unauthorized } => SessionExpired,
        ApiFailure failure => failure.Message,
        HttpRequestException or TaskCanceledException => Offline,
        _ => "Não foi possível concluir agora. Tente novamente."
    };
}
