using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static class SourceEndpoints
{
    // API contract with the Android app (refactor PR 4b).
    public sealed record EntradaInstalacao(string[] Origens, bool CapturaAtiva);

    public static void MapSources(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistente").RequireAuthorization();
        group.MapGet("/origens", () => Results.Ok(SourcePackages.ByBank.Select(x =>
            new { banco = x.Key, pacote = x.Value, status = "revisao_manual", formatos = Array.Empty<string>() })));
        group.MapPut("/instalacoes/{id:guid}", ConfigureInstallationAsync);
    }

    private static async Task<IResult> ConfigureInstallationAsync(Guid id, EntradaInstalacao request, AssistantDbContext db,
        ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        if (!await db.People.AnyAsync(x => x.Id == person.Id, ct))
            return AssistantProblems.Error(context, 400, "perfil_obrigatorio", "Salve o perfil antes de ativar captura.");
        // Ignores the query filter: an installation id taken by another person must be a conflict, not a new row.
        var installation = await db.Installations.IgnoreQueryFilters().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (installation is not null && installation.PersonId != person.Id) return Results.Conflict();
        try
        {
            if (installation is null) db.Installations.Add(installation = new Installation(id, person.Id));
            installation.Configure(request.Origens, request.CapturaAtiva, clock.GetUtcNow());
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { id = installation.Id, capturaAtiva = installation.IsActive });
        }
        catch (ArgumentException) { return Results.BadRequest(); }
        catch (DbUpdateException ex) when (PostgresErrors.IsUniqueViolation(ex)) { return Results.Conflict(); }
    }
}
