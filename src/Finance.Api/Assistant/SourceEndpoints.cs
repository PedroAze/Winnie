using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static class SourceEndpoints
{
    // API contract with the Android app: the property names are the JSON fields.
    public sealed record InstallationInput(string[] Sources, bool CaptureEnabled);

    public static void MapSources(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistant").RequireAuthorization();
        group.MapGet("/sources", () => Results.Ok(SourcePackages.ByBank.Select(x =>
            new { bank = x.Key, package = x.Value, status = "manual_review", formats = Array.Empty<string>() })));
        group.MapPut("/installations/{id:guid}", ConfigureInstallationAsync);
    }

    private static async Task<IResult> ConfigureInstallationAsync(Guid id, InstallationInput request, AssistantDbContext db,
        ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        if (!await db.People.AnyAsync(x => x.Id == person.Id, ct))
            return AssistantProblems.Error(context, 400, "profile_required", "Salve o perfil antes de ativar captura.");
        // Ignores the query filter: an installation id taken by another person must be a conflict, not a new row.
        var installation = await db.Installations.IgnoreQueryFilters().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (installation is not null && installation.PersonId != person.Id) return Results.Conflict();
        try
        {
            if (installation is null) db.Installations.Add(installation = new Installation(id, person.Id));
            installation.Configure(request.Sources, request.CaptureEnabled, clock.GetUtcNow());
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { id = installation.Id, captureEnabled = installation.IsActive });
        }
        catch (ArgumentException) { return Results.BadRequest(); }
        catch (DbUpdateException ex) when (PostgresErrors.IsUniqueViolation(ex)) { return Results.Conflict(); }
    }
}
