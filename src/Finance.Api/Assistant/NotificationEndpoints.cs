using System.Text.Json;
using System.Text.Json.Serialization;
using Finance.Infrastructure.Assistant;

namespace Finance.Api.Assistant;

public static class NotificationEndpoints
{
    private const int MaxBodyBytes = 32768;

    // Unknown fields are rejected: the envelope is signed (HMAC), so it must be exactly what the app sent.
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    public static void MapNotifications(this WebApplication app)
    {
        app.MapPost("/api/assistente/observacoes", async (HttpContext context, NotificationImportService service, CancellationToken ct) =>
        {
            try
            {
                var body = await ReadLimitedBodyAsync(context.Request, ct);
                var envelope = JsonSerializer.Deserialize<EnvelopeObservacao>(body, Json) ?? throw new ImportRejectedException(400);
                var result = await service.ImportAsync(envelope, ct);
                return Results.Json(new { eventoId = result.EventId, observacaoId = result.NotificationId, estado = result.Status },
                    statusCode: result.IsNew ? StatusCodes.Status201Created : StatusCodes.Status200OK);
            }
            catch (JsonException)
            {
                return AssistantProblems.Error(context, 400, "entrada_invalida", "Envelope invalido.");
            }
            catch (ImportRejectedException ex)
            {
                return AssistantProblems.Error(context, ex.Status, "importacao_rejeitada", "Confira autorizacao, origem e dados da observacao.");
            }
        }).RequireAuthorization();
    }

    // Reads in chunks so an oversized body is rejected without being buffered whole.
    private static async Task<byte[]> ReadLimitedBodyAsync(HttpRequest request, CancellationToken ct)
    {
        if (request.ContentLength > MaxBodyBytes) throw new ImportRejectedException(413);
        using var body = new MemoryStream();
        var buffer = new byte[4096];
        int read;
        while ((read = await request.Body.ReadAsync(buffer, ct)) > 0)
        {
            if (body.Length + read > MaxBodyBytes) throw new ImportRejectedException(413);
            body.Write(buffer, 0, read);
        }
        return body.ToArray();
    }
}
