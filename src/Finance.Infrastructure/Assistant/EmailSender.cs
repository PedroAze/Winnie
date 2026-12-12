using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Finance.Infrastructure.Assistant;

public sealed class EmailUnavailableException : Exception
{
    public EmailUnavailableException() : base("Email service unavailable.") { }
}

// Subjects and bodies are read by the person, so they stay in Portuguese.
public sealed class EmailSender(IConfiguration configuration) : IEmailSender<ApplicationUser>
{
    private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(30);

    public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink) =>
        SendAsync(email, "Confirme seu acesso", "Confirme seu email: " + WebUtility.HtmlDecode(confirmationLink));

    public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink) =>
        SendAsync(email, "Recuperacao de acesso", "Recupere seu acesso: " + WebUtility.HtmlDecode(resetLink));

    public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode) =>
        SendAsync(email, "Recuperacao de acesso", "Codigo de recuperacao: " + resetCode);

    private async Task SendAsync(string email, string subject, string body)
    {
        var host = configuration["Assistente:Email:Host"];
        var from = configuration["Assistente:Email:From"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from)) throw new EmailUnavailableException();
        try
        {
            using var client = CreateSmtpClient(host);
            using var mail = new MailMessage(from, email, subject, body);
            using var timeout = new CancellationTokenSource(SendTimeout);
            await client.SendMailAsync(mail, timeout.Token);
        }
        catch (Exception ex) when (ex is SmtpException or OperationCanceledException or ArgumentException or FormatException)
        {
            throw new EmailUnavailableException();
        }
    }

    private SmtpClient CreateSmtpClient(string host)
    {
        var client = new SmtpClient(host, configuration.GetValue("Assistente:Email:Port", 587))
        {
            EnableSsl = configuration.GetValue("Assistente:Email:EnableSsl", true),
            UseDefaultCredentials = false,
        };
        var username = configuration["Assistente:Email:Username"];
        if (!string.IsNullOrEmpty(username))
            client.Credentials = new NetworkCredential(username, configuration["Assistente:Email:Password"]);
        return client;
    }
}
