using System.Text.Json;
using System.Text.Json.Nodes;

namespace Finance.Mobile.Core.Capture;

/// <summary>
/// The notification envelope kept in the device queue until it is sent to the API.
/// </summary>
/// <remarks>
/// Until refactor 4b the fields were saved in Portuguese. An old envelope may still be in the
/// queue when the app is updated; the API would reject it (400) and capture would pause. That is
/// why the queue renames the old fields when reading, without touching the values (the API's HMAC
/// covers them).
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
