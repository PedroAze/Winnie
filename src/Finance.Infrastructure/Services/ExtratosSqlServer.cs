using Finance.Domain.Entities;
using Finance.Infrastructure.Contracts;
using Finance.Infrastructure.Exceptions;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Finance.Infrastructure.Services;
public sealed class ExtratosSqlServer(IDbContextFactory<FinanceDbContext> factory)
{
    public Task<ExtratoArmazenado?> ConsultarAsync(Guid id, ContinuacaoExtrato? continuacao,
        CancellationToken ct = default) => ContasSqlServer.Executar(async () =>
    {
        try { return await Consultar(id, continuacao, ct); }
        catch (Exception e) when (e is ArithmeticException or InvalidCastException)
        { throw new EstadoPersistidoInvalidoException(); }
    });
    private async Task<ExtratoArmazenado?> Consultar(Guid id, ContinuacaoExtrato? continuacao, CancellationToken ct)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var conta = await db.Contas.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (conta is null) return null;
        var atual = ContaRegistroMapper.Restaurar(conta);
        var referencia = ValorMonetarioPersistido.Restaurar(conta.SaldoReferenciaInteiro, conta.SaldoReferenciaCentavos);
        if (conta.UltimaSequencia < 0 || conta.InicioAcompanhamento == default ||
            conta.InicioAcompanhamento.Offset != TimeSpan.Zero ||
            (!conta.HistoricoParcial && referencia != 0) ||
            (conta.UltimaSequencia == 0 && atual.Saldo != referencia))
            throw new EstadoPersistidoInvalidoException();
        var query = db.Movimentacoes.AsNoTracking().Where(x => x.ContaId == id);
        MovimentacaoRegistro? ancora;
        long? antes = null;
        if (continuacao is not null)
        {
            ancora = await query.SingleOrDefaultAsync(x => x.Id == continuacao.Posicao, ct);
            var ultimo = await query.SingleOrDefaultAsync(x => x.Id == continuacao.Antes, ct);
            if (ancora is null || ultimo is null || ultimo.Sequencia > ancora.Sequencia)
                throw new ContinuacaoExtratoInvalidaException();
            Restaurar(ultimo);
            antes = ultimo.Sequencia;
        }
        else if (conta.UltimaSequencia == 0)
            return new(id, conta.InicioAcompanhamento, conta.HistoricoParcial, referencia, null, referencia, [], null);
        else
        {
            ancora = await query.SingleOrDefaultAsync(x => x.Sequencia == conta.UltimaSequencia, ct);
            if (ancora is null) throw new EstadoPersistidoInvalidoException();
        }
        var posicao = Restaurar(ancora);
        if (ancora.Sequencia > conta.UltimaSequencia) throw new EstadoPersistidoInvalidoException();
        var pagina = query.Where(x => x.Sequencia <= ancora.Sequencia);
        if (antes.HasValue) pagina = pagina.Where(x => x.Sequencia < antes.Value);
        var rows = await pagina.OrderByDescending(x => x.Sequencia).Take(21).ToListAsync(ct);
        // Validar também a linha extra usada para detectar a próxima página.
        var movimentos = rows.Select(x => new MovimentoArmazenado(x.Id, Restaurar(x))).ToArray();
        var visiveis = movimentos.Take(20).ToArray();
        var proxima = rows.Count > 20 ? new ContinuacaoExtrato(ancora.Id, visiveis[^1].Id) : null;
        return new(id, conta.InicioAcompanhamento, conta.HistoricoParcial, referencia,
            ancora.Id, posicao.SaldoResultante, visiveis, proxima);
    }
    private static Movimentacao Restaurar(MovimentacaoRegistro row)
    {
        try
        {
            if (row.Id == Guid.Empty || row.ContaId == Guid.Empty || row.Sequencia <= 0 ||
                row.OcorridaEm.Offset != TimeSpan.Zero) throw new EstadoPersistidoInvalidoException();
            return new((TipoMovimentacao)row.Tipo,
                ValorMonetarioPersistido.Restaurar(row.ValorInteiro, row.ValorCentavos),
                ValorMonetarioPersistido.Restaurar(row.SaldoResultanteInteiro, row.SaldoResultanteCentavos),
                row.OcorridaEm);
        }
        catch (ArgumentException) { throw new EstadoPersistidoInvalidoException(); }
    }
}
