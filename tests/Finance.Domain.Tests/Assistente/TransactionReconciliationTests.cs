using Finance.Domain.Assistente;

namespace Finance.Domain.Tests.Assistente;

public sealed class TransactionReconciliationTests
{
    private static readonly Guid Ana = Guid.NewGuid();

    [Fact]
    public void PairLinksBothSides()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        var incoming = NewTransaction(500m, "CREDIT");

        TransacaoOpenFinance.Pair(outgoing, incoming);

        Assert.Equal(incoming.Id, outgoing.ContrapartidaId);
        Assert.Equal(outgoing.Id, incoming.ContrapartidaId);
        Assert.True(outgoing.IsInternalMovement);
    }

    [Fact]
    public void RejectedPairIsNeverPairedAgain()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        var incoming = NewTransaction(500m, "CREDIT");
        TransacaoOpenFinance.Pair(outgoing, incoming);

        TransacaoOpenFinance.RejectPair(outgoing, incoming);

        Assert.Null(outgoing.ContrapartidaId);
        Assert.True(outgoing.ContrapartidaRecusada);
        Assert.True(incoming.ContrapartidaRecusada);
        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Pair(outgoing, incoming));
    }

    [Fact]
    public void UnpairedTransactionsCanBePairedAgain()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        var incoming = NewTransaction(500m, "CREDIT");
        TransacaoOpenFinance.Pair(outgoing, incoming);

        TransacaoOpenFinance.Unpair(incoming, outgoing);

        Assert.Null(outgoing.ContrapartidaId);
        Assert.False(outgoing.ContrapartidaRecusada);
        Assert.False(incoming.ContrapartidaRecusada);
        TransacaoOpenFinance.Pair(outgoing, incoming);
        Assert.Equal(incoming.Id, outgoing.ContrapartidaId);
    }

    [Fact]
    public void CannotPairWithItselfOrWithAnAlreadyPairedTransaction()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        var incoming = NewTransaction(500m, "CREDIT");

        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Pair(outgoing, outgoing));
        TransacaoOpenFinance.Pair(outgoing, incoming);
        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Pair(outgoing, NewTransaction(500m, "CREDIT")));
    }

    [Fact]
    public void UnpairAndRejectRequireTransactionsPairedWithEachOther()
    {
        var outgoing = NewTransaction(-500m, "DEBIT");
        TransacaoOpenFinance.Pair(outgoing, NewTransaction(500m, "CREDIT"));
        var stranger = NewTransaction(500m, "CREDIT");

        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Unpair(outgoing, stranger));
        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.RejectPair(outgoing, stranger));
    }

    [Fact]
    public void NeverPairsTransactionsOfDifferentPeople()
    {
        var fromAna = NewTransaction(-500m, "DEBIT");
        var fromBia = NewTransaction(500m, "CREDIT", person: Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() => TransacaoOpenFinance.Pair(fromAna, fromBia));
    }

    [Fact]
    public void RecognizedInvestmentIsAnInternalMovement()
    {
        var transaction = NewTransaction(-100m, "DEBIT");

        transaction.ApplyInvestmentRecognition(true);

        Assert.True(transaction.Investimento);
        Assert.True(transaction.IsInternalMovement);
    }

    [Fact]
    public void RejectedInvestmentIsNeverMarkedAgain()
    {
        var transaction = NewTransaction(-100m, "DEBIT");
        transaction.ApplyInvestmentRecognition(true);

        transaction.RejectInvestment();
        transaction.ApplyInvestmentRecognition(true);

        Assert.False(transaction.Investimento);
        Assert.False(transaction.IsInternalMovement);
        Assert.Throws<InvalidOperationException>(transaction.RejectInvestment);
    }

    private static TransacaoOpenFinance NewTransaction(decimal amount, string type, Guid? person = null) => new(
        Guid.NewGuid(), person ?? Ana, Guid.NewGuid(), Guid.NewGuid().ToString("N"),
        new DateTimeOffset(2026, 11, 10, 12, 0, 0, TimeSpan.Zero), "TEST", amount, "BRL", "POSTED", type,
        DateTimeOffset.UtcNow);
}
