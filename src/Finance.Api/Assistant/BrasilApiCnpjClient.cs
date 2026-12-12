using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Finance.Api.Assistant;

public interface ICnpjLookup
{
    Task<PublicCnpjData?> FindAsync(string cnpj, CancellationToken cancellationToken);
}

/// <summary>Public CNPJ data as returned by the external lookup (not stored yet).</summary>
public sealed record PublicCnpjData(string Cnpj, string? TradeName, string? LegalName, int? Cnae, string? Activity);

/// <summary>
/// BrasilAPI lookup. An unavailable lookup is not an error for the person: the merchant just
/// stays without public data, so failures return null.
/// </summary>
public sealed class BrasilApiCnpjClient(HttpClient httpClient, ILogger<BrasilApiCnpjClient> logger) : ICnpjLookup
{
    public async Task<PublicCnpjData?> FindAsync(string cnpj, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await httpClient.GetAsync($"api/cnpj/v1/{cnpj}", cancellationToken);
            if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest) return null;
            if (!response.IsSuccessStatusCode) throw new HttpRequestException("Public CNPJ lookup unavailable.");
            var body = await response.Content.ReadFromJsonAsync<BrasilApiResponse>(cancellationToken: cancellationToken);
            return body is null ? null : new PublicCnpjData(cnpj, body.TradeName, body.LegalName, body.Cnae, body.CnaeDescription);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning("Public CNPJ lookup unavailable.");
            return null;
        }
    }

    private sealed record BrasilApiResponse(
        [property: JsonPropertyName("nome_fantasia")] string? TradeName,
        [property: JsonPropertyName("razao_social")] string? LegalName,
        [property: JsonPropertyName("cnae_fiscal")] int? Cnae,
        [property: JsonPropertyName("cnae_fiscal_descricao")] string? CnaeDescription);
}
