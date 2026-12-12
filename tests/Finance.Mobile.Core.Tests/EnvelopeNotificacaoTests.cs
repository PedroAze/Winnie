using System.Text.Json;
using Finance.Mobile.Core.Captura;

namespace Finance.Mobile.Core.Tests;

public class EnvelopeNotificacaoTests
{
    [Fact]
    public void Envelope_antigo_da_fila_ganha_os_nomes_atuais_sem_mudar_valores()
    {
        var antigo = JsonSerializer.SerializeToElement(new
        {
            eventoId = "e1", instalacaoId = "i1", banco = "nubank", pacote = "com.nu.production", chaveNotificacao = "k",
            postTime = 7L, primeiroRecebimento = "2026-10-04T09:00:00-03:00", dataLocalRecebimento = "2026-10-04",
            titulo = "Título", texto = "Compra de R$ 1,00", eventoRelacionadoId = (string?)null,
        });

        var atual = EnvelopeNotificacao.ComNomesAtuais(antigo);

        Assert.Equal(
            ["eventId", "installationId", "bank", "package", "notificationKey", "postTime", "firstReceivedAt",
             "localReceivedDate", "title", "text", "relatedEventId"],
            atual.EnumerateObject().Select(x => x.Name));
        Assert.Equal("Compra de R$ 1,00", atual.GetProperty("text").GetString());
        Assert.Equal(7L, atual.GetProperty("postTime").GetInt64());
        Assert.Equal(JsonValueKind.Null, atual.GetProperty("relatedEventId").ValueKind);
    }

    [Fact]
    public void Envelope_ja_atual_fica_igual()
    {
        var atual = JsonSerializer.SerializeToElement(new { eventId = "e1", bank = "itau", text = "x" });

        Assert.Equal(atual.GetRawText(), EnvelopeNotificacao.ComNomesAtuais(atual).GetRawText());
    }
}
