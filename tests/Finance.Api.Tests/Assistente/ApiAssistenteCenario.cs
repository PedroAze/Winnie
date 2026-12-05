using Finance.Infrastructure.Assistente;
using Microsoft.AspNetCore.Identity;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Assistente;

internal sealed class ApiAssistenteCenario : IDisposable
{
    private readonly string _keyring = Path.Combine(Path.GetTempPath(), "FinanceKeys_" + Guid.NewGuid().ToString("N"));
    public WebApplicationFactory<Program> Factory { get; }
    public HttpClient Client { get; }

    public ApiAssistenteCenario(IAssistenteFixture banco, Action<IServiceCollection>? configurar = null)
    {
        Directory.CreateDirectory(_keyring);
        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ModoAplicacao", "Assistente");
            builder.UseSetting("Assistente:Importacao:ChaveHmac", Convert.ToBase64String(new byte[32]));
            builder.UseSetting("ConnectionStrings:Assistente", banco.ConnectionString);
            builder.UseSetting("Assistente:Banco:Provedor", banco.Provedor);
            builder.UseSetting("Assistente:KeyRingPath", _keyring);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(banco.Relogio);
                services.AddSingleton(banco.Emails);
                services.RemoveAll<IEmailSender<UsuarioIdentity>>();
                services.AddSingleton<IEmailSender<UsuarioIdentity>, EmailSenderTeste<UsuarioIdentity>>();
                configurar?.Invoke(services);
            });
        });
        Client = Factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
    }

    // Exige login real do contrato; nunca fabrica claims ou simula autenticacao aprovada.
    // Exercita o Identity real e o perfil por HTTP.
    public async Task<HttpClient> Entrar(PessoaTeste pessoa)
    {
        var client = Factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        try
        {
            var response = await client.PostAsJsonAsync("/api/assistente/auth/login?useCookies=false", new { email = pessoa.Email, password = pessoa.Senha });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.RootElement.GetProperty("accessToken").GetString());
            return client;
        }
        catch { client.Dispose(); throw; }
    }

    public async Task RegistrarEConfirmar(PessoaTeste pessoa, IAssistenteFixture banco)
    {
        var response = await Client.PostAsJsonAsync("/api/assistente/auth/register", new { email = pessoa.Email, password = pessoa.Senha });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var link = WebUtility.HtmlDecode(Assert.Single(banco.Emails.Ler(pessoa.Email, "confirmacao")));
        Assert.Equal(HttpStatusCode.OK, (await Client.GetAsync(new Uri(link).PathAndQuery)).StatusCode);
    }

    public async Task<HttpClient> PrepararPessoa(PessoaTeste pessoa, IAssistenteFixture banco, string nome)
    {
        await RegistrarEConfirmar(pessoa, banco);
        var client = await Entrar(pessoa);
        var response = await client.PutAsJsonAsync("/api/assistente/perfil", new { nomeExibicao = nome });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return client;
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
        Directory.Delete(_keyring, true);
    }
}
