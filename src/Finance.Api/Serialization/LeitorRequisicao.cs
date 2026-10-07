using System.Net.Http.Headers;
using System.Text.Json;
using Finance.Api.Errors;

namespace Finance.Api.Serialization;

internal static class LeitorRequisicao
{
    public static async Task<string> LerCampo(HttpRequest request, string campo)
    {
        if (!MediaTypeHeaderValue.TryParse(request.ContentType, out var media) ||
            !string.Equals(media.MediaType, "application/json", StringComparison.OrdinalIgnoreCase) ||
            media.Parameters.Any(p => !string.Equals(p.Name, "charset", StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(p.Value?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase)))
            throw ProblemasHttp.Entrada("tipo_conteudo_invalido", "Use application/json com codificação UTF-8.", 415);

        JsonDocument document;
        try
        {
            document = await JsonDocument.ParseAsync(request.Body, cancellationToken: request.HttpContext.RequestAborted);
        }
        catch (JsonException)
        {
            throw ProblemasHttp.Entrada("requisicao_invalida", "O corpo deve conter um objeto JSON válido.");
        }

        using (document)
        {
            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw ProblemasHttp.Entrada("requisicao_invalida", "O corpo deve ser um objeto JSON.");

            var propriedades = document.RootElement.EnumerateObject().ToArray();
            if (propriedades.Any(p => p.Name != campo) || propriedades.Length > 1)
                throw ProblemasHttp.Entrada("requisicao_invalida", "Há campos desconhecidos ou repetidos na solicitação.");

            if (!document.RootElement.TryGetProperty(campo, out var value) || value.ValueKind != JsonValueKind.String)
                throw ProblemasHttp.Entrada(campo == "titular" ? "titular_invalido" : "valor_invalido",
                    $"O campo {campo} é obrigatório e deve ser texto.");

            return value.GetString()!;
        }
    }

    public static Guid LerId(string id)
    {
        if (!Guid.TryParseExact(id, "D", out var guid) || guid == Guid.Empty)
            throw ProblemasHttp.Entrada("identificador_invalido", "Use um identificador de conta válido com hífens.");
        return guid;
    }
}
