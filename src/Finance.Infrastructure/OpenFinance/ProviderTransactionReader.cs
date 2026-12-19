using System.Runtime.CompilerServices;

namespace Finance.Infrastructure.OpenFinance;

public static class ProviderTransactionReader
{
    // A sync either reads the whole history or fails: hitting the limit is never a partial success.
    private const int MaxPages = 1000;

    public static async IAsyncEnumerable<ProviderTransaction> ReadAllAsync(
        IOpenFinanceProvider provider, string accountId,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? cursor = null;
        var seenCursors = new HashSet<string>(StringComparer.Ordinal);
        for (var page = 0; page < MaxPages; page++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var response = await provider.ListTransactionsAsync(accountId, cursor, cancellationToken);
            foreach (var transaction in response.Items)
                yield return transaction;
            cursor = response.NextCursor;
            if (string.IsNullOrWhiteSpace(cursor)) yield break;
            if (!seenCursors.Add(cursor))
                throw new OpenFinanceProviderException("The provider repeated a transaction cursor.");
        }
        throw new OpenFinanceProviderException("The history exceeded the page limit of one sync.");
    }
}
