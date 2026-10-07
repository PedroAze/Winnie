using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
namespace Finance.Infrastructure.Assistente;

public sealed class EnvioEmailIndisponivelException : Exception
{
    public EnvioEmailIndisponivelException() : base("Servico de email indisponivel.") { }
}

public sealed class EmailSender(IConfiguration configuration) : IEmailSender<UsuarioIdentity>
{
    public Task SendConfirmationLinkAsync(UsuarioIdentity user, string email, string confirmationLink) =>
        Enviar(email, "Confirme seu acesso", "Confirme seu email: " + WebUtility.HtmlDecode(confirmationLink));
    public Task SendPasswordResetLinkAsync(UsuarioIdentity user, string email, string resetLink) =>
        Enviar(email, "Recuperacao de acesso", "Recupere seu acesso: " + WebUtility.HtmlDecode(resetLink));
    public Task SendPasswordResetCodeAsync(UsuarioIdentity user, string email, string resetCode) =>
        Enviar(email, "Recuperacao de acesso", "Codigo de recuperacao: " + resetCode);

    private async Task Enviar(string email, string assunto, string mensagem)
    {
        var host = configuration["Assistente:Email:Host"];
        var from = configuration["Assistente:Email:From"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from)) throw new EnvioEmailIndisponivelException();
        try
        {
            using var client = new SmtpClient(host, configuration.GetValue("Assistente:Email:Port", 587))
            { EnableSsl = configuration.GetValue("Assistente:Email:EnableSsl", true), UseDefaultCredentials = false };
            var username = configuration["Assistente:Email:Username"];
            if (!string.IsNullOrEmpty(username)) client.Credentials = new NetworkCredential(username, configuration["Assistente:Email:Password"]);
            using var mail = new MailMessage(from, email, assunto, mensagem);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            await client.SendMailAsync(mail, timeout.Token);
        }
        catch (Exception ex) when (ex is SmtpException or OperationCanceledException or ArgumentException or FormatException)
        { throw new EnvioEmailIndisponivelException(); }
    }
}
