namespace Finance.Domain.Assistente;

/// <summary>Uma transação candidata, já com o valor no sentido da pessoa (negativo = saiu).</summary>
public sealed record CandidatoConciliacao(
    Guid Id, Guid ContaId, string? TipoConta, DateTimeOffset Data, decimal ValorEfetivo, string Moeda);

public sealed record ParConciliado(Guid SaidaId, Guid EntradaId);

/// <summary>
/// Encontra movimentações internas: dinheiro que saiu de uma conta da pessoa e entrou em outra
/// dela (transferência entre contas próprias ou pagamento da fatura do cartão). Regras e a
/// evidência que as sustenta estão na spec 019.
/// </summary>
public static class ConciliadorMovimentacoesInternas
{
    public static readonly TimeSpan JanelaMaxima = TimeSpan.FromDays(3);

    private sealed record Ligacao(CandidatoConciliacao Saida, CandidatoConciliacao Entrada, TimeSpan Distancia);

    public static IReadOnlyList<ParConciliado> Encontrar(IReadOnlyCollection<CandidatoConciliacao> candidatos)
    {
        var entradasPorValor = candidatos.Where(x => x.ValorEfetivo > 0m)
            .ToLookup(x => (x.Moeda, x.ValorEfetivo));
        var ligacoes = candidatos.Where(x => x.ValorEfetivo < 0m)
            .SelectMany(saida => entradasPorValor[(saida.Moeda, -saida.ValorEfetivo)]
                .Select(entrada => new Ligacao(saida, entrada, (entrada.Data - saida.Data).Duration())))
            .Where(x => x.Distancia <= JanelaMaxima && CombinacaoAceita(x.Saida, x.Entrada))
            .OrderBy(x => x.Distancia).ThenBy(x => x.Saida.Id).ThenBy(x => x.Entrada.Id)
            .ToList();

        // Percorre da ligação mais próxima para a mais distante. Um empate na distância
        // tira as transações envolvidas do jogo: escolher uma delas seria chute, e deixar
        // para a próxima ligação (mais distante) seria pior ainda.
        var resolvidas = new HashSet<Guid>();
        var pares = new List<ParConciliado>();
        foreach (var ligacao in ligacoes)
        {
            if (resolvidas.Contains(ligacao.Saida.Id) || resolvidas.Contains(ligacao.Entrada.Id)) continue;

            var empatada = ligacoes.Any(outra => outra != ligacao && outra.Distancia == ligacao.Distancia
                && (outra.Saida.Id == ligacao.Saida.Id || outra.Entrada.Id == ligacao.Entrada.Id)
                && !resolvidas.Contains(outra.Saida.Id) && !resolvidas.Contains(outra.Entrada.Id));
            if (!empatada) pares.Add(new ParConciliado(ligacao.Saida.Id, ligacao.Entrada.Id));

            resolvidas.Add(ligacao.Saida.Id);
            resolvidas.Add(ligacao.Entrada.Id);
        }
        return pares;
    }

    // Saída de conta corrente para outra conta (transferência) ou para o cartão (fatura).
    // Cartão para banco costuma ser estorno, e não entra.
    private static bool CombinacaoAceita(CandidatoConciliacao saida, CandidatoConciliacao entrada)
        => saida.ContaId != entrada.ContaId
            && saida.TipoConta == "BANK"
            && entrada.TipoConta is "BANK" or "CREDIT";
}
