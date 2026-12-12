using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using Finance.Api.Assistant;

namespace Finance.Api.Tests.Assistente;

public class FundacaoTests
{
    private static WebApplicationFactory<Program> Factory(string keyring, bool falha = false) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ModoAplicacao", "Assistente");
            // Esses cenários não chegam a abrir conexão; o banco só precisa ser válido para a configuração.
            builder.UseSetting("ConnectionStrings:Assistente", "Host=localhost;Database=finance_tests_fundacao;Username=teste;Password=teste");
            builder.UseSetting("Assistente:KeyRingPath", keyring);
            if (falha) builder.ConfigureServices(services => services.AddSingleton<IStartupFilter, FalhaFilter>());
        });

    [Fact]
    public void ConfiguracaoLinuxSemCertificadoFalhaSemTentarIniciarAplicacao()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => AssistantDataProtection.ValidateLinuxCertificate(null, null));

        Assert.Contains("certificate", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task HealthNaoExigeAutenticacaoENaoExpoeDadosPessoais()
    {
        using var keys = new ChavesTemporarias();
        using var factory = Factory(keys.Path);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("{\"status\":\"ok\"}", await response.Content.ReadAsStringAsync());
    }
    [Fact]
    public async Task FalhaNaoExpoeDetalhesInternosEIncluiCorrelacao()
    {
        using var keys = new ChavesTemporarias();
        using var factory = Factory(keys.Path, true);
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/_teste/falha");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var text = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("SEGREDO_TESTE", text);
        using var doc = JsonDocument.Parse(text);
        Assert.Equal("erro_interno", doc.RootElement.GetProperty("codigo").GetString());
        Assert.False(string.IsNullOrWhiteSpace(doc.RootElement.GetProperty("correlationId").GetString()));
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString());
    }

    [Fact]
    public void ChavesPersistidasSobrevivemReinicioESaoIsoladasDoLaboratorio()
    {
        using var keys = new ChavesTemporarias();
        string payload;
        using (var first = Factory(keys.Path))
        {
            payload = first.Services.GetRequiredService<IDataProtectionProvider>()
                .CreateProtector("teste-pendente").Protect("CONTEUDO_TESTE");
        }
        Assert.NotEmpty(Directory.GetFiles(keys.Path, "*.xml"));
        Assert.All(Directory.GetFiles(keys.Path, "*.xml"), file =>
            Assert.DoesNotContain("CONTEUDO_TESTE", File.ReadAllText(file)));
        using var second = Factory(keys.Path);
        Assert.Equal("CONTEUDO_TESTE", second.Services.GetRequiredService<IDataProtectionProvider>()
            .CreateProtector("teste-pendente").Unprotect(payload));
        var outraAplicacao = DataProtectionProvider.Create(new DirectoryInfo(keys.Path),
            options => options.SetApplicationName("Finance.Laboratorio"));
        Assert.Throws<CryptographicException>(() => outraAplicacao.CreateProtector("teste-pendente").Unprotect(payload));
    }

    private sealed class FalhaFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.Run(_ => throw new InvalidOperationException("SEGREDO_TESTE"));
        };
    }

    private sealed class ChavesTemporarias : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "FinanceKeys_" + Guid.NewGuid().ToString("N"));
        public ChavesTemporarias() => Directory.CreateDirectory(Path);
        public void Dispose() => Directory.Delete(Path, true);
    }
}
