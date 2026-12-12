using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Finance.Domain.Assistant;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Finance.Infrastructure.Assistant;

// API contract with the Android app: the property names are the JSON fields (camelCase).
public sealed record NotificationEnvelope(Guid EventId, Guid InstallationId, string Bank, string Package,
    string NotificationKey, long PostTime, DateTimeOffset FirstReceivedAt, DateOnly LocalReceivedDate,
    string Title, string Text, Guid? RelatedEventId = null)
{
    /// <summary>
    /// What the HMAC is computed over: the values in a fixed order, without property names, so
    /// renaming a property never changes the HMAC of an envelope already stored.
    /// </summary>
    public string CanonicalForm() => JsonSerializer.Serialize(new object?[]
    {
        EventId, InstallationId, Bank, Package, NotificationKey, PostTime,
        FirstReceivedAt, LocalReceivedDate, Title, Text, RelatedEventId,
    });
}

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
    // Why the notification waits for the person: stored, and shown by the app.
    private const string UnsupportedFormatReason = "unsupported_format";
    private const string PossiblyRelatedUpdateReason = "possibly_related_update";

    public async Task<ImportResult> ImportAsync(NotificationEnvelope envelope, CancellationToken ct)
    {
        EnsureComplete(envelope);
        EnsureWithinSizeLimits(envelope);
        await EnsureAuthorizedSourceAsync(envelope, ct);
        await EnsureRelatedEventExistsAsync(envelope, ct);
        var hmac = ComputeHmac(envelope);

        var existing = await FindExistingAsync(envelope, ct);
        if (existing is not null) return Redelivery(existing, hmac);

        var notification = new CapturedNotification(Guid.NewGuid(), person.Id, envelope.InstallationId, envelope.EventId,
            envelope.Bank, envelope.Package, envelope.FirstReceivedAt, clock.GetUtcNow(), hmac);
        notification.AwaitReview(envelope.RelatedEventId is null ? UnsupportedFormatReason : PossiblyRelatedUpdateReason);
        db.CapturedNotifications.Add(notification);
        db.Entry(notification).Property<string>("ProtectedText").CurrentValue =
            protector.Protect(person.Id, notification.Id, envelope.Title + "\n" + envelope.Text);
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
        return new(envelope.EventId, notification.Id, notification.Status, true);
    }

    private static void EnsureComplete(NotificationEnvelope e)
    {
        if (e.EventId == Guid.Empty || e.InstallationId == Guid.Empty || e.Bank is null || e.Package is null
            || string.IsNullOrWhiteSpace(e.NotificationKey) || e.NotificationKey.Length > MaxNotificationKeyLength
            || e.PostTime < 0 || e.FirstReceivedAt == default
            || e.LocalReceivedDate != DateOnly.FromDateTime(e.FirstReceivedAt.DateTime)
            || e.Title is null || e.Text is null)
            throw new ImportRejectedException(400);
    }

    private static void EnsureWithinSizeLimits(NotificationEnvelope e)
    {
        if (e.Title.Length > MaxTitleLength || e.Text.Length > MaxTextLength) throw new ImportRejectedException(413);
    }

    private async Task EnsureAuthorizedSourceAsync(NotificationEnvelope e, CancellationToken ct)
    {
        var installation = await db.Installations.SingleOrDefaultAsync(x => x.Id == e.InstallationId && x.PersonId == person.Id, ct);
        if (installation is null || !installation.Authorizes(e.Bank)
            || !SourcePackages.ByBank.TryGetValue(e.Bank, out var package) || package != e.Package)
            throw new ImportRejectedException(403);
    }

    private async Task EnsureRelatedEventExistsAsync(NotificationEnvelope e, CancellationToken ct)
    {
        if (e.RelatedEventId is not Guid relatedEventId) return;
        var exists = await db.CapturedNotifications.AnyAsync(
            x => x.PersonId == person.Id && x.InstallationId == e.InstallationId && x.EventId == relatedEventId, ct);
        if (!exists) throw new ImportRejectedException(400);
    }

    private string ComputeHmac(NotificationEnvelope envelope)
    {
        var key = ReadHmacKey();
        try
        {
            return Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(envelope.CanonicalForm())));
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

    private Task<CapturedNotification?> FindExistingAsync(NotificationEnvelope e, CancellationToken ct) =>
        db.CapturedNotifications.SingleOrDefaultAsync(
            x => x.PersonId == person.Id && x.InstallationId == e.InstallationId && x.EventId == e.EventId, ct);

    // A redelivery is accepted only if it is byte-for-byte the same envelope.
    private static ImportResult Redelivery(CapturedNotification existing, string hmac)
    {
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(existing.Hmac), Encoding.ASCII.GetBytes(hmac)))
            throw new ImportRejectedException(409);
        return new(existing.EventId, existing.Id, existing.Status, false);
    }
}
