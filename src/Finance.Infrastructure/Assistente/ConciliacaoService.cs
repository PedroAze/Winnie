using Finance.Domain.Assistente;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Assistente;

/// <summary>
/// Aplica o <see cref="ConciliadorMovimentacoesInternas"/> às transações da pessoa atual
/// e grava os pares. As regras ficam no domínio; aqui só se busca e se salva.
/// </summary>
public sealed class ConciliacaoService(AssistenteDbContext db, IPessoaAtual pessoa)
{
    /// <summary>Pareia as transações ainda livres. Devolve quantos pares novos foram gravados.</summary>
    public async Task<int> ConciliarAsync(CancellationToken ct)
    {
        var candidatos = await (
            from transacao in db.TransacoesOpenFinance
            join conta in db.ContasOpenFinance on transacao.ContaId equals conta.Id
            where transacao.PessoaId == pessoa.Id && conta.PessoaId == pessoa.Id
                && transacao.ContrapartidaId == null && !transacao.ContrapartidaRecusada
                && transacao.Revisao != "descartada"
            select new CandidatoConciliacao(
                transacao.Id, transacao.ContaId, conta.Tipo, transacao.Data, transacao.ValorEfetivo, transacao.Moeda))
            .ToListAsync(ct);

        var pares = ConciliadorMovimentacoesInternas.Encontrar(candidatos);
        if (pares.Count == 0) return 0;

        var ids = pares.SelectMany(par => new[] { par.SaidaId, par.EntradaId }).ToList();
        var transacoes = await db.TransacoesOpenFinance
            .Where(x => x.PessoaId == pessoa.Id && ids.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, ct);
        foreach (var par in pares)
            TransacaoOpenFinance.Parear(transacoes[par.SaidaId], transacoes[par.EntradaId]);
        await db.SaveChangesAsync(ct);
        return pares.Count;
    }

    /// <summary>
    /// Desfaz o par da transação, de forma permanente. Falso quando ela não existe
    /// para a pessoa atual ou não está pareada.
    /// </summary>
    public async Task<bool> DesfazerAsync(Guid transacaoId, CancellationToken ct)
    {
        var transacao = await db.TransacoesOpenFinance
            .SingleOrDefaultAsync(x => x.Id == transacaoId && x.PessoaId == pessoa.Id, ct);
        if (transacao?.ContrapartidaId is not { } contrapartidaId) return false;

        var contrapartida = await db.TransacoesOpenFinance
            .SingleAsync(x => x.Id == contrapartidaId && x.PessoaId == pessoa.Id, ct);
        TransacaoOpenFinance.Desfazer(transacao, contrapartida);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
