using Finance.Infrastructure.Assistant;
using Microsoft.AspNetCore.Identity;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Assistant;

internal sealed class AssistantApiScenario : IDisposable
{
    private readonly string _keyring = Path.Combine(Path.GetTempPath(), "FinanceKeys_" + Guid.NewGuid().ToString("N"));
    public WebApplicationFactory<Program> Factory { get; }
    public HttpClient Client { get; }

    public AssistantApiScenario(IAssistantFixture fixture, Action<IServiceCollection>? configure = null)
    {
        Directory.CreateDirectory(_keyring);
        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ModoAplicacao", "Assistente");
            builder.UseSetting("Assistente:Importacao:ChaveHmac", Convert.ToBase64String(new byte[32]));
            builder.UseSetting("ConnectionStrings:Assistente", fixture.ConnectionString);
            builder.UseSetting("Assistente:KeyRingPath", _keyring);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(fixture.Clock);
                services.AddSingleton(fixture.Emails);
                services.RemoveAll<IEmailSender<ApplicationUser>>();
                services.AddSingleton<IEmailSender<ApplicationUser>, TestEmailSender<ApplicationUser>>();
                configure?.Invoke(services);
            });
        });
        Client = Factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
    }

    // Uses a real login through the contract; never fakes claims or an approved authentication.
    public async Task<HttpClient> LogIn(TestPerson person)
    {
        var client = Factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        try
        {
            var response = await client.PostAsJsonAsync("/api/assistant/auth/login?useCookies=false", new { email = person.Email, password = person.Password });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.RootElement.GetProperty("accessToken").GetString());
            return client;
        }
        catch { client.Dispose(); throw; }
    }

    public async Task SignUpAndConfirm(TestPerson person, IAssistantFixture fixture)
    {
        var response = await Client.PostAsJsonAsync("/api/assistant/auth/register", new { email = person.Email, password = person.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var link = WebUtility.HtmlDecode(Assert.Single(fixture.Emails.Read(person.Email, "confirmacao")));
        Assert.Equal(HttpStatusCode.OK, (await Client.GetAsync(new Uri(link).PathAndQuery)).StatusCode);
    }

    public async Task<HttpClient> PreparePerson(TestPerson person, IAssistantFixture fixture, string name)
    {
        await SignUpAndConfirm(person, fixture);
        var client = await LogIn(person);
        var response = await client.PutAsJsonAsync("/api/assistant/profile", new { displayName = name });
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
