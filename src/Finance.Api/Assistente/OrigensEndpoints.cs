using Finance.Domain.Assistente;
using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace Finance.Api.Assistente;
public static class OrigensEndpoints
{
    public sealed record EntradaInstalacao(string[] Origens, bool CapturaAtiva);
    public static void MapearOrigens(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistente").RequireAuthorization();
        group.MapGet("/origens", () => Results.Ok(CatalogoOrigens.Pacotes.Select(x => new { banco = x.Key, pacote = x.Value, status = "revisao_manual", formatos = Array.Empty<string>() })));
        group.MapPut("/instalacoes/{id:guid}", async (Guid id, EntradaInstalacao entrada, AssistenteDbContext db, IPessoaAtual pessoa, TimeProvider clock, HttpContext context, CancellationToken ct) =>
        {
            if (!await db.Pessoas.AnyAsync(x => x.Id == pessoa.Id, ct)) return ProblemasAssistente.Erro(context, 400, "perfil_obrigatorio", "Salve o perfil antes de ativar captura.");
            var instalada = await db.Instalacoes.IgnoreQueryFilters().SingleOrDefaultAsync(x => x.Id == id, ct);
            if (instalada is not null && instalada.PessoaId != pessoa.Id) return Results.Conflict();
            try
            {
                if (instalada is null) db.Instalacoes.Add(instalada = new Instalacao(id, pessoa.Id));
                instalada.Configurar(entrada.Origens, entrada.CapturaAtiva, clock.GetUtcNow());
                await db.SaveChangesAsync(ct);
                return Results.Ok(new { instalada.Id, capturaAtiva = instalada.Ativa });
            }
            catch (ArgumentException) { return Results.BadRequest(); }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 }) { return Results.Conflict(); }
        });
    }
}
