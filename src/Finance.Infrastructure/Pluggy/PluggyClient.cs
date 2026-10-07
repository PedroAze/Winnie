using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Finance.Infrastructure.Pluggy;

public sealed class PluggyClient(
    HttpClient httpClient,
    IOptions<PluggyOptions> options,
    TimeProvider timeProvider,
    ILogger<PluggyClient> logger) : IPluggyClient
{
    private readonly PluggyOptions _options = options.Value;
    private readonly SemaphoreSlim _authenticationLock = new(1, 1);
    private string? _apiKey;
    private DateTimeOffset _apiKeyExpiresAt;

    public async Task<PluggyConnectTokenResponse> CreateConnectTokenAsync(
        string? clientUserId,
        CancellationToken cancellationToken)
    {
        var response = await SendWithAuthenticationAsync(
            () => new HttpRequestMessage(HttpMethod.Post, "connect_token")
            {
                Content = JsonContent.Create(new
                {
                    options = new { clientUserId }
                })
            },
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw await CreateDependencyExceptionAsync(response, "criar token de conexão", cancellationToken);

        return await response.Content.ReadFromJsonAsync<PluggyConnectTokenResponse>(cancellationToken)
            ?? throw new PluggyDependencyException("A Pluggy devolveu uma resposta vazia ao criar o token de conexão.");
    }

    public async Task<PluggyItemsResponse> ListItemsAsync(CancellationToken cancellationToken)
    {
        var response = await SendWithAuthenticationAsync(
            () => new HttpRequestMessage(HttpMethod.Get, "items"),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw await CreateDependencyExceptionAsync(response, "listar conexoes", cancellationToken);

        return await response.Content.ReadFromJsonAsync<PluggyItemsResponse>(cancellationToken)
            ?? throw new PluggyDependencyException("A Pluggy devolveu uma resposta vazia.");
    }

    public async Task<PluggyItem> GetItemAsync(
        string itemId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(itemId))
            throw new ArgumentException("O identificador do Item é obrigatório.", nameof(itemId));

        var response = await SendWithAuthenticationAsync(
            () => new HttpRequestMessage(
                HttpMethod.Get,
                $"items/{Uri.EscapeDataString(itemId.Trim())}"),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw await CreateDependencyExceptionAsync(response, "consultar conexao", cancellationToken);

        return await response.Content.ReadFromJsonAsync<PluggyItem>(cancellationToken)
            ?? throw new PluggyDependencyException("A Pluggy devolveu uma conexão vazia.");
    }

    public async Task<PluggyAccountsResponse> ListAccountsAsync(
        string itemId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(itemId))
            throw new ArgumentException("O identificador do Item é obrigatório.", nameof(itemId));

        var response = await SendWithAuthenticationAsync(
            () => new HttpRequestMessage(
                HttpMethod.Get,
                $"accounts?itemId={Uri.EscapeDataString(itemId.Trim())}"),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw await CreateDependencyExceptionAsync(response, "listar contas", cancellationToken);

        return await response.Content.ReadFromJsonAsync<PluggyAccountsResponse>(cancellationToken)
            ?? throw new PluggyDependencyException("A Pluggy devolveu uma resposta vazia ao listar contas.");
    }

    public async Task<PluggyTransactionsResponse> ListTransactionsAsync(
        string accountId,
        string? cursor,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(accountId))
            throw new ArgumentException("O identificador da conta é obrigatório.", nameof(accountId));

        var query = $"accountId={Uri.EscapeDataString(accountId.Trim())}";
        if (!string.IsNullOrWhiteSpace(cursor))
            query += $"&cursor={Uri.EscapeDataString(cursor)}";

        var response = await SendWithAuthenticationAsync(
            () => new HttpRequestMessage(HttpMethod.Get, $"v2/transactions?{query}"),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw await CreateDependencyExceptionAsync(response, "listar transacoes", cancellationToken);

        return await response.Content.ReadFromJsonAsync<PluggyTransactionsResponse>(cancellationToken)
            ?? throw new PluggyDependencyException("A Pluggy devolveu uma resposta vazia ao listar transações.");
    }

    private async Task<HttpResponseMessage> SendWithAuthenticationAsync(
        Func<HttpRequestMessage> requestFactory,
        CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            var apiKey = await GetApiKeyAsync(cancellationToken);
            using var request = requestFactory();
            request.Headers.Add("X-API-KEY", apiKey);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            var response = await httpClient.SendAsync(request, cancellationToken);
            if (response.StatusCode != HttpStatusCode.Unauthorized || attempt == 1)
                return response;

            response.Dispose();
            InvalidateApiKey();
        }

        throw new InvalidOperationException("A autenticação Pluggy não foi concluída.");
    }

    private async Task<string> GetApiKeyAsync(CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(_options.ApiKey))
            return _options.ApiKey;

        if (!string.IsNullOrWhiteSpace(_apiKey)
            && _apiKeyExpiresAt > timeProvider.GetUtcNow().AddMinutes(1))
            return _apiKey;

        await _authenticationLock.WaitAsync(cancellationToken);
        try
        {
            if (!string.IsNullOrWhiteSpace(_apiKey)
                && _apiKeyExpiresAt > timeProvider.GetUtcNow().AddMinutes(1))
                return _apiKey;

            if (string.IsNullOrWhiteSpace(_options.ClientId)
                || string.IsNullOrWhiteSpace(_options.ClientSecret))
            {
                throw new PluggyDependencyException(
                    "Configure Pluggy:ClientId e Pluggy:ClientSecret nos segredos locais.");
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, "auth")
            {
                Content = JsonContent.Create(new
                {
                    clientId = _options.ClientId,
                    clientSecret = _options.ClientSecret
                })
            };
            using var response = await httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                throw await CreateDependencyExceptionAsync(response, "autenticar", cancellationToken);

            var authentication = await response.Content
                .ReadFromJsonAsync<PluggyAuthenticationResponse>(cancellationToken)
                ?? throw new PluggyDependencyException("A Pluggy não devolveu uma API Key.");

            if (string.IsNullOrWhiteSpace(authentication.ApiKey))
                throw new PluggyDependencyException("A Pluggy devolveu uma API Key vazia.");

            _apiKey = authentication.ApiKey;
            _apiKeyExpiresAt = timeProvider.GetUtcNow().AddHours(2);
            return _apiKey;
        }
        finally
        {
            _authenticationLock.Release();
        }
    }

    private void InvalidateApiKey()
    {
        _apiKey = null;
        _apiKeyExpiresAt = default;
        logger.LogWarning("A API Key temporaria da Pluggy foi invalidada após resposta 401.");
    }

    private static async Task<PluggyDependencyException> CreateDependencyExceptionAsync(
        HttpResponseMessage response,
        string operation,
        CancellationToken cancellationToken)
    {
        var detail = await response.Content.ReadAsStringAsync(cancellationToken);
        return new PluggyDependencyException(
            $"Falha ao {operation} na Pluggy (HTTP {(int)response.StatusCode}).",
            detail.Length > 500 ? detail[..500] : detail,
            response.StatusCode,
            operation);
    }
}

public sealed class PluggyDependencyException(
    string message,
    string? providerDetail = null,
    HttpStatusCode? providerStatusCode = null,
    string? operation = null)
    : Exception(message)
{
    public string? ProviderDetail { get; } = providerDetail;
    public HttpStatusCode? ProviderStatusCode { get; } = providerStatusCode;
    public string? Operation { get; } = operation;
}
