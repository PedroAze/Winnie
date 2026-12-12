using System.Runtime.CompilerServices;

namespace Finance.Infrastructure.Pluggy;

public static class PluggyTransactionReader
{
    // A sync either reads the whole history or fails: hitting the limit is never a partial success.
    private const int MaxPages = 1000;

    public static async IAsyncEnumerable<PluggyTransaction> ReadAllAsync(
        IPluggyClient pluggy, string accountId,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? cursor = null;
        var seenCursors = new HashSet<string>(StringComparer.Ordinal);
        for (var page = 0; page < MaxPages; page++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var response = await pluggy.ListTransactionsAsync(accountId, cursor, cancellationToken);
            foreach (var transaction in response.Results)
                yield return transaction;
            cursor = response.NextCursor;
            if (string.IsNullOrWhiteSpace(cursor)) yield break;
            if (!seenCursors.Add(cursor))
                throw new PluggyDependencyException("The provider repeated a transaction cursor.");
        }
        throw new PluggyDependencyException("The history exceeded the page limit of one sync.");
    }
}
