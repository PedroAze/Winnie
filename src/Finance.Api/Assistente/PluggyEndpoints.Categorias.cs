using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

public static partial class PluggyEndpoints
{
    private static void MapearCategorias(RouteGroupBuilder grupo)
    {
        grupo.MapPost("/historico/categorias/sugerir", SugerirCategoriasAsync);
        grupo.MapPost("/historico/estabelecimentos/enriquecer", EnriquecerEstabelecimentosAsync);
        grupo.MapGet("/historico/regras-categoria", ListarRegrasCategoriaAsync);
        grupo.MapPost("/historico/regras-categoria/reaplicar", ReaplicarRegrasCategoriaAsync);
        grupo.MapDelete("/historico/regras-categoria/{id:guid}", ExcluirRegraCategoriaAsync);
    }

    /// <summary>Roda o classificador por palavras-chave nas transações ainda sem categoria.</summary>
    private static async Task<IResult> SugerirCategoriasAsync(
        AssistenteDbContext db, IPessoaAtual pessoa, HttpContext context, CancellationToken ct)
    {
        if (pessoa.Id == Guid.Empty) return NaoAutenticado(context);

        var semCategoria = await db.TransacoesOpenFinance
            .Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal == null)
            .ToListAsync(ct);
        var classificadas = 0;
        foreach (var transacao in semCategoria)
        {
            var sugestao = ClassificadorCategorias.Sugerir(transacao.Descricao, transacao.ValorEfetivo, transacao.Tipo);
            if (transacao.SugerirCategoria(sugestao)) classificadas++;
        }
        if (classificadas > 0) await db.SaveChangesAsync(ct);
        return Results.Ok(new { classificadas, semSugestao = semCategoria.Count - classificadas });
    }

    /// <summary>Consulta a BrasilAPI para descrições que contêm CNPJ (resultado fica em cache no banco).</summary>
    private static async Task<IResult> EnriquecerEstabelecimentosAsync(
        AssistenteDbContext db, IPessoaAtual pessoa, EnriquecimentoCnpjService enriquecimento,
        HttpContext context, CancellationToken ct)
    {
        if (pessoa.Id == Guid.Empty) return NaoAutenticado(context);

        var descricoes = await db.TransacoesOpenFinance
            .Where(x => x.PessoaId == pessoa.Id)
            .Select(x => x.Descricao)
            .Distinct()
            .ToListAsync(ct);
        var enriquecidos = 0;
        foreach (var descricao in descricoes)
        {
            if (await enriquecimento.ConsultarAsync(descricao, ct) is not null) enriquecidos++;
        }
        return Results.Ok(new { enriquecidos, analisados = descricoes.Count });
    }

    private static async Task<IResult> ListarRegrasCategoriaAsync(AssistenteDbContext db, CancellationToken ct)
    {
        var regras = await db.RegrasCategoriaEstabelecimento
            .OrderBy(x => x.ChaveEstabelecimento)
            .Select(x => new { id = x.Id, estabelecimento = x.ChaveEstabelecimento, categoria = x.Categoria })
            .ToListAsync(ct);
        return Results.Ok(new { regras });
    }

    /// <summary>Aplica as regras aprendidas às transações que ainda estão sem categoria.</summary>
    private static async Task<IResult> ReaplicarRegrasCategoriaAsync(
        AssistenteDbContext db, IPessoaAtual pessoa, CancellationToken ct)
    {
        var regras = await db.RegrasCategoriaEstabelecimento
            .ToDictionaryAsync(x => x.ChaveEstabelecimento, x => x.Categoria, StringComparer.Ordinal, ct);
        var semCategoria = await db.TransacoesOpenFinance
            .Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal == null)
            .ToListAsync(ct);
        var aplicadas = 0;
        foreach (var transacao in semCategoria)
        {
            var chave = CategoriasPessoais.ChaveDeRegra(transacao.Descricao);
            if (chave is not null && regras.TryGetValue(chave, out var categoria)
                && transacao.SugerirCategoria(categoria)) aplicadas++;
        }
        if (aplicadas > 0) await db.SaveChangesAsync(ct);
        return Results.Ok(new { aplicadas });
    }

    private static async Task<IResult> ExcluirRegraCategoriaAsync(
        Guid id, AssistenteDbContext db, HttpContext context, CancellationToken ct)
    {
        var regra = await db.RegrasCategoriaEstabelecimento.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (regra is null) return NaoEncontrado(context, "A regra de categoria não foi encontrada.");

        db.RegrasCategoriaEstabelecimento.Remove(regra);
        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
