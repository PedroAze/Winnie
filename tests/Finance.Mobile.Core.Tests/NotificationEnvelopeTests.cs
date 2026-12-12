using System.Text.Json;
using Finance.Mobile.Core.Capture;

namespace Finance.Mobile.Core.Tests;

public class NotificationEnvelopeTests
{
    [Fact]
    public void Envelope_antigo_da_fila_ganha_os_nomes_atuais_sem_mudar_valores()
    {
        var old = JsonSerializer.SerializeToElement(new
        {
            eventId = "e1", installationId = "i1", bank = "nubank", package = "com.nu.production", notificationKey = "k",
            postTime = 7L, firstReceivedAt = "2026-10-04T09:00:00-03:00", localReceivedDate = "2026-10-04",
            title = "Título", text = "Compra de R$ 1,00", relatedEventId = (string?)null,
        });

        var current = NotificationEnvelope.WithCurrentNames(old);

        Assert.Equal(
            ["eventId", "installationId", "bank", "package", "notificationKey", "postTime", "firstReceivedAt",
             "localReceivedDate", "title", "text", "relatedEventId"],
            current.EnumerateObject().Select(x => x.Name));
        Assert.Equal("Compra de R$ 1,00", current.GetProperty("text").GetString());
        Assert.Equal(7L, current.GetProperty("postTime").GetInt64());
        Assert.Equal(JsonValueKind.Null, current.GetProperty("relatedEventId").ValueKind);
    }

    [Fact]
    public void Envelope_ja_atual_fica_igual()
    {
        var current = JsonSerializer.SerializeToElement(new { eventId = "e1", bank = "itau", text = "x" });

        Assert.Equal(current.GetRawText(), NotificationEnvelope.WithCurrentNames(current).GetRawText());
    }
}
