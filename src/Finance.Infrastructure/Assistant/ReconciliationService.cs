using Finance.Domain.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Assistant;

public sealed record ReconciliationResult(int PairsFormed, int PairsUndone);

/// <summary>
/// Runs the <see cref="InternalTransferMatcher"/> over the current person's transactions and
/// stores the pairs. The rules live in the domain; this class only loads and saves.
/// </summary>
public sealed class ReconciliationService(AssistantDbContext db, ICurrentPerson person)
{
    // Pluggy account type. On cards, the same words do not mean an investment.
    private const string BankAccountType = "BANK";

    /// <summary>
    /// Recomputes every pair of the person, including the ones already paired, so the result
    /// depends only on the set of transactions and not on the order the accounts were synced:
    /// an old pair that becomes tied with a new transaction is undone. Pairs rejected by the
    /// person and discarded transactions are left out, and investment movements are recognized
    /// first so they never compete for a pair.
    /// </summary>
    public async Task<ReconciliationResult> ReconcileAsync(CancellationToken ct)
    {
        var investments = await RecognizeInvestmentsAsync(ct);
        var candidates = (await LoadCandidatesAsync(ct))
            .Where(x => !investments.Contains(x.Id))
            .ToList();

        var expectedPairs = InternalTransferMatcher.FindPairs(candidates).ToHashSet();
        var paired = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == person.Id && x.CounterpartId != null)
            .ToDictionaryAsync(x => x.Id, ct);
        ForgetBrokenPairs(paired);
        var currentPairs = paired.Values
            .Where(x => x.SignedAmount < 0m)
            .Select(x => new TransferPair(x.Id, x.CounterpartId!.Value))
            .ToHashSet();

        var pairsToUndo = currentPairs.Except(expectedPairs).ToList();
        var pairsToForm = expectedPairs.Except(currentPairs).ToList();

        // Undo before forming: a transaction may switch pairs in the same round.
        foreach (var pair in pairsToUndo)
            OpenFinanceTransaction.Unpair(paired[pair.OutgoingId], paired[pair.IncomingId]);

        var idsToPair = pairsToForm.SelectMany(pair => new[] { pair.OutgoingId, pair.IncomingId }).ToList();
        var unpaired = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == person.Id && idsToPair.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, ct);
        foreach (var pair in pairsToForm)
            OpenFinanceTransaction.Pair(unpaired[pair.OutgoingId], unpaired[pair.IncomingId]);

        await db.SaveChangesAsync(ct);
        return new(pairsToForm.Count, pairsToUndo.Count);
    }

    /// <summary>
    /// The person says the movement is not internal: rejects the pair (both ends) or the
    /// investment recognition, permanently. False when the transaction does not exist for the
    /// current person or is not an internal movement.
    /// </summary>
    public async Task<bool> RejectInternalMovementAsync(Guid transactionId, CancellationToken ct)
    {
        var transaction = await db.OpenFinanceTransactions
            .SingleOrDefaultAsync(x => x.Id == transactionId && x.PersonId == person.Id, ct);
        if (transaction is null) return false;

        if (transaction.CounterpartId is { } counterpartId)
        {
            var counterpart = await db.OpenFinanceTransactions
                .SingleAsync(x => x.Id == counterpartId && x.PersonId == person.Id, ct);
            OpenFinanceTransaction.RejectPair(transaction, counterpart);
        }
        else if (transaction.IsInvestment)
            transaction.RejectInvestment();
        else
            return false;

        await db.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>
    /// A pair whose other side no longer exists, or no longer points back, cannot be undone or
    /// kept: it is cleared (saved with the rest of the round) and the transaction competes again.
    /// </summary>
    private static void ForgetBrokenPairs(Dictionary<Guid, OpenFinanceTransaction> paired)
    {
        var broken = paired.Values
            .Where(x => !paired.TryGetValue(x.CounterpartId!.Value, out var other) || other.CounterpartId != x.Id)
            .ToList();
        foreach (var transaction in broken)
        {
            transaction.ForgetBrokenPair();
            paired.Remove(transaction.Id);
        }
    }

    private Task<List<TransferCandidate>> LoadCandidatesAsync(CancellationToken ct) => (
        from transaction in db.OpenFinanceTransactions
        join account in db.OpenFinanceAccounts on transaction.AccountId equals account.Id
        where transaction.PersonId == person.Id && account.PersonId == person.Id
            && !transaction.CounterpartRejected && transaction.Review != ReviewStates.Discarded
        select new TransferCandidate(
            transaction.Id, transaction.AccountId, account.Type, transaction.Date, transaction.SignedAmount, transaction.Currency))
        .ToListAsync(ct);

    /// <summary>
    /// Marks deposits and redemptions on bank accounts and returns the ids that ended up
    /// marked. Saved together with the pairs.
    /// </summary>
    private async Task<HashSet<Guid>> RecognizeInvestmentsAsync(CancellationToken ct)
    {
        var bankAccounts = (await db.OpenFinanceAccounts
            .Where(x => x.PersonId == person.Id && x.Type == BankAccountType)
            .Select(x => x.Id)
            .ToListAsync(ct)).ToHashSet();
        // Also loads transactions marked earlier, so a mark that no longer applies is removed.
        var transactions = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == person.Id && (bankAccounts.Contains(x.AccountId) || x.IsInvestment))
            .ToListAsync(ct);

        var investments = new HashSet<Guid>();
        foreach (var transaction in transactions)
        {
            var isOnBankAccount = bankAccounts.Contains(transaction.AccountId);
            transaction.ApplyInvestmentRecognition(
                isOnBankAccount && InvestmentDescription.DescribesInvestmentMovement(transaction.Description));
            if (transaction.IsInvestment) investments.Add(transaction.Id);
        }
        return investments;
    }
}
