using System.Globalization;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant.Persistence;
using Microsoft.EntityFrameworkCore;
using States = Finance.Domain.Assistant.CapturedNotification.States;

namespace Finance.Infrastructure.Assistant;

public enum ReviewFailure { NotFound, Expired, MissingVersion, InvalidVersion, Stale }

public sealed class ReviewException(ReviewFailure failure) : Exception("Review operation rejected.")
{
    public ReviewFailure Failure { get; } = failure;
}

// API contract with the Android app: the property names change only together with the app
// (refactor PR 4).
public sealed record MovimentoDto(Guid Id, string Banco, string Tipo, string Valor, string Moeda, DateOnly Data,
    string ProcedenciaData, string ModoConfirmacao, string Categoria, string? Fonte, string? Descricao, string Versao);
public sealed record PendenciaDto(Guid Id, string Banco, string Estado, string? Motivo, DateTimeOffset PrimeiroRecebimento,
    DateOnly DataLocalRecebimento, string? Texto, string Versao);

/// <summary>
/// Review of captured notifications and of the transactions confirmed from them. Every write
/// requires the version the client last read (ETag), so a concurrent edit is never overwritten.
/// </summary>
public sealed class ReviewService(AssistantDbContext db, ICurrentPerson person, TimeProvider clock, NotificationTextProtector protector)
{
    private const int PageSize = 20;
    private const int VersionLength = 8;

    public async Task<(PendenciaDto[] Items, int? NextPage)> ListPendingAsync(int page, CancellationToken ct)
    {
        var oldestStillOpen = clock.GetUtcNow() - CapturedNotification.ReviewWindow;
        // One extra row tells whether there is a next page.
        var notifications = await db.CapturedNotifications
            .Where(x => x.PersonId == person.Id && x.Status == States.Pending && x.CreatedAt > oldestStillOpen)
            .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip(checked((page - 1) * PageSize)).Take(PageSize + 1)
            .ToListAsync(ct);
        var items = notifications.Take(PageSize).Select(x => ToPendingDto(x, includeText: false)).ToArray();
        return (items, notifications.Count > PageSize ? page + 1 : null);
    }

    public async Task<PendenciaDto> GetPendingAsync(Guid id, CancellationToken ct)
        => ToPendingDto(await LoadPendingAsync(id, ct), includeText: true);

    public async Task<MovimentoDto> GetTransactionAsync(Guid id, CancellationToken ct)
        => ToTransactionDto(await LoadTransactionAsync(id, ct));

    public async Task<MovimentoDto> ConfirmAsync(Guid id, PersonalTransactionData data, string? version, CancellationToken ct)
    {
        var notification = await LoadPendingAsync(id, ct);
        EnsureCurrentVersion(version, VersionOf(notification));
        var transaction = notification.Confirm(data, clock.GetUtcNow());
        var record = PersonalTransactionRecord.From(transaction);
        db.PersonalTransactions.Add(record);
        DiscardText(notification);
        await SaveAsync(ct);
        return ToTransactionDto(record);
    }

    public async Task<MovimentoDto> CorrectAsync(Guid id, PersonalTransactionData data, string? version, CancellationToken ct)
    {
        var record = await LoadTransactionAsync(id, ct);
        EnsureCurrentVersion(version, record.Version);
        var transaction = record.ToDomain();
        transaction.Correct(data);
        record.Apply(transaction);
        // A valid correction creates a new version even when no field changed.
        db.Entry(record).Property(x => x.Date).IsModified = true;
        await SaveAsync(ct);
        return ToTransactionDto(record);
    }

    public async Task DiscardAsync(Guid id, string? version, CancellationToken ct)
    {
        var notification = await LoadPendingAsync(id, ct);
        EnsureCurrentVersion(version, VersionOf(notification));
        notification.Discard();
        DiscardText(notification);
        await SaveAsync(ct);
    }

    public async Task DeleteAsync(Guid id, string? version, CancellationToken ct)
    {
        var record = await LoadTransactionAsync(id, ct);
        EnsureCurrentVersion(version, record.Version);
        var notification = await db.CapturedNotifications.SingleAsync(x => x.Id == record.NotificationId && x.PersonId == person.Id, ct);
        notification.DeleteTransaction();
        DiscardText(notification);
        db.PersonalTransactions.Remove(record);
        await SaveAsync(ct);
    }

    private async Task<CapturedNotification> LoadPendingAsync(Guid id, CancellationToken ct)
    {
        var notification = await db.CapturedNotifications.SingleOrDefaultAsync(x => x.Id == id && x.PersonId == person.Id, ct)
            ?? throw new ReviewException(ReviewFailure.NotFound);
        if (notification.Expire(clock.GetUtcNow()))
        {
            DiscardText(notification);
            await SaveAsync(ct);
        }
        if (notification.Status == States.Expired) throw new ReviewException(ReviewFailure.Expired);
        if (notification.Status != States.Pending) throw new ReviewException(ReviewFailure.NotFound);
        return notification;
    }

    private async Task<PersonalTransactionRecord> LoadTransactionAsync(Guid id, CancellationToken ct) =>
        await db.PersonalTransactions.SingleOrDefaultAsync(x => x.Id == id && x.PersonId == person.Id, ct)
            ?? throw new ReviewException(ReviewFailure.NotFound);

    // Once the review is over, the notification text is no longer needed and is not kept.
    private void DiscardText(CapturedNotification notification)
        => db.Entry(notification).Property<string?>("ProtectedText").CurrentValue = null;

    private byte[] VersionOf(CapturedNotification notification)
        => db.Entry(notification).Property<byte[]>("Version").CurrentValue!;

    private PendenciaDto ToPendingDto(CapturedNotification notification, bool includeText)
    {
        var protectedText = db.Entry(notification).Property<string?>("ProtectedText").CurrentValue;
        var text = includeText && protectedText is not null
            ? protector.Unprotect(notification.PersonId, notification.Id, protectedText)
            : null;
        return new(notification.Id, notification.Bank, notification.Status, notification.Reason,
            notification.FirstReceivedAt, notification.LocalReceivedDate, text, Convert.ToBase64String(VersionOf(notification)));
    }

    private static MovimentoDto ToTransactionDto(PersonalTransactionRecord record)
    {
        var t = record.ToDomain();
        return new(t.Id, t.Bank, t.Type, t.Amount.ToString("F2", CultureInfo.InvariantCulture), t.Currency, t.Date,
            t.DateSource, t.Confirmation, t.Category, t.Source, t.Description, Convert.ToBase64String(record.Version));
    }

    // The version arrives as an ETag: a quoted base64 of the 8-byte row version.
    private static void EnsureCurrentVersion(string? etag, byte[] current)
    {
        if (string.IsNullOrWhiteSpace(etag)) throw new ReviewException(ReviewFailure.MissingVersion);
        if (etag.Length < 3 || etag[0] != '"' || etag[^1] != '"') throw new ReviewException(ReviewFailure.InvalidVersion);
        byte[] informed;
        try { informed = Convert.FromBase64String(etag[1..^1]); }
        catch (FormatException) { throw new ReviewException(ReviewFailure.InvalidVersion); }
        if (informed.Length != VersionLength) throw new ReviewException(ReviewFailure.InvalidVersion);
        if (!informed.SequenceEqual(current)) throw new ReviewException(ReviewFailure.Stale);
    }

    private async Task SaveAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { throw new ReviewException(ReviewFailure.Stale); }
        catch (DbUpdateException ex) when (PostgresErrors.IsUniqueViolation(ex))
        {
            throw new ReviewException(ReviewFailure.Stale);
        }
    }
}
