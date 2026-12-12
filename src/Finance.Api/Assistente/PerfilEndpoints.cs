using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Assistente;

public static class PerfilEndpoints
{
    public sealed record EntradaPerfil(string NomeExibicao);
    public static void MapearPerfil(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistente/perfil").RequireAuthorization();
        group.MapGet("", async (AssistantDbContext db, ICurrentPerson pessoa) =>
        {
            var perfil = await db.People.SingleOrDefaultAsync(x => x.Id == pessoa.Id);
            return perfil is null ? Results.NotFound() : Results.Ok(new { perfil.Id, nomeExibicao = perfil.DisplayName });
        });
        group.MapPut("", async (EntradaPerfil entrada, AssistantDbContext db, ICurrentPerson pessoa, HttpContext context) =>
        {
            try
            {
                var perfil = await db.People.SingleOrDefaultAsync(x => x.Id == pessoa.Id);
                if (perfil is null) db.People.Add(perfil = new Person(pessoa.Id, entrada.NomeExibicao));
                else perfil.Rename(entrada.NomeExibicao);
                await db.SaveChangesAsync();
                return Results.Ok(new { perfil.Id, nomeExibicao = perfil.DisplayName });
            }
            catch (ArgumentException) { return ProblemasAssistente.Erro(context, 400, "entrada_invalida", "Informe um nome de 1 a 100 caracteres."); }
        });
    }
}
