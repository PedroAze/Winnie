using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Finance.Domain.Assistant;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Finance.Infrastructure.Assistant;

// API contract with the Android app, and the HMAC is computed over its serialized form:
// the property names change only together with the app (refactor PR 4).
public sealed record EnvelopeObservacao(Guid EventoId, Guid InstalacaoId, string Banco, string Pacote,
    string ChaveNotificacao, long PostTime, DateTimeOffset PrimeiroRecebimento, DateOnly DataLocalRecebimento,
    string Titulo, string Texto, Guid? EventoRelacionadoId = null);

public sealed record ImportResult(Guid EventId, Guid NotificationId, string Status, bool IsNew);

public sealed class ImportRejectedException(int status) : Exception("Notification import rejected.")
{
    public int Status { get; } = status;
}

public static class SourcePackages
{
    // Packages seen on the device on 2026-10-04. No financial parser is approved yet.
    public static IReadOnlyDictionary<string, string> ByBank { get; } = new Dictionary<string, string>
    {
        ["nubank"] = "com.nu.production",
        ["itau"] = "com.itau",
        ["bradesco"] = "com.bradesco",
    };
}

public sealed class NotificationImportService(
    AssistantDbContext db, ICurrentPerson person, TimeProvider clock, NotificationTextProtector protector, IConfiguration config)
{
    private const int MaxNotificationKeyLength = 512;
    private const int MaxTitleLength = 256;
    private const int MaxTextLength = 12000;
    private const int MinHmacKeyBytes = 32;

    public async Task<ImportResult> ImportAsync(EnvelopeObservacao envelope, CancellationToken ct)
    {
        EnsureComplete(envelope);
        EnsureWithinSizeLimits(envelope);
        await EnsureAuthorizedSourceAsync(envelope, ct);
        await EnsureRelatedEventExistsAsync(envelope, ct);
        var hmac = ComputeHmac(envelope);

        var existing = await FindExistingAsync(envelope, ct);
        if (existing is not null) return Redelivery(existing, hmac);

        var notification = new CapturedNotification(Guid.NewGuid(), person.Id, envelope.InstalacaoId, envelope.EventoId,
            envelope.Banco, envelope.Pacote, envelope.PrimeiroRecebimento, clock.GetUtcNow(), hmac);
        notification.AwaitReview(envelope.EventoRelacionadoId is null ? "formato_nao_homologado" : "atualizacao_possivelmente_relacionada");
        db.CapturedNotifications.Add(notification);
        db.Entry(notification).Property<string>("ProtectedText").CurrentValue =
            protector.Protect(person.Id, notification.Id, envelope.Titulo + "\n" + envelope.Texto);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (PostgresErrors.IsUniqueViolation(ex))
        {
            // The same event arrived twice at the same time: the other request won.
            db.ChangeTracker.Clear();
            return Redelivery(await FindExistingAsync(envelope, ct) ?? throw new ImportRejectedException(409), hmac);
        }
        return new(envelope.EventoId, notification.Id, notification.Status, true);
    }

    private static void EnsureComplete(EnvelopeObservacao e)
    {
        if (e.EventoId == Guid.Empty || e.InstalacaoId == Guid.Empty || e.Banco is null || e.Pacote is null
            || string.IsNullOrWhiteSpace(e.ChaveNotificacao) || e.ChaveNotificacao.Length > MaxNotificationKeyLength
            || e.PostTime < 0 || e.PrimeiroRecebimento == default
            || e.DataLocalRecebimento != DateOnly.FromDateTime(e.PrimeiroRecebimento.DateTime)
            || e.Titulo is null || e.Texto is null)
            throw new ImportRejectedException(400);
    }

    private static void EnsureWithinSizeLimits(EnvelopeObservacao e)
    {
        if (e.Titulo.Length > MaxTitleLength || e.Texto.Length > MaxTextLength) throw new ImportRejectedException(413);
    }

    private async Task EnsureAuthorizedSourceAsync(EnvelopeObservacao e, CancellationToken ct)
    {
        var installation = await db.Installations.SingleOrDefaultAsync(x => x.Id == e.InstalacaoId && x.PersonId == person.Id, ct);
        if (installation is null || !installation.Authorizes(e.Banco)
            || !SourcePackages.ByBank.TryGetValue(e.Banco, out var package) || package != e.Pacote)
            throw new ImportRejectedException(403);
    }

    private async Task EnsureRelatedEventExistsAsync(EnvelopeObservacao e, CancellationToken ct)
    {
        if (e.EventoRelacionadoId is not Guid relatedEventId) return;
        var exists = await db.CapturedNotifications.AnyAsync(
            x => x.PersonId == person.Id && x.InstallationId == e.InstalacaoId && x.EventId == relatedEventId, ct);
        if (!exists) throw new ImportRejectedException(400);
    }

    private string ComputeHmac(EnvelopeObservacao envelope)
    {
        var key = ReadHmacKey();
        try
        {
            return Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(JsonSerializer.Serialize(envelope))));
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }

    private byte[] ReadHmacKey()
    {
        var encoded = config["Assistente:Importacao:ChaveHmac"];
        if (string.IsNullOrWhiteSpace(encoded)) throw new ImportRejectedException(503);
        byte[] key;
        try { key = Convert.FromBase64String(encoded); }
        catch (FormatException) { throw new ImportRejectedException(503); }
        if (key.Length < MinHmacKeyBytes) throw new ImportRejectedException(503);
        return key;
    }

    private Task<CapturedNotification?> FindExistingAsync(EnvelopeObservacao e, CancellationToken ct) =>
        db.CapturedNotifications.SingleOrDefaultAsync(
            x => x.PersonId == person.Id && x.InstallationId == e.InstalacaoId && x.EventId == e.EventoId, ct);

    // A redelivery is accepted only if it is byte-for-byte the same envelope.
    private static ImportResult Redelivery(CapturedNotification existing, string hmac)
    {
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(existing.Hmac), Encoding.ASCII.GetBytes(hmac)))
            throw new ImportRejectedException(409);
        return new(existing.EventId, existing.Id, existing.Status, false);
    }
}
