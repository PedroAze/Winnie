using System.Runtime.CompilerServices;

namespace Finance.Infrastructure.Pluggy;

public static class LeitorTransacoesPluggy
{
    public static async IAsyncEnumerable<PluggyTransaction> LerTodasAsync(
        IPluggyClient pluggy, string accountId,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? cursor = null;
        var visitados = new HashSet<string>(StringComparer.Ordinal);
        // Limite defensivo: nunca devolver sucesso parcial quando for atingido.
        for (var pagina = 0; pagina < 1000; pagina++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var resposta = await pluggy.ListTransactionsAsync(accountId, cursor, cancellationToken);
            foreach (var transacao in resposta.Results)
                yield return transacao;
            cursor = resposta.NextCursor;
            if (string.IsNullOrWhiteSpace(cursor)) yield break;
            if (!visitados.Add(cursor))
                throw new PluggyDependencyException("O provedor repetiu o cursor de transações.");
        }
        throw new PluggyDependencyException("O histórico excedeu o limite de páginas de uma sincronização.");
    }
}
