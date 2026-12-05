using System.Net;
using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Apresentacao;

public static class MensagemDeFalha
{
    public const string SemConexao = "Sem conexão com a API. Confira se a API está em execução no PC e se o celular está conectado ao PC pelo ADB (USB ou depuração sem fio) com a ponte ativa.";
    public const string SessaoExpirada = "Sua sessão expirou. Entre novamente para continuar.";

    public static string Para(Exception exception) => exception switch
    {
        FalhaApi { Status: HttpStatusCode.Unauthorized } => SessaoExpirada,
        FalhaApi falha => falha.Message,
        HttpRequestException or TaskCanceledException => SemConexao,
        _ => "Não foi possível concluir agora. Tente novamente."
    };
}
