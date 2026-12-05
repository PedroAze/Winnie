using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Finance.Api.Assistente;

public interface IConsultaCnpj
{
    Task<DadosPublicosCnpj?> ConsultarAsync(string cnpj, CancellationToken cancellationToken);
}

/// <summary>Dados públicos do CNPJ como vêm da consulta externa (ainda não persistidos).</summary>
public sealed record DadosPublicosCnpj(string Cnpj, string? NomeFantasia, string? RazaoSocial, int? Cnae, string? Atividade);

public sealed class BrasilApiCnpjClient(HttpClient httpClient, ILogger<BrasilApiCnpjClient> logger) : IConsultaCnpj
{
    public async Task<DadosPublicosCnpj?> ConsultarAsync(string cnpj, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await httpClient.GetAsync($"api/cnpj/v1/{cnpj}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound || response.StatusCode == HttpStatusCode.BadRequest) return null;
            if (!response.IsSuccessStatusCode) throw new HttpRequestException("Consulta pública de CNPJ indisponível.");
            var dados = await response.Content.ReadFromJsonAsync<RespostaBrasilApi>(cancellationToken: cancellationToken);
            return dados is null ? null : new DadosPublicosCnpj(cnpj, dados.NomeFantasia, dados.RazaoSocial, dados.CnaeFiscal, dados.CnaeFiscalDescricao);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning("Consulta pública de CNPJ indisponível.");
            return null;
        }
    }

    private sealed record RespostaBrasilApi(
        [property: JsonPropertyName("nome_fantasia")] string? NomeFantasia,
        [property: JsonPropertyName("razao_social")] string? RazaoSocial,
        [property: JsonPropertyName("cnae_fiscal")] int? CnaeFiscal,
        [property: JsonPropertyName("cnae_fiscal_descricao")] string? CnaeFiscalDescricao);
}
