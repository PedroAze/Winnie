using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;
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
            if (!await db.People.AnyAsync(x => x.Id == pessoa.Id, ct)) return ProblemasAssistente.Erro(context, 400, "perfil_obrigatorio", "Salve o perfil antes de ativar captura.");
            var instalada = await db.Installations.IgnoreQueryFilters().SingleOrDefaultAsync(x => x.Id == id, ct);
            if (instalada is not null && instalada.PersonId != pessoa.Id) return Results.Conflict();
            try
            {
                if (instalada is null) db.Installations.Add(instalada = new Installation(id, pessoa.Id));
                instalada.Configure(entrada.Origens, entrada.CapturaAtiva, clock.GetUtcNow());
                await db.SaveChangesAsync(ct);
                return Results.Ok(new { instalada.Id, capturaAtiva = instalada.IsActive });
            }
            catch (ArgumentException) { return Results.BadRequest(); }
            catch (DbUpdateException ex) when (ErrosPersistenciaAssistente.EhViolacaoDeUnicidade(ex)) { return Results.Conflict(); }
        });
    }
}
