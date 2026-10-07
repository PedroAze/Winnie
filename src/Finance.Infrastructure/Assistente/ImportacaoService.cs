using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Finance.Domain.Assistente;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
namespace Finance.Infrastructure.Assistente;
public sealed record EnvelopeObservacao(Guid EventoId, Guid InstalacaoId, string Banco, string Pacote,
    string ChaveNotificacao, long PostTime, DateTimeOffset PrimeiroRecebimento, DateOnly DataLocalRecebimento,
    string Titulo, string Texto, Guid? EventoRelacionadoId = null);
public sealed record ResultadoImportacao(Guid EventoId, Guid ObservacaoId, string Estado, bool Nova);
public sealed class ImportacaoException(int status) : Exception("Importacao rejeitada.") { public int Status { get; } = status; }
public static class CatalogoOrigens
{
    // Pacotes constatados no aparelho em04/10/2026. Nenhum parser financeiro homologado.
    public static IReadOnlyDictionary<string, string> Pacotes { get; } = new Dictionary<string, string>
    { ["nubank"] = "com.nu.production", ["itau"] = "com.itau", ["bradesco"] = "com.bradesco" };
}
public sealed class ImportacaoService(AssistenteDbContext db, IPessoaAtual pessoa, TimeProvider clock, ProtecaoObservacoes protecao, IConfiguration config)
{
    public async Task<ResultadoImportacao> Importar(EnvelopeObservacao e, CancellationToken ct)
    {
        if (e.EventoId == Guid.Empty || e.InstalacaoId == Guid.Empty || e.Banco is null || e.Pacote is null
            || string.IsNullOrWhiteSpace(e.ChaveNotificacao) || e.ChaveNotificacao.Length > 512 || e.PostTime < 0
            || e.PrimeiroRecebimento == default || e.DataLocalRecebimento != DateOnly.FromDateTime(e.PrimeiroRecebimento.DateTime)
            || e.Titulo is null || e.Texto is null) throw new ImportacaoException(400);
        if (e.Titulo.Length > 256 || e.Texto.Length > 12000) throw new ImportacaoException(413);
        var instalacao = await db.Instalacoes.SingleOrDefaultAsync(x => x.Id == e.InstalacaoId && x.PessoaId == pessoa.Id, ct);
        if (instalacao is null || !instalacao.Autoriza(e.Banco) || !CatalogoOrigens.Pacotes.TryGetValue(e.Banco, out var pacote) || pacote != e.Pacote)
            throw new ImportacaoException(403);
        if (e.EventoRelacionadoId is Guid relacionado && !await db.Observacoes.AnyAsync(x => x.PessoaId == pessoa.Id && x.InstalacaoId == e.InstalacaoId && x.EventoId == relacionado, ct))
            throw new ImportacaoException(400);
        var key = config["Assistente:Importacao:ChaveHmac"];
        if (string.IsNullOrWhiteSpace(key)) throw new ImportacaoException(503);
        byte[] bytes;
        try { bytes = Convert.FromBase64String(key); } catch (FormatException) { throw new ImportacaoException(503); }
        if (bytes.Length < 32) throw new ImportacaoException(503);
        var hmac = Convert.ToHexString(HMACSHA256.HashData(bytes, Encoding.UTF8.GetBytes(JsonSerializer.Serialize(e))));
        CryptographicOperations.ZeroMemory(bytes);
        var existing = await Existente(e, ct);
        if (existing is not null) return Reentrega(existing, hmac);
        var obs = new Observacao(Guid.NewGuid(), pessoa.Id, e.InstalacaoId, e.EventoId, e.Banco, e.Pacote, e.PrimeiroRecebimento, clock.GetUtcNow(), hmac);
        obs.AguardarRevisao(e.EventoRelacionadoId is null ? "formato_nao_homologado" : "atualizacao_possivelmente_relacionada");
        db.Observacoes.Add(obs);
        db.Entry(obs).Property<string>("TextoProtegido").CurrentValue = protecao.Proteger(pessoa.Id, obs.Id, e.Titulo + "\n" + e.Texto);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            db.ChangeTracker.Clear();
            return Reentrega(await Existente(e, ct) ?? throw new ImportacaoException(409), hmac);
        }
        return new(e.EventoId, obs.Id, obs.Estado, true);
    }
    private Task<Observacao?> Existente(EnvelopeObservacao e, CancellationToken ct) => db.Observacoes.SingleOrDefaultAsync(x => x.PessoaId == pessoa.Id && x.InstalacaoId == e.InstalacaoId && x.EventoId == e.EventoId, ct);
    private static ResultadoImportacao Reentrega(Observacao obs, string hmac)
    {
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(obs.Hmac), Encoding.ASCII.GetBytes(hmac))) throw new ImportacaoException(409);
        return new(obs.EventoId, obs.Id, obs.Estado, false);
    }
}
