using Finance.Domain.Assistant;

namespace Finance.Domain.Tests.Assistant;

public sealed class TransactionReconciliationTests
{
    private static readonly Guid Ana = Guid.NewGuid();

    [Fact]
    public void PairLinksBothSides()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        var incoming = NewTransaction(500m, "CREDIT");

        OpenFinanceTransaction.Pair(outgoing, incoming);

        Assert.Equal(incoming.Id, outgoing.CounterpartId);
        Assert.Equal(outgoing.Id, incoming.CounterpartId);
        Assert.True(outgoing.IsInternalMovement);
    }

    [Fact]
    public void RejectedPairIsNeverPairedAgain()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        var incoming = NewTransaction(500m, "CREDIT");
        OpenFinanceTransaction.Pair(outgoing, incoming);

        OpenFinanceTransaction.RejectPair(outgoing, incoming);

        Assert.Null(outgoing.CounterpartId);
        Assert.True(outgoing.CounterpartRejected);
        Assert.True(incoming.CounterpartRejected);
        Assert.Throws<InvalidOperationException>(() => OpenFinanceTransaction.Pair(outgoing, incoming));
    }

    [Fact]
    public void UnpairedTransactionsCanBePairedAgain()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        var incoming = NewTransaction(500m, "CREDIT");
        OpenFinanceTransaction.Pair(outgoing, incoming);

        OpenFinanceTransaction.Unpair(incoming, outgoing);

        Assert.Null(outgoing.CounterpartId);
        Assert.False(outgoing.CounterpartRejected);
        Assert.False(incoming.CounterpartRejected);
        OpenFinanceTransaction.Pair(outgoing, incoming);
        Assert.Equal(incoming.Id, outgoing.CounterpartId);
    }

    [Fact]
    public void CannotPairWithItselfOrWithAnAlreadyPairedTransaction()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        var incoming = NewTransaction(500m, "CREDIT");

        Assert.Throws<InvalidOperationException>(() => OpenFinanceTransaction.Pair(outgoing, outgoing));
        OpenFinanceTransaction.Pair(outgoing, incoming);
        Assert.Throws<InvalidOperationException>(() => OpenFinanceTransaction.Pair(outgoing, NewTransaction(500m, "CREDIT")));
    }

    [Fact]
    public void ABrokenPairIsForgottenAndTheTransactionCanPairAgain()
    {
        var outgoing = NewTransaction(-100m, "DEBIT");
        var gone = NewTransaction(100m, "CREDIT");
        var replacement = NewTransaction(100m, "CREDIT");
        OpenFinanceTransaction.Pair(outgoing, gone);

        outgoing.ForgetBrokenPair();

        Assert.Null(outgoing.CounterpartId);
        Assert.False(outgoing.IsInternalMovement);
        Assert.False(outgoing.CounterpartRejected);
        OpenFinanceTransaction.Pair(outgoing, replacement);
        Assert.Equal(replacement.Id, outgoing.CounterpartId);
    }

    [Fact]
    public void UnpairAndRejectRequireTransactionsPairedWithEachOther()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        OpenFinanceTransaction.Pair(outgoing, NewTransaction(500m, "CREDIT"));
        var stranger = NewTransaction(500m, "CREDIT");

        Assert.Throws<InvalidOperationException>(() => OpenFinanceTransaction.Unpair(outgoing, stranger));
        Assert.Throws<InvalidOperationException>(() => OpenFinanceTransaction.RejectPair(outgoing, stranger));
    }

    [Fact]
    public void NeverPairsTransactionsOfDifferentPeople()
    {
        var fromAna = NewTransaction(-500m, "DEBIT");
        var fromBia = NewTransaction(500m, "CREDIT", person: Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() => OpenFinanceTransaction.Pair(fromAna, fromBia));
    }

    [Fact]
    public void RecognizedInvestmentIsAnInternalMovement()
    {
        var transaction = NewTransaction(-100m, "DEBIT");

        transaction.ApplyInvestmentRecognition(true);

        Assert.True(transaction.IsInvestment);
        Assert.True(transaction.IsInternalMovement);
    }

    [Fact]
    public void RejectedInvestmentIsNeverMarkedAgain()
    {
        var transaction = NewTransaction(-100m, "DEBIT");
        transaction.ApplyInvestmentRecognition(true);

        transaction.RejectInvestment();
        transaction.ApplyInvestmentRecognition(true);

        Assert.False(transaction.IsInvestment);
        Assert.False(transaction.IsInternalMovement);
        Assert.Throws<InvalidOperationException>(transaction.RejectInvestment);
    }

    private static OpenFinanceTransaction NewTransaction(decimal amount, string type, Guid? person = null) => new(
        Guid.NewGuid(), person ?? Ana, Guid.NewGuid(), Guid.NewGuid().ToString("N"),
        new DateTimeOffset(2026, 11, 10, 12, 0, 0, TimeSpan.Zero), "TEST", amount, "BRL", "POSTED", type,
        DateTimeOffset.UtcNow);
}
