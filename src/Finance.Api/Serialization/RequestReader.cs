using System.Net.Http.Headers;
using System.Text.Json;
using Finance.Api.Errors;

namespace Finance.Api.Serialization;

internal static class RequestReader
{
    public static async Task<string> ReadField(HttpRequest request, string field)
    {
        if (!MediaTypeHeaderValue.TryParse(request.ContentType, out var media) ||
            !string.Equals(media.MediaType, "application/json", StringComparison.OrdinalIgnoreCase) ||
            media.Parameters.Any(p => !string.Equals(p.Name, "charset", StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(p.Value?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase)))
            throw LabProblems.InvalidInput("invalid_content_type", "Use application/json com codificação UTF-8.", 415);

        JsonDocument document;
        try
        {
            document = await JsonDocument.ParseAsync(request.Body, cancellationToken: request.HttpContext.RequestAborted);
        }
        catch (JsonException)
        {
            throw LabProblems.InvalidInput("invalid_request", "O corpo deve conter um objeto JSON válido.");
        }

        using (document)
        {
            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw LabProblems.InvalidInput("invalid_request", "O corpo deve ser um objeto JSON.");

            var properties = document.RootElement.EnumerateObject().ToArray();
            if (properties.Any(p => p.Name != field) || properties.Length > 1)
                throw LabProblems.InvalidInput("invalid_request", "Há campos desconhecidos ou repetidos na solicitação.");

            if (!document.RootElement.TryGetProperty(field, out var value) || value.ValueKind != JsonValueKind.String)
                throw LabProblems.InvalidInput(field == "holder" ? "invalid_holder" : "invalid_amount",
                    $"O campo {field} é obrigatório e deve ser texto.");

            return value.GetString()!;
        }
    }

    public static Guid ReadId(string id)
    {
        if (!Guid.TryParseExact(id, "D", out var guid) || guid == Guid.Empty)
            throw LabProblems.InvalidInput("invalid_id", "Use um identificador de conta válido com hífens.");
        return guid;
    }
}
