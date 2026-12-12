using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static class ProfileEndpoints
{
    // API contract with the Android app (refactor PR 4b).
    public sealed record EntradaPerfil(string NomeExibicao);

    public static void MapProfile(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistente/perfil").RequireAuthorization();
        group.MapGet("", GetProfileAsync);
        group.MapPut("", SaveProfileAsync);
    }

    private static async Task<IResult> GetProfileAsync(AssistantDbContext db, ICurrentPerson person)
    {
        var profile = await db.People.SingleOrDefaultAsync(x => x.Id == person.Id);
        return profile is null ? Results.NotFound() : Results.Ok(ToResponse(profile));
    }

    private static async Task<IResult> SaveProfileAsync(EntradaPerfil request, AssistantDbContext db, ICurrentPerson person, HttpContext context)
    {
        try
        {
            var profile = await db.People.SingleOrDefaultAsync(x => x.Id == person.Id);
            if (profile is null) db.People.Add(profile = new Person(person.Id, request.NomeExibicao));
            else profile.Rename(request.NomeExibicao);
            await db.SaveChangesAsync();
            return Results.Ok(ToResponse(profile));
        }
        catch (ArgumentException)
        {
            return AssistantProblems.Error(context, 400, "entrada_invalida", "Informe um nome de 1 a 100 caracteres.");
        }
    }

    private static object ToResponse(Person profile) => new { id = profile.Id, nomeExibicao = profile.DisplayName };
}
