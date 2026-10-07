using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
namespace Finance.Mobile.Core.Api;

public sealed class FalhaApi(HttpStatusCode status, TimeSpan? retryAfter = null) : Exception(status switch
{
    HttpStatusCode.Unauthorized => "Entre novamente. Confira a senha e a confirmacao do email.",
    HttpStatusCode.TooManyRequests => "Muitas tentativas. Aguarde um minuto.",
    HttpStatusCode.PreconditionFailed => "Registro alterado. Recarregue antes de salvar.",
    HttpStatusCode.ServiceUnavailable => "Servico indisponivel. Verifique a API e o email local.",
    _ => "Nao foi possivel concluir. Confira os campos informados."
}) { public HttpStatusCode Status { get; } = status; public TimeSpan? RetryAfter { get; } = retryAfter; }
public sealed record RespostaApi(JsonElement Dados, string? ETag);
public sealed class ClienteAssistente(HttpClient http, Sessao sessao)
{
    private readonly SemaphoreSlim renovacao = new(1, 1);
    public async Task<RespostaApi> Enviar(HttpMethod method, string rota, object? body = null, bool autenticado = true, string? etag = null)
    {
        var geracao = sessao.Geracao;
        var original = sessao.Atual;
        if (autenticado && original is null) throw new FalhaApi(HttpStatusCode.Unauthorized);
        var response = await Requisitar(method, rota, body, autenticado ? original : null, etag);
        if (autenticado && response.StatusCode == HttpStatusCode.Unauthorized)
        {
            response.Dispose();
            await renovacao.WaitAsync();
            try
            {
                // Nunca renovar uma sessao encerrada/trocada enquanto a resposta estava em voo.
                var atual = sessao.Atual;
                if (atual is null || sessao.Geracao != geracao) throw new FalhaApi(HttpStatusCode.Unauthorized);
                if (atual == original)
                {
                    using var refresh = await Requisitar(HttpMethod.Post, "auth/refresh", new { refreshToken = atual.RefreshToken }, null, null);
                    if (!refresh.IsSuccessStatusCode) throw new FalhaApi(refresh.StatusCode);
                    var tokens = await refresh.Content.ReadFromJsonAsync<Tokens>() ?? throw new InvalidOperationException("Resposta incompleta.");
                    if (sessao.Atual != atual) throw new FalhaApi(HttpStatusCode.Unauthorized);
                    if (!sessao.Renovar(atual, tokens)) throw new FalhaApi(HttpStatusCode.Unauthorized);
                }

            }
            finally { renovacao.Release(); }
            response = await Requisitar(method, rota, body, sessao.Atual, etag);
        }
        using (response)
        {
            if (autenticado && sessao.Geracao != geracao) throw new FalhaApi(HttpStatusCode.Unauthorized);
            if (!response.IsSuccessStatusCode) throw new FalhaApi(response.StatusCode, response.Headers.RetryAfter?.Delta ?? (response.Headers.RetryAfter?.Date - DateTimeOffset.UtcNow));
            var text = await response.Content.ReadAsStringAsync();
            return new(string.IsNullOrWhiteSpace(text) ? default : JsonSerializer.Deserialize<JsonElement>(text), response.Headers.ETag?.ToString());
        }
    }
    public async Task Entrar(string email, string password)
    {
        var response = await Enviar(HttpMethod.Post, "auth/login?useCookies=false", new { email, password }, false);
        sessao.Entrar(new(response.Dados.GetProperty("accessToken").GetString()!, response.Dados.GetProperty("refreshToken").GetString()!));
    }
    public Task Sair() => sessao.Sair(async tokens =>
    {
        using var response = await Requisitar(HttpMethod.Post, "auth/logout", null, tokens, null);
        if (!response.IsSuccessStatusCode) throw new HttpRequestException("Revogacao nao confirmada.");
    });
    private Task<HttpResponseMessage> Requisitar(HttpMethod method, string rota, object? body, Tokens? tokens, string? etag)
    {
        var request = new HttpRequestMessage(method, rota);
        if (body is not null) request.Content = JsonContent.Create(body);
        if (tokens is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        if (etag is not null) request.Headers.TryAddWithoutValidation("If-Match", etag);
        return Executar(request);
    }
    private async Task<HttpResponseMessage> Executar(HttpRequestMessage request)
    {
        using (request) return await http.SendAsync(request);
    }
}
