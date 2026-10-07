using System.Globalization;
using Microsoft.Data.SqlClient;
using Finance.Domain.Assistente;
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
        var registros = await db.Observacoes.Where(x => x.PessoaId == pessoa.Id && x.Estado == "pendente" && x.CriadaEm > limite)
            .OrderByDescending(x => x.CriadaEm).ThenBy(x => x.Id).Skip(checked((pagina - 1) * 20)).Take(21).ToListAsync(ct);
        return (registros.Take(20).Select(x => Pendencia(x, incluirTexto: false)).ToArray(), registros.Count > 20 ? pagina + 1 : null);
    }
    public async Task<PendenciaDto> DetalharPendencia(Guid id, CancellationToken ct) => Pendencia(await ObterPendencia(id, ct), true);
    public async Task<MovimentoDto> DetalharMovimento(Guid id, CancellationToken ct) => Dto(await ObterMovimento(id, ct));
    public async Task<MovimentoDto> Confirmar(Guid id, DadosMovimentacao dados, string? versao, CancellationToken ct)
    {
        var obs = await ObterPendencia(id, ct);
        ValidarVersao(versao, db.Entry(obs).Property<byte[]>("Versao").CurrentValue!);
        var movimento = obs.Confirmar(dados, clock.GetUtcNow());
        var registro = MovimentacaoRegistro.De(movimento);
        db.Movimentacoes.Add(registro);
        db.Entry(obs).Property<string?>("TextoProtegido").CurrentValue = null;
        await Salvar(ct);
        return Dto(registro);
    }
    public async Task<MovimentoDto> Corrigir(Guid id, DadosMovimentacao dados, string? versao, CancellationToken ct)
    {
        var registro = await ObterMovimento(id, ct);
        ValidarVersao(versao, registro.Versao);
        var movimento = registro.Dominio();
        movimento.Corrigir(dados);
        registro.Aplicar(movimento);
        // Uma correcao valida, mesmo com os mesmos campos, gera nova versao.
        db.Entry(registro).Property(x => x.Data).IsModified = true;
        await Salvar(ct);
        return Dto(registro);
    }
    public async Task Descartar(Guid id, string? versao, CancellationToken ct)
    {
        var obs = await ObterPendencia(id, ct);
        ValidarVersao(versao, db.Entry(obs).Property<byte[]>("Versao").CurrentValue!);
        obs.Descartar();
        db.Entry(obs).Property<string?>("TextoProtegido").CurrentValue = null;
        await Salvar(ct);
    }
    public async Task Excluir(Guid id, string? versao, CancellationToken ct)
    {
        var registro = await ObterMovimento(id, ct);
        ValidarVersao(versao, registro.Versao);
        var obs = await db.Observacoes.SingleAsync(x => x.Id == registro.ObservacaoId && x.PessoaId == pessoa.Id, ct);
        obs.ExcluirMovimentacao();
        db.Entry(obs).Property<string?>("TextoProtegido").CurrentValue = null;
        db.Movimentacoes.Remove(registro);
        await Salvar(ct);
    }
    private async Task<Observacao> ObterPendencia(Guid id, CancellationToken ct)
    {
        var obs = await db.Observacoes.SingleOrDefaultAsync(x => x.Id == id && x.PessoaId == pessoa.Id, ct)
            ?? throw new RevisaoException(FalhaRevisao.NaoEncontrado);
        if (obs.Expirar(clock.GetUtcNow()))
        {
            db.Entry(obs).Property<string?>("TextoProtegido").CurrentValue = null;
            await Salvar(ct);
        }
        if (obs.Estado == "expirada") throw new RevisaoException(FalhaRevisao.Expirada);
        if (obs.Estado != "pendente") throw new RevisaoException(FalhaRevisao.NaoEncontrado);
        return obs;
    }
    private async Task<MovimentacaoRegistro> ObterMovimento(Guid id, CancellationToken ct) =>
        await db.Movimentacoes.SingleOrDefaultAsync(x => x.Id == id && x.PessoaId == pessoa.Id, ct)
            ?? throw new RevisaoException(FalhaRevisao.NaoEncontrado);
    private PendenciaDto Pendencia(Observacao obs, bool incluirTexto)
    {
        var cifrado = db.Entry(obs).Property<string?>("TextoProtegido").CurrentValue;
        return new(obs.Id, obs.Banco, obs.Estado, obs.Motivo, obs.PrimeiroRecebimento, obs.DataLocalRecebimento,
            incluirTexto && cifrado is not null ? protecao.Abrir(obs.PessoaId, obs.Id, cifrado) : null,
            Convert.ToBase64String(db.Entry(obs).Property<byte[]>("Versao").CurrentValue!));
    }
    private static MovimentoDto Dto(MovimentacaoRegistro registro)
    {
        var m = registro.Dominio();
        return new(m.Id, m.Banco, m.Tipo, m.Valor.ToString("F2", CultureInfo.InvariantCulture), m.Moeda, m.Data,
            m.ProcedenciaData, m.Confirmacao, m.Categoria, m.Fonte, m.Descricao, Convert.ToBase64String(registro.Versao));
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
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        { throw new RevisaoException(FalhaRevisao.Desatualizada); }
    }
}
