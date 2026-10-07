using Finance.Infrastructure.Contracts;
using Finance.Infrastructure.Exceptions;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Services;

public sealed class ListagemContasSqlServer(IDbContextFactory<FinanceDbContext> factory)
{
    public const string Collation = "Latin1_General_100_CI_AI_SC";

    public Task<PaginaContasArmazenada> ConsultarAsync(ConsultaContas consulta, CancellationToken ct = default) =>
        ContasSqlServer.Executar(async () =>
        {
            await using var db = await factory.CreateDbContextAsync(ct);
            try
            {
                // CHARINDEX mantém %, _, [ e barra literais. A entrada é parâmetro,
                // enquanto a collation é constante. nvarchar(max) preserva titulares longos.
                var query = consulta.Busca.Length == 0 ? db.Contas.AsNoTracking() :
                    db.Contas.FromSqlInterpolated($"""
                        SELECT * FROM [Contas]
                        WHERE CHARINDEX({consulta.Busca}, [Titular] COLLATE Latin1_General_100_CI_AI_SC) > 0
                        """).AsNoTracking();
                var offset = checked((consulta.Pagina - 1) * ConsultaContas.TamanhoPagina);
                var rows = await query.OrderBy(x => EF.Functions.Collate(x.Titular, Collation))
                    .ThenBy(x => x.Id).Skip(offset).Take(ConsultaContas.TamanhoPagina + 1).ToListAsync(ct);
                // A linha sentinela também é validada: corrupção não gera sucesso parcial.
                var contas = rows.Select(x => new ContaArmazenada(x.Id, ContaRegistroMapper.Restaurar(x))).ToArray();
                VerificacaoConta? verificacao = consulta.VerificarId is Guid id
                    ? new(id, await query.AnyAsync(x => x.Id == id, ct)) : null;
                return new PaginaContasArmazenada(consulta.Busca, consulta.Pagina,
                    contas.Take(ConsultaContas.TamanhoPagina).ToArray(),
                    rows.Count > ConsultaContas.TamanhoPagina, verificacao);
            }
            catch (Exception e) when (e is ArithmeticException or InvalidCastException)
            {
                throw new EstadoPersistidoInvalidoException();
            }
        });
}
