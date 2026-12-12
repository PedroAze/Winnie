using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static class ProfileEndpoints
{
    // API contract with the Android app: the property names are the JSON fields.
    public sealed record ProfileInput(string DisplayName);

    public static void MapProfile(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistant/profile").RequireAuthorization();
        group.MapGet("", GetProfileAsync);
        group.MapPut("", SaveProfileAsync);
    }

    private static async Task<IResult> GetProfileAsync(AssistantDbContext db, ICurrentPerson person)
    {
        var profile = await db.People.SingleOrDefaultAsync(x => x.Id == person.Id);
        return profile is null ? Results.NotFound() : Results.Ok(ToResponse(profile));
    }

    private static async Task<IResult> SaveProfileAsync(ProfileInput request, AssistantDbContext db, ICurrentPerson person, HttpContext context)
    {
        try
        {
            var profile = await db.People.SingleOrDefaultAsync(x => x.Id == person.Id);
            if (profile is null) db.People.Add(profile = new Person(person.Id, request.DisplayName));
            else profile.Rename(request.DisplayName);
            await db.SaveChangesAsync();
            return Results.Ok(ToResponse(profile));
        }
        catch (ArgumentException)
        {
            return AssistantProblems.Error(context, 400, "invalid_input", "Informe um nome de 1 a 100 caracteres.");
        }
    }

    private static object ToResponse(Person profile) => new { id = profile.Id, displayName = profile.DisplayName };
}
