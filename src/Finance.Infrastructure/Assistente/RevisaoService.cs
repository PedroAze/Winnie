using System.Globalization;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistente.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Assistente;

public enum FalhaRevisao { NaoEncontrado, Expirada, SemVersao, VersaoInvalida, Desatualizada, EstadoInvalido }
public sealed class RevisaoException(FalhaRevisao falha) : Exception("Operacao de revisao rejeitada.")
{ public FalhaRevisao Falha { get; } = falha; }
public sealed record MovimentoDto(Guid Id, string Banco, string Tipo, string Valor, string Moeda, DateOnly Data,
    string ProcedenciaData, string ModoConfirmacao, string Categoria, string? Fonte, string? Descricao, string Versao);
public sealed record PendenciaDto(Guid Id, string Banco, string Estado, string? Motivo, DateTimeOffset PrimeiroRecebimento,
    DateOnly DataLocalRecebimento, string? Texto, string Versao);

public sealed class RevisaoService(AssistenteDbContext db, IPessoaAtual pessoa, TimeProvider clock, ProtecaoObservacoes protecao)
{
    public async Task<(PendenciaDto[] Itens, int? ProximaPagina)> Listar(int pagina, CancellationToken ct)
    {
        var limite = clock.GetUtcNow().AddDays(-30);
        var registros = await db.CapturedNotifications.Where(x => x.PersonId == pessoa.Id && x.Status == "pendente" && x.CreatedAt > limite)
            .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id).Skip(checked((pagina - 1) * 20)).Take(21).ToListAsync(ct);
        return (registros.Take(20).Select(x => Pendencia(x, incluirTexto: false)).ToArray(), registros.Count > 20 ? pagina + 1 : null);
    }
    public async Task<PendenciaDto> DetalharPendencia(Guid id, CancellationToken ct) => Pendencia(await ObterPendencia(id, ct), true);
    public async Task<MovimentoDto> DetalharMovimento(Guid id, CancellationToken ct) => Dto(await ObterMovimento(id, ct));
    public async Task<MovimentoDto> Confirmar(Guid id, PersonalTransactionData dados, string? versao, CancellationToken ct)
    {
        var obs = await ObterPendencia(id, ct);
        ValidarVersao(versao, db.Entry(obs).Property<byte[]>("Version").CurrentValue!);
        var movimento = obs.Confirm(dados, clock.GetUtcNow());
        var registro = PersonalTransactionRecord.From(movimento);
        db.PersonalTransactions.Add(registro);
        db.Entry(obs).Property<string?>("ProtectedText").CurrentValue = null;
        await Salvar(ct);
        return Dto(registro);
    }
    public async Task<MovimentoDto> Corrigir(Guid id, PersonalTransactionData dados, string? versao, CancellationToken ct)
    {
        var registro = await ObterMovimento(id, ct);
        ValidarVersao(versao, registro.Version);
        var movimento = registro.ToDomain();
        movimento.Correct(dados);
        registro.Apply(movimento);
        // Uma correcao valida, mesmo com os mesmos campos, gera nova versao.
        db.Entry(registro).Property(x => x.Date).IsModified = true;
        await Salvar(ct);
        return Dto(registro);
    }
    public async Task Descartar(Guid id, string? versao, CancellationToken ct)
    {
        var obs = await ObterPendencia(id, ct);
        ValidarVersao(versao, db.Entry(obs).Property<byte[]>("Version").CurrentValue!);
        obs.Discard();
        db.Entry(obs).Property<string?>("ProtectedText").CurrentValue = null;
        await Salvar(ct);
    }
    public async Task Excluir(Guid id, string? versao, CancellationToken ct)
    {
        var registro = await ObterMovimento(id, ct);
        ValidarVersao(versao, registro.Version);
        var obs = await db.CapturedNotifications.SingleAsync(x => x.Id == registro.NotificationId && x.PersonId == pessoa.Id, ct);
        obs.DeleteTransaction();
        db.Entry(obs).Property<string?>("ProtectedText").CurrentValue = null;
        db.PersonalTransactions.Remove(registro);
        await Salvar(ct);
    }
    private async Task<CapturedNotification> ObterPendencia(Guid id, CancellationToken ct)
    {
        var obs = await db.CapturedNotifications.SingleOrDefaultAsync(x => x.Id == id && x.PersonId == pessoa.Id, ct)
            ?? throw new RevisaoException(FalhaRevisao.NaoEncontrado);
        if (obs.Expire(clock.GetUtcNow()))
        {
            db.Entry(obs).Property<string?>("ProtectedText").CurrentValue = null;
            await Salvar(ct);
        }
        if (obs.Status == "expirada") throw new RevisaoException(FalhaRevisao.Expirada);
        if (obs.Status != "pendente") throw new RevisaoException(FalhaRevisao.NaoEncontrado);
        return obs;
    }
    private async Task<PersonalTransactionRecord> ObterMovimento(Guid id, CancellationToken ct) =>
        await db.PersonalTransactions.SingleOrDefaultAsync(x => x.Id == id && x.PersonId == pessoa.Id, ct)
            ?? throw new RevisaoException(FalhaRevisao.NaoEncontrado);
    private PendenciaDto Pendencia(CapturedNotification obs, bool incluirTexto)
    {
        var cifrado = db.Entry(obs).Property<string?>("ProtectedText").CurrentValue;
        return new(obs.Id, obs.Bank, obs.Status, obs.Reason, obs.FirstReceivedAt, obs.LocalReceivedDate,
            incluirTexto && cifrado is not null ? protecao.Abrir(obs.PersonId, obs.Id, cifrado) : null,
            Convert.ToBase64String(db.Entry(obs).Property<byte[]>("Version").CurrentValue!));
    }
    private static MovimentoDto Dto(PersonalTransactionRecord registro)
    {
        var m = registro.ToDomain();
        return new(m.Id, m.Bank, m.Type, m.Amount.ToString("F2", CultureInfo.InvariantCulture), m.Currency, m.Date,
            m.DateSource, m.Confirmation, m.Category, m.Source, m.Description, Convert.ToBase64String(registro.Version));
    }
    private static void ValidarVersao(string? versao, byte[] atual)
    {
        if (string.IsNullOrWhiteSpace(versao)) throw new RevisaoException(FalhaRevisao.SemVersao);
        if (versao.Length < 3 || versao[0] != '"' || versao[^1] != '"') throw new RevisaoException(FalhaRevisao.VersaoInvalida);
        byte[] informada;
        try { informada = Convert.FromBase64String(versao[1..^1]); }
        catch (FormatException) { throw new RevisaoException(FalhaRevisao.VersaoInvalida); }
        if (informada.Length != 8) throw new RevisaoException(FalhaRevisao.VersaoInvalida);
        if (!informada.SequenceEqual(atual)) throw new RevisaoException(FalhaRevisao.Desatualizada);
    }
    private async Task Salvar(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { throw new RevisaoException(FalhaRevisao.Desatualizada); }
        catch (DbUpdateException ex) when (ErrosPersistenciaAssistente.EhViolacaoDeUnicidade(ex))
        { throw new RevisaoException(FalhaRevisao.Desatualizada); }
    }
}
