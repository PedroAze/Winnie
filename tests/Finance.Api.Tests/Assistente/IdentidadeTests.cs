using System.Text.Json;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Finance.Infrastructure.Assistant;
using System.Net;
using System.Net.Http.Json;

namespace Finance.Api.Tests.Assistente;

public class IdentidadeTests
{
    [Fact]
    public async Task CadastroEnviaConfirmacaoEPerfilExigeAcesso()
    {
        using var banco = new AssistenteFixture();
        using var api = new ApiAssistenteCenario(banco);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.GetAsync("/api/assistente/perfil")).StatusCode);
        var pessoa = banco.PessoaA;
        var response = await api.Client.PostAsJsonAsync("/api/assistente/auth/register", new { email = pessoa.Email, password = pessoa.Senha });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(banco.Emails.Ler(pessoa.Email, "confirmacao"));
    }

    [Fact]
    public async Task EmailNormalizadoUnicoELoginExigeConfirmacao()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        var pessoa = banco.PessoaA;
        Assert.Equal(HttpStatusCode.OK, (await api.Client.PostAsJsonAsync("/api/assistente/auth/register", new { email = pessoa.Email, password = pessoa.Senha })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistente/auth/login", new { email = pessoa.Email, password = pessoa.Senha })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await api.Client.PostAsJsonAsync("/api/assistente/auth/register", new { email = pessoa.Email.ToUpperInvariant(), password = pessoa.Senha })).StatusCode);
        Assert.Single(banco.Emails.Ler(pessoa.Email, "confirmacao"));
    }

    private static async Task<JsonElement> Tokens(ApiAssistenteCenario api, PessoaTeste pessoa)
    {
        var response = await api.Client.PostAsJsonAsync("/api/assistente/auth/login?useCookies=false", new { email = pessoa.Email, password = pessoa.Senha });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).Clone();
    }

    [Fact]
    public async Task LogoutRevogaAcessoRefreshETodasAsSessoes()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        await api.RegistrarEConfirmar(banco.PessoaA, banco);
        var tokens = await Tokens(api, banco.PessoaA);
        Assert.Equal(1800, tokens.GetProperty("expiresIn").GetInt32());
        using var first = api.Factory.CreateClient();
        first.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        using var second = await api.Entrar(banco.PessoaA);
        Assert.Equal(HttpStatusCode.OK, (await first.PutAsJsonAsync("/api/assistente/perfil", new { nomeExibicao = " Ana " })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await second.GetAsync("/api/assistente/auth/manage/info")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await first.PostAsync("/api/assistente/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await first.GetAsync("/api/assistente/perfil")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await second.GetAsync("/api/assistente/auth/manage/info")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistente/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() })).StatusCode);
    }

    [Fact]
    public async Task AcessoExpiraEm30MinutosERefreshEm7Dias()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        await api.RegistrarEConfirmar(banco.PessoaA, banco);
        var tokens = await Tokens(api, banco.PessoaA);
        using var client = api.Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        banco.Relogio.Avancar(TimeSpan.FromMinutes(30) + TimeSpan.FromSeconds(1));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/assistente/perfil")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await api.Client.PostAsJsonAsync("/api/assistente/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() })).StatusCode);
        banco.Relogio.Avancar(TimeSpan.FromDays(7));
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistente/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() })).StatusCode);
    }

    [Fact]
    public async Task RecuperacaoUsaEmailSemRetornarCodigoERevogaTokensAnteriores()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        await api.RegistrarEConfirmar(banco.PessoaA, banco);
        var tokens = await Tokens(api, banco.PessoaA);
        var response = await api.Client.PostAsJsonAsync("/api/assistente/auth/forgotPassword", new { email = banco.PessoaA.Email });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var codigo = Assert.Single(banco.Emails.Ler(banco.PessoaA.Email, "recuperacao-codigo"));
        Assert.DoesNotContain(codigo, await response.Content.ReadAsStringAsync());
        var nova = "NovaSenha!Ab12345";
        Assert.Equal(HttpStatusCode.OK, (await api.Client.PostAsJsonAsync("/api/assistente/auth/resetPassword", new { email = banco.PessoaA.Email, resetCode = codigo, newPassword = nova })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistente/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistente/auth/login", new { email = banco.PessoaA.Email, password = banco.PessoaA.Senha })).StatusCode);
        using var client = await api.Entrar(banco.PessoaA with { Senha = nova });
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/assistente/perfil")).StatusCode);
    }

    [Fact]
    public async Task CincoFalhasBloqueiamContaEExcessoDeTentativasRetorna429()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        await api.RegistrarEConfirmar(banco.PessoaA, banco);
        for (var i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistente/auth/login", new { email = banco.PessoaA.Email, password = "Incorreta!1" })).StatusCode);
        var sexta = await api.Client.PostAsJsonAsync("/api/assistente/auth/login", new { email = banco.PessoaA.Email, password = banco.PessoaA.Senha });
        Assert.Equal(HttpStatusCode.TooManyRequests, sexta.StatusCode);
        Assert.NotNull(sexta.Headers.RetryAfter);
        using var scope = api.Factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = (await users.FindByEmailAsync(banco.PessoaA.Email))!;
        Assert.True(await users.IsLockedOutAsync(user));
        Assert.InRange((user.LockoutEnd!.Value - DateTimeOffset.UtcNow).TotalMinutes, 4, 5.1);
        // Simula passagem do prazo via API publica do Identity, sem esperar cinco minutos.
        Assert.True((await users.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddSeconds(-1))).Succeeded);
        using var outroHost = new ApiAssistenteCenario(banco);
        using var client = await outroHost.Entrar(banco.PessoaA);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/assistente/perfil")).StatusCode);
    }

    [Fact]
    public async Task Nome_invalido_explica_o_limite_em_texto_legivel()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");

        var resposta = await client.PutAsJsonAsync("/api/assistente/perfil", new { nomeExibicao = " " });

        var problema = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Informe um nome de 1 a 100 caracteres.", problema.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task PerfilInvalidoPreservaNomeECookiesNaoSaoAceitos()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        using var client = await api.PrepararPessoa(banco.PessoaA, banco, " Ana ");
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync("/api/assistente/perfil", new { nomeExibicao = " " })).StatusCode);
        var perfil = await client.GetFromJsonAsync<JsonElement>("/api/assistente/perfil");
        Assert.Equal("Ana", perfil.GetProperty("nomeExibicao").GetString());
        var cookie = await api.Client.PostAsJsonAsync("/api/assistente/auth/login?useCookies=true", new { email = banco.PessoaA.Email, password = banco.PessoaA.Senha });
        Assert.Equal(HttpStatusCode.BadRequest, cookie.StatusCode);
        Assert.False(cookie.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task VariacoesDaMesmaRotaNaoContornamLimiteNemHabilitamCookies()
    {
        using var banco = new AssistenteFixture(); using var api = new ApiAssistenteCenario(banco);
        await api.RegistrarEConfirmar(banco.PessoaA, banco);
        var cookies = await api.Client.PostAsJsonAsync("/api/assistente/auth/LOGIN/?useCookies=true", new { email = banco.PessoaA.Email, password = banco.PessoaA.Senha });
        Assert.Equal(HttpStatusCode.BadRequest, cookies.StatusCode);
        Assert.False(cookies.Headers.Contains("Set-Cookie"));
        foreach (var rota in new[] { "login", "LOGIN", "login/", "LoGiN" })
            Assert.Equal(HttpStatusCode.Unauthorized, (await api.Client.PostAsJsonAsync("/api/assistente/auth/" + rota, new { email = "ausente@example.test", password = "Incorreta!1" })).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await api.Client.PostAsJsonAsync("/api/assistente/auth/Login/", new { email = "ausente@example.test", password = "Incorreta!1" })).StatusCode);
    }
}
