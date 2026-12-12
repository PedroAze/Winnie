namespace Finance.Domain.Assistente;

/// <summary>A transaction that may be one side of an internal transfer.</summary>
/// <param name="SignedAmount">Negative when the money left the person, positive when it arrived.</param>
public sealed record TransferCandidate(
    Guid Id, Guid AccountId, string? AccountType, DateTimeOffset Date, decimal SignedAmount, string Currency);

public sealed record TransferPair(Guid OutgoingId, Guid IncomingId);

/// <summary>
/// Finds money that left one of the person's accounts and arrived in another one of theirs:
/// a transfer between own accounts or a credit card bill payment. The rules, and the real data
/// that backs them, are in spec 019.
/// </summary>
public static class InternalTransferMatcher
{
    public static readonly TimeSpan MaxDateGap = TimeSpan.FromDays(3);

    private sealed record Link(TransferCandidate Outgoing, TransferCandidate Incoming, TimeSpan Gap);

    public static IReadOnlyList<TransferPair> FindPairs(IReadOnlyCollection<TransferCandidate> candidates)
    {
        var links = PossibleLinksClosestFirst(candidates);
        var settled = new HashSet<Guid>();
        var pairs = new List<TransferPair>();
        foreach (var link in links)
        {
            if (IsSettled(link, settled)) continue;

            // A tie is not broken by guessing, and the tied transactions do not fall back to a
            // more distant link either: falling back would pick the less likely match.
            if (!IsTied(link, links, settled))
                pairs.Add(new TransferPair(link.Outgoing.Id, link.Incoming.Id));

            settled.Add(link.Outgoing.Id);
            settled.Add(link.Incoming.Id);
        }
        return pairs;
    }

    private static List<Link> PossibleLinksClosestFirst(IReadOnlyCollection<TransferCandidate> candidates)
    {
        var incomingByAmount = candidates
            .Where(x => x.SignedAmount > 0m)
            .ToLookup(x => (x.Currency, x.SignedAmount));

        return candidates
            .Where(x => x.SignedAmount < 0m)
            .SelectMany(outgoing => incomingByAmount[(outgoing.Currency, -outgoing.SignedAmount)]
                .Select(incoming => new Link(outgoing, incoming, (incoming.Date - outgoing.Date).Duration())))
            .Where(x => x.Gap <= MaxDateGap && IsTransferOrBillPayment(x))
            .OrderBy(x => x.Gap).ThenBy(x => x.Outgoing.Id).ThenBy(x => x.Incoming.Id)
            .ToList();
    }

    private static bool IsSettled(Link link, HashSet<Guid> settled)
        => settled.Contains(link.Outgoing.Id) || settled.Contains(link.Incoming.Id);

    private static bool IsTied(Link link, List<Link> links, HashSet<Guid> settled)
        => links.Any(other => other != link
            && other.Gap == link.Gap
            && (other.Outgoing.Id == link.Outgoing.Id || other.Incoming.Id == link.Incoming.Id)
            && !IsSettled(other, settled));

    // Card to bank is usually a refund, not money the person moved, so it is left out.
    private static bool IsTransferOrBillPayment(Link link)
        => link.Outgoing.AccountId != link.Incoming.AccountId
            && link.Outgoing.AccountType == "BANK"
            && link.Incoming.AccountType is "BANK" or "CREDIT";
}
