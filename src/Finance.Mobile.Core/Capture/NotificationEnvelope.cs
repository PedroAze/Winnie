using System.Text.Json;
using System.Text.Json.Nodes;

namespace Finance.Mobile.Core.Capture;

/// <summary>
/// O envelope de notificação guardado na fila do aparelho até ser enviado à API.
/// </summary>
/// <remarks>
/// Até o refactor 4b os campos eram gravados em português. Um envelope antigo ainda pode estar
/// na fila quando o app é atualizado; a API o recusaria (400) e a captura seria pausada. Por isso
/// a fila renomeia os campos antigos ao ler, sem mexer nos valores (o HMAC da API é sobre eles).
/// </remarks>
public static class NotificationEnvelope
{
    private static readonly Dictionary<string, string> OldNames = new(StringComparer.Ordinal)
    {
        ["eventoId"] = "eventId",
        ["instalacaoId"] = "installationId",
        ["banco"] = "bank",
        ["pacote"] = "package",
        ["chaveNotificacao"] = "notificationKey",
        ["primeiroRecebimento"] = "firstReceivedAt",
        ["dataLocalRecebimento"] = "localReceivedDate",
        ["titulo"] = "title",
        ["texto"] = "text",
        ["eventoRelacionadoId"] = "relatedEventId",
    };

    public static JsonElement WithCurrentNames(JsonElement envelope)
    {
        if (envelope.ValueKind != JsonValueKind.Object) return envelope;
        var current = new JsonObject();
        foreach (var field in envelope.EnumerateObject())
        {
            var name = OldNames.GetValueOrDefault(field.Name, field.Name);
            current[name] = JsonNode.Parse(field.Value.GetRawText());
        }
        return JsonSerializer.SerializeToElement(current);
    }
}
