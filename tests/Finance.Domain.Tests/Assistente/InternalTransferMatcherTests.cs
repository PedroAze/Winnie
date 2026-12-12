using Finance.Domain.Assistente;

namespace Finance.Domain.Tests.Assistente;

public sealed class InternalTransferMatcherTests
{
    private static readonly DateTimeOffset Day = new(2026, 11, 10, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid AccountA = Guid.NewGuid();
    private static readonly Guid AccountB = Guid.NewGuid();
    private static readonly Guid Card = Guid.NewGuid();
    private static readonly Guid OtherCard = Guid.NewGuid();

    [Fact]
    public void TransferBetweenOwnAccountsBecomesAPair()
    {
        var outgoing = Candidate(AccountA, "BANK", -500m);
        var incoming = Candidate(AccountB, "BANK", 500m, hours: 2);

        var pair = Assert.Single(InternalTransferMatcher.FindPairs([outgoing, incoming]));

        Assert.Equal((outgoing.Id, incoming.Id), (pair.OutgoingId, pair.IncomingId));
    }

    [Fact]
    public void CardBillPaymentBecomesAPair()
    {
        var paidFromBank = Candidate(AccountA, "BANK", -1234.56m);
        var recebidoNoCard = Candidate(Card, "CREDIT", 1234.56m, hours: 30);

        Assert.Single(InternalTransferMatcher.FindPairs([paidFromBank, recebidoNoCard]));
    }

    [Theory]
    [InlineData(72, true)]    // 3 days: TED or bill payment clearing
    [InlineData(73, false)]
    public void DateGapIsLimitedToThreeDays(int hours, bool paired)
    {
        var pairs = InternalTransferMatcher.FindPairs(
            [Candidate(AccountA, "BANK", -500m), Candidate(AccountB, "BANK", 500m, hours: hours)]);

        Assert.Equal(paired, pairs.Count == 1);
    }

    [Fact]
    public void IncomingBeforeOutgoingAlsoPairs()
        => Assert.Single(InternalTransferMatcher.FindPairs(
            [Candidate(AccountA, "BANK", -500m), Candidate(AccountB, "BANK", 500m, hours: -20)]));

    public static TheoryData<string, TransferCandidate, TransferCandidate> NotInternalTransfers => new()
    {
        { "same account", Candidate(AccountA, "BANK", -500m), Candidate(AccountA, "BANK", 500m) },
        { "one cent apart", Candidate(AccountA, "BANK", -500m), Candidate(AccountB, "BANK", 499.99m) },
        { "different currency", Candidate(AccountA, "BANK", -500m), Candidate(AccountB, "BANK", 500m, currency: "USD") },
        { "same direction", Candidate(AccountA, "BANK", -500m), Candidate(AccountB, "BANK", -500m) },
        { "card to bank (refund)", Candidate(Card, "CREDIT", -500m), Candidate(AccountA, "BANK", 500m) },
        { "card to card", Candidate(Card, "CREDIT", -500m), Candidate(OtherCard, "CREDIT", 500m) },
        { "unknown account type", Candidate(AccountA, null, -500m), Candidate(AccountB, "BANK", 500m) },
    };

    [Theory]
    [MemberData(nameof(NotInternalTransfers))]
    public void DoesNotPairWhenAnyRuleFails(string scenario, TransferCandidate outgoing, TransferCandidate incoming)
    {
        _ = scenario;
        Assert.Empty(InternalTransferMatcher.FindPairs([outgoing, incoming]));
    }

    [Fact]
    public void ClosestCandidateInTimeWins()
    {
        var outgoing = Candidate(AccountA, "BANK", -500m);
        var far = Candidate(AccountB, "BANK", 500m, hours: 48);
        var near = Candidate(Card, "CREDIT", 500m, hours: 5);

        var pair = Assert.Single(InternalTransferMatcher.FindPairs([outgoing, far, near]));

        Assert.Equal(near.Id, pair.IncomingId);
    }

    // Two equally likely incoming transactions: picking one would be a guess, so neither is paired.
    [Fact]
    public void TieInDateGapLeavesBothUnpaired()
    {
        var outgoing = Candidate(AccountA, "BANK", -500m);

        var pairs = InternalTransferMatcher.FindPairs(
            [outgoing, Candidate(AccountB, "BANK", 500m, hours: 6), Candidate(Card, "CREDIT", 500m, hours: 6)]);

        Assert.Empty(pairs);
    }

    [Fact]
    public void TieDoesNotFallBackToAMoreDistantCandidate()
    {
        var outgoing = Candidate(AccountA, "BANK", -500m);

        var pairs = InternalTransferMatcher.FindPairs(
        [
            outgoing,
            Candidate(AccountB, "BANK", 500m, hours: 6), Candidate(Card, "CREDIT", 500m, hours: -6),
            Candidate(OtherCard, "CREDIT", 500m, hours: 40),
        ]);

        Assert.Empty(pairs);
    }

    [Fact]
    public void EachTransactionJoinsOnlyOnePair()
    {
        var outgoing1 = Candidate(AccountA, "BANK", -200m);
        var incoming1 = Candidate(AccountB, "BANK", 200m, hours: 1);
        var outgoing2 = Candidate(AccountA, "BANK", -200m, hours: 24);
        var incoming2 = Candidate(AccountB, "BANK", 200m, hours: 25);

        var pairs = InternalTransferMatcher.FindPairs([outgoing1, incoming1, outgoing2, incoming2])
            .Select(x => (x.OutgoingId, x.IncomingId)).ToHashSet();

        Assert.Equal(new HashSet<(Guid, Guid)> { (outgoing1.Id, incoming1.Id), (outgoing2.Id, incoming2.Id) }, pairs);
    }

    [Fact]
    public void NoCandidatesMeansNoPairs()
        => Assert.Empty(InternalTransferMatcher.FindPairs([Candidate(AccountA, "BANK", -10m)]));

    private static TransferCandidate Candidate(Guid account, string? accountType, decimal signedAmount,
        int hours = 0, string currency = "BRL")
        => new(Guid.NewGuid(), account, accountType, Day.AddHours(hours), signedAmount, currency);
}
