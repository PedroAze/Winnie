using Finance.Domain.Assistente;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Assistente;

/// <summary>Quantos pares a rodada criou e quantos pares automáticos antigos ela separou.</summary>
public sealed record ResultadoConciliacao(int Formados, int Desfeitos);

/// <summary>
/// Aplica o <see cref="ConciliadorMovimentacoesInternas"/> às transações da pessoa atual
/// e grava os pares. As regras ficam no domínio; aqui só se busca e se salva.
/// </summary>
public sealed class ConciliacaoService(AssistenteDbContext db, IPessoaAtual pessoa)
{
    /// <summary>
    /// Refaz a conciliação sobre todas as transações da pessoa, inclusive as já pareadas.
    /// Assim o resultado depende só do conjunto de transações, e não da ordem em que as contas
    /// foram sincronizadas: um par antigo que passa a empatar com uma transação nova é separado.
    /// Pares recusados pela pessoa e transações descartadas ficam de fora.
    /// </summary>
    public async Task<ResultadoConciliacao> ConciliarAsync(CancellationToken ct)
    {
        var candidatos = await (
            from transacao in db.TransacoesOpenFinance
            join conta in db.ContasOpenFinance on transacao.ContaId equals conta.Id
            where transacao.PessoaId == pessoa.Id && conta.PessoaId == pessoa.Id
                && !transacao.ContrapartidaRecusada && transacao.Revisao != "descartada"
            select new CandidatoConciliacao(
                transacao.Id, transacao.ContaId, conta.Tipo, transacao.Data, transacao.ValorEfetivo, transacao.Moeda))
            .ToListAsync(ct);

        var esperados = ConciliadorMovimentacoesInternas.Encontrar(candidatos).ToHashSet();
        var pareadas = await db.TransacoesOpenFinance
            .Where(x => x.PessoaId == pessoa.Id && x.ContrapartidaId != null)
            .ToDictionaryAsync(x => x.Id, ct);
        var atuais = pareadas.Values
            .Where(x => x.ValorEfetivo < 0m)
            .Select(x => new ParConciliado(x.Id, x.ContrapartidaId!.Value))
            .ToHashSet();

        var desfazer = atuais.Except(esperados).ToList();
        var formar = esperados.Except(atuais).ToList();
        if (desfazer.Count == 0 && formar.Count == 0) return new(0, 0);

        // Separa antes de formar: uma transação pode trocar de par na mesma rodada.
        foreach (var par in desfazer)
            TransacaoOpenFinance.Separar(pareadas[par.SaidaId], pareadas[par.EntradaId]);

        var ids = formar.SelectMany(par => new[] { par.SaidaId, par.EntradaId }).ToList();
        var livres = await db.TransacoesOpenFinance
            .Where(x => x.PessoaId == pessoa.Id && ids.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, ct);
        foreach (var par in formar)
            TransacaoOpenFinance.Parear(livres[par.SaidaId], livres[par.EntradaId]);

        await db.SaveChangesAsync(ct);
        return new(formar.Count, desfazer.Count);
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
