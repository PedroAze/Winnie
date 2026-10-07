using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Finance.Api.Tests.Assistente;

public class ModoAplicacaoTests
{
    private const string Laboratorio = "Server=.\\SQLEXPRESS;Database=FinanceEstudos;Integrated Security=True;TrustServerCertificate=True";
    private const string Pessoal = "Server=.\\SQLEXPRESS;Database=FinanceAssistenteTests;Integrated Security=True;TrustServerCertificate=True";

    private static WebApplicationFactory<Program> Factory(string? modo, string? pessoal = Pessoal) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ModoAplicacao", modo ?? "");
            builder.UseSetting("ConnectionStrings:Finance", Laboratorio);
            builder.UseSetting("ConnectionStrings:Assistente", pessoal ?? "");
        });

    [Theory]
    [InlineData("/api/contas")]
    [InlineData("/")]
    [InlineData("/index.html")]
    public async Task AssistenteNaoExpoeLaboratorio(string rota)
    {
        using var factory = Factory("Assistente");
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(rota)).StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Laboratorio")]
    public async Task AusenciaDeModoPreservaPaginaDoLaboratorio(string? modo)
    {
        using var factory = Factory(modo);
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
    }

    [Theory]
    [InlineData("Assistente,Laboratorio")]
    [InlineData("desconhecido")]
    public void RejeitaModoInvalidoOuSimultaneo(string modo)
    {
        using var factory = Factory(modo);
        Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("nao e uma conexao")]
    [InlineData("Server=.\\SQLEXPRESS;Integrated Security=True")]
    public void AssistenteExigeConexaoPropriaValida(string? connection)
    {
        using var factory = Factory("Assistente", connection);
        Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
    }

    [Theory]
    [InlineData("FinanceEstudos")]
    [InlineData("financeestudos")]
    public void AssistenteRejeitaCatalogoDoLaboratorio(string catalogo)
    {
        using var factory = Factory("Assistente", $"Server=localhost;Database={catalogo};Integrated Security=True");
        Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
    }
}
