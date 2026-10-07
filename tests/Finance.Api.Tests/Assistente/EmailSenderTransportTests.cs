using System.Net;
using System.Net.Sockets;
using System.Text;
using Finance.Infrastructure.Assistente;
using Microsoft.Extensions.Configuration;
namespace Finance.Api.Tests.Assistente;
public class EmailSenderTransportTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LinkEmTextoSimplesMantemSeparadorDeQueryValido(bool recuperar)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var receber = Receber(listener, timeout.Token);
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>
        {
            ["Assistente:Email:Host"]="127.0.0.1", ["Assistente:Email:Port"]=((IPEndPoint)listener.LocalEndpoint).Port.ToString(),
            ["Assistente:Email:From"]="finance@example.test", ["Assistente:Email:EnableSsl"]="false"
        }).Build();
        var sender = new EmailSender(config);
        const string link="https://localhost:5081/confirmEmail?userId=pessoa&amp;code=teste%2Bcodigo";
        if(recuperar) await sender.SendPasswordResetLinkAsync(new UsuarioIdentity(), "pessoa@example.test",link);
        else await sender.SendConfirmationLinkAsync(new UsuarioIdentity(), "pessoa@example.test",link);
        var mime = (await receber).Replace("=\r\n", "").Replace("=\n", "");
        Assert.Contains("text/plain",mime);
        Assert.DoesNotContain("&amp;",mime);
        Assert.Contains("&code",mime);
        Assert.Contains("teste%2Bcodigo",mime);
    }
    private static async Task<string> Receber(TcpListener listener,CancellationToken ct)
    {
        using var client=await listener.AcceptTcpClientAsync(ct);using var stream=client.GetStream();
        using var reader=new StreamReader(stream,Encoding.ASCII);using var writer=new StreamWriter(stream,Encoding.ASCII){AutoFlush=true,NewLine="\r\n"};
        await writer.WriteLineAsync("220 localhost test");var mensagem=new StringBuilder();bool data=false;
        while(await reader.ReadLineAsync(ct) is string line)
        {
            if(data){if(line=="."){data=false;await writer.WriteLineAsync("250 queued");}else mensagem.AppendLine(line);continue;}
            if(line.StartsWith("DATA",StringComparison.OrdinalIgnoreCase)){data=true;await writer.WriteLineAsync("354 send");}
            else if(line.StartsWith("QUIT",StringComparison.OrdinalIgnoreCase)){await writer.WriteLineAsync("221 bye");break;}
            else await writer.WriteLineAsync("250 ok");
        }
        return mensagem.ToString();
    }
}
