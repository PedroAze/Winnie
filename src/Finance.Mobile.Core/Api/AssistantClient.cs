using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
namespace Finance.Mobile.Core.Api;

public sealed class ApiFailure(HttpStatusCode status, TimeSpan? retryAfter = null) : Exception(Describe(status))
{
    public HttpStatusCode Status { get; } = status;
    public TimeSpan? RetryAfter { get; } = retryAfter;

    // Only 400 and 422 mean the request itself was invalid. Any other status must not
    // send the person back to the fields: a 500 is the server's fault, not theirs.
    private static string Describe(HttpStatusCode status) => status switch
    {
        HttpStatusCode.Unauthorized => "Entre novamente. Confira a senha e a confirmação do email.",
        HttpStatusCode.TooManyRequests => "Muitas tentativas. Aguarde um minuto.",
        HttpStatusCode.PreconditionFailed => "Registro alterado. Recarregue antes de salvar.",
        HttpStatusCode.ServiceUnavailable => "Serviço indisponível. Verifique a API e o email local.",
        HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity => "Não foi possível concluir. Confira os campos informados.",
        >= HttpStatusCode.InternalServerError => "A API encontrou um erro interno. Tente novamente em instantes; se continuar, confira se a API e o banco de dados estão em execução no PC.",
        _ => "Não foi possível concluir agora. Recarregue a tela e tente novamente."
    };
}
public sealed record ApiResponse(JsonElement Data, string? ETag);
public sealed class AssistantClient(HttpClient http, Session session)
{
    private readonly SemaphoreSlim renewal = new(1, 1);
    public async Task<ApiResponse> Send(HttpMethod method, string route, object? body = null, bool authenticated = true, string? etag = null)
    {
        var generation = session.Generation;
        var original = session.Current;
        if (authenticated && original is null) throw new ApiFailure(HttpStatusCode.Unauthorized);
        var response = await SendRequest(method, route, body, authenticated ? original : null, etag);
        if (authenticated && response.StatusCode == HttpStatusCode.Unauthorized)
        {
            response.Dispose();
            await renewal.WaitAsync();
            try
            {
                // Never renew a session that was ended or replaced while the response was in flight.
                var current = session.Current;
                if (current is null || session.Generation != generation) throw new ApiFailure(HttpStatusCode.Unauthorized);
                if (current == original)
                {
                    using var refresh = await SendRequest(HttpMethod.Post, "auth/refresh", new { refreshToken = current.RefreshToken }, null, null);
                    if (!refresh.IsSuccessStatusCode) throw new ApiFailure(refresh.StatusCode);
                    var tokens = await refresh.Content.ReadFromJsonAsync<Tokens>() ?? throw new InvalidOperationException("The token refresh response was empty.");
                    if (session.Current != current) throw new ApiFailure(HttpStatusCode.Unauthorized);
                    if (!session.Renew(current, tokens)) throw new ApiFailure(HttpStatusCode.Unauthorized);
                }

            }
            finally { renewal.Release(); }
            response = await SendRequest(method, route, body, session.Current, etag);
        }
        using (response)
        {
            if (authenticated && session.Generation != generation) throw new ApiFailure(HttpStatusCode.Unauthorized);
            if (!response.IsSuccessStatusCode) throw new ApiFailure(response.StatusCode, response.Headers.RetryAfter?.Delta ?? (response.Headers.RetryAfter?.Date - DateTimeOffset.UtcNow));
            var text = await response.Content.ReadAsStringAsync();
            return new(string.IsNullOrWhiteSpace(text) ? default : JsonSerializer.Deserialize<JsonElement>(text), response.Headers.ETag?.ToString());
        }
    }
    public async Task SignIn(string email, string password)
    {
        var response = await Send(HttpMethod.Post, "auth/login?useCookies=false", new { email, password }, false);
        session.SignIn(new(response.Data.GetProperty("accessToken").GetString()!, response.Data.GetProperty("refreshToken").GetString()!));
    }
    public Task SignOut() => session.SignOut(async tokens =>
    {
        using var response = await SendRequest(HttpMethod.Post, "auth/logout", null, tokens, null);
        if (!response.IsSuccessStatusCode) throw new HttpRequestException("The API did not confirm the token revocation.");
    });
    private Task<HttpResponseMessage> SendRequest(HttpMethod method, string route, object? body, Tokens? tokens, string? etag)
    {
        var request = new HttpRequestMessage(method, route);
        if (body is not null) request.Content = JsonContent.Create(body);
        if (tokens is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        if (etag is not null) request.Headers.TryAddWithoutValidation("If-Match", etag);
        return Execute(request);
    }
    private async Task<HttpResponseMessage> Execute(HttpRequestMessage request)
    {
        using (request) return await http.SendAsync(request);
    }
}
