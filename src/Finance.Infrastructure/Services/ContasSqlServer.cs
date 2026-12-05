using Finance.Domain.Entities;
using Finance.Infrastructure.Contracts;
using Finance.Infrastructure.Exceptions;
using Finance.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace Finance.Infrastructure.Services;
public sealed class ContasSqlServer(IDbContextFactory<FinanceDbContext> factory, TimeProvider relogio)
{
    public Task<ContaArmazenada> CriarAsync(string titular, CancellationToken cancellationToken = default)
    {
        var conta = new Conta(titular);
        return Executar(async () =>
        {
            await using var db = await factory.CreateDbContextAsync(cancellationToken);
            var registro = new ContaRegistro { Id = Guid.NewGuid(), InicioAcompanhamento = relogio.GetUtcNow().ToUniversalTime() };
            ContaRegistroMapper.Atualizar(registro, conta);
            db.Contas.Add(registro);
            await db.SaveChangesAsync(cancellationToken);
            return new ContaArmazenada(registro.Id, conta);
        });
    }
    public Task<ContaArmazenada?> ConsultarAsync(Guid id, CancellationToken cancellationToken = default) =>
        Executar(async () =>
        {
            await using var db = await factory.CreateDbContextAsync(cancellationToken);
            var registro = await Ler(db, id, cancellationToken);
            return registro is null ? null : new ContaArmazenada(registro.Id, ContaRegistroMapper.Restaurar(registro));
        });
    public Task<ContaArmazenada?> MovimentarAsync(Guid id, TipoMovimentacao tipo, Func<decimal> obterValor,
        CancellationToken cancellationToken = default) => Executar(async () =>
    {
        for (var tentativa = 1; tentativa <= 5; tentativa++)
        {
            await using var db = await factory.CreateDbContextAsync(cancellationToken);
            var registro = await Ler(db, id, cancellationToken);
            if (registro is null) return null;
            var conta = ContaRegistroMapper.Restaurar(registro);
            var valor = obterValor();
            if (tipo == TipoMovimentacao.Deposito) conta.Depositar(valor);
            else if (tipo == TipoMovimentacao.Saque) conta.Sacar(valor);
            else throw new ArgumentOutOfRangeException(nameof(tipo));
            // Esgotamento técnico não deve ser capturado como overflow monetário pelo HTTP.
            if (registro.UltimaSequencia < 0 || registro.UltimaSequencia == long.MaxValue)
                throw new EstadoPersistidoInvalidoException();
            registro.UltimaSequencia = checked(registro.UltimaSequencia + 1);
            ContaRegistroMapper.Atualizar(registro, conta);
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                // O INSERT só entra no contexto depois da verificação de rowversion.
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                // Se rollback falhar, propagar a falha e não repetir.
                await transaction.RollbackAsync(CancellationToken.None);
                if (tentativa == 5) throw new ConcorrenciaPersistenteException();
                continue;
            }
            var movimento = new Movimentacao(tipo, valor, conta.Saldo, relogio.GetUtcNow());
            var (inteiro, centavos) = ValorMonetarioPersistido.Separar(movimento.Valor);
            db.Movimentacoes.Add(new MovimentacaoRegistro {
                Id = Guid.NewGuid(), ContaId = id, Sequencia = registro.UltimaSequencia,
                Tipo = (byte)movimento.Tipo, ValorInteiro = inteiro, ValorCentavos = centavos,
                SaldoResultanteInteiro = registro.SaldoInteiro, SaldoResultanteCentavos = registro.SaldoCentavos,
                OcorridaEm = movimento.OcorridaEm
            });
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new ContaArmazenada(id, conta);
        }
        throw new ConcorrenciaPersistenteException();
    });
    private static async Task<ContaRegistro?> Ler(FinanceDbContext db, Guid id, CancellationToken cancellationToken)
    {
        try { return await db.Contas.SingleOrDefaultAsync(x => x.Id == id, cancellationToken); }
        catch (Exception erro) when (erro is OverflowException or InvalidCastException)
        { throw new EstadoPersistidoInvalidoException(); }
    }
    internal static async Task<T> Executar<T>(Func<Task<T>> operacao)
    {
        try { return await operacao(); }
        catch (SqlException erro) when (Indisponivel(erro)) { throw new PersistenciaIndisponivelException(); }
        catch (DbUpdateException erro) when (erro.InnerException is SqlException sql && Indisponivel(sql))
        { throw new PersistenciaIndisponivelException(); }
    }
    // 10053–11001 são códigos Winsock: só aparecem no Windows. No Linux, conexão recusada
    // ou host inexistente chegam como Number 0 (erro de rede do próprio cliente) com
    // Class 20 (falha fatal de conexão) — encontrado ao rodar os testes no CI em Linux.
    private static bool Indisponivel(SqlException erro) => erro.Errors.Cast<SqlError>().Any(item =>
        item.Number is -2 or 2 or 53 or 64 or 233 or 258 or 1205 or 4060 or 18456
            or 10053 or 10054 or 10060 or 10061 or 11001 or 40197 or 40501 or 40613
        || (item.Number == 0 && item.Class >= 20));
}
