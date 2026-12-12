using Finance.Domain.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Assistente;

/// <summary>Quantos pares a rodada criou e quantos pares automáticos antigos ela separou.</summary>
public sealed record ResultadoConciliacao(int Formados, int Desfeitos);

/// <summary>
/// Aplica o <see cref="InternalTransferMatcher"/> às transações da pessoa atual
/// e grava os pares. As regras ficam no domínio; aqui só se busca e se salva.
/// </summary>
public sealed class ConciliacaoService(AssistenteDbContext db, IPessoaAtual pessoa)
{
    /// <summary>
    /// Refaz a conciliação sobre todas as transações da pessoa, inclusive as já pareadas.
    /// Assim o resultado depende só do conjunto de transações, e não da ordem em que as contas
    /// foram sincronizadas: um par antigo que passa a empatar com uma transação nova é separado.
    /// Pares recusados pela pessoa e transações descartadas ficam de fora. Antes do pareamento,
    /// aplicações e resgates de investimento são marcados e saem da disputa por pares.
    /// </summary>
    public async Task<ResultadoConciliacao> ConciliarAsync(CancellationToken ct)
    {
        var investimentos = await MarcarInvestimentosAsync(ct);
        var candidatos = (await (
            from transacao in db.OpenFinanceTransactions
            join conta in db.OpenFinanceAccounts on transacao.AccountId equals conta.Id
            where transacao.PersonId == pessoa.Id && conta.PersonId == pessoa.Id
                && !transacao.CounterpartRejected && transacao.Review != "descartada"
            select new TransferCandidate(
                transacao.Id, transacao.AccountId, conta.Type, transacao.Date, transacao.SignedAmount, transacao.Currency))
            .ToListAsync(ct))
            .Where(x => !investimentos.Contains(x.Id))
            .ToList();

        var esperados = InternalTransferMatcher.FindPairs(candidatos).ToHashSet();
        var pareadas = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == pessoa.Id && x.CounterpartId != null)
            .ToDictionaryAsync(x => x.Id, ct);
        var atuais = pareadas.Values
            .Where(x => x.SignedAmount < 0m)
            .Select(x => new TransferPair(x.Id, x.CounterpartId!.Value))
            .ToHashSet();

        var desfazer = atuais.Except(esperados).ToList();
        var formar = esperados.Except(atuais).ToList();

        // Separa antes de formar: uma transação pode trocar de par na mesma rodada.
        foreach (var par in desfazer)
            OpenFinanceTransaction.Unpair(pareadas[par.OutgoingId], pareadas[par.IncomingId]);

        var ids = formar.SelectMany(par => new[] { par.OutgoingId, par.IncomingId }).ToList();
        var livres = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == pessoa.Id && ids.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, ct);
        foreach (var par in formar)
            OpenFinanceTransaction.Pair(livres[par.OutgoingId], livres[par.IncomingId]);

        await db.SaveChangesAsync(ct);
        return new(formar.Count, desfazer.Count);
    }

    /// <summary>
    /// Marca aplicações e resgates nas contas bancárias (no cartão, as mesmas palavras não
    /// significam investimento). Devolve os ids que ficaram marcados; grava junto com os pares.
    /// </summary>
    private async Task<HashSet<Guid>> MarcarInvestimentosAsync(CancellationToken ct)
    {
        var contasBancarias = (await db.OpenFinanceAccounts
            .Where(x => x.PersonId == pessoa.Id && x.Type == "BANK")
            .Select(x => x.Id)
            .ToListAsync(ct)).ToHashSet();
        var transacoes = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == pessoa.Id && (contasBancarias.Contains(x.AccountId) || x.IsInvestment))
            .ToListAsync(ct);

        var marcadas = new HashSet<Guid>();
        foreach (var transacao in transacoes)
        {
            var naConta = contasBancarias.Contains(transacao.AccountId);
            transacao.ApplyInvestmentRecognition(naConta && InvestmentDescription.DescribesInvestmentMovement(transacao.Description));
            if (transacao.IsInvestment) marcadas.Add(transacao.Id);
        }
        return marcadas;
    }

    /// <summary>
    /// A pessoa diz que a movimentação não é interna: desfaz o par (as duas pontas) ou tira a
    /// marcação de investimento, de forma permanente. Falso quando a transação não existe para
    /// a pessoa atual ou não é uma movimentação interna.
    /// </summary>
    public async Task<bool> DesfazerAsync(Guid transacaoId, CancellationToken ct)
    {
        var transacao = await db.OpenFinanceTransactions
            .SingleOrDefaultAsync(x => x.Id == transacaoId && x.PersonId == pessoa.Id, ct);
        if (transacao is null) return false;

        if (transacao.CounterpartId is { } contrapartidaId)
        {
            var contrapartida = await db.OpenFinanceTransactions
                .SingleAsync(x => x.Id == contrapartidaId && x.PersonId == pessoa.Id, ct);
            OpenFinanceTransaction.RejectPair(transacao, contrapartida);
        }
        else if (transacao.IsInvestment)
            transacao.RejectInvestment();
        else
            return false;

        await db.SaveChangesAsync(ct);
        return true;
    }
}
