using System.Text.Json;
using System.Text.Json.Serialization;
using Finance.Infrastructure.Assistant;
namespace Finance.Api.Assistente;
public static class ObservacoesEndpoints
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    public static void MapearObservacoes(this WebApplication app)
    {
        app.MapPost("/api/assistente/observacoes", async (HttpContext context, NotificationImportService service, CancellationToken ct) =>
        {
            try
            {
                if (context.Request.ContentLength > 32768) throw new ImportRejectedException(413);
                using var body = new MemoryStream(); var buffer = new byte[4096]; int read;
                while ((read = await context.Request.Body.ReadAsync(buffer, ct)) > 0)
                { if (body.Length + read > 32768) throw new ImportRejectedException(413); body.Write(buffer, 0, read); }
                var envelope = JsonSerializer.Deserialize<EnvelopeObservacao>(body.ToArray(), Json) ?? throw new ImportRejectedException(400);
                var result = await service.ImportAsync(envelope, ct);
                return Results.Json(new { eventoId = result.EventId, observacaoId = result.NotificationId, estado = result.Status }, statusCode: result.IsNew ? 201 : 200);
            }
            catch (JsonException) { return ProblemasAssistente.Erro(context, 400, "entrada_invalida", "Envelope invalido."); }
            catch (ImportRejectedException ex) { return ProblemasAssistente.Erro(context, ex.Status, "importacao_rejeitada", "Confira autorizacao, origem e dados da observacao."); }
        }).RequireAuthorization();
    }
}
