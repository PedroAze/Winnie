using Finance.Domain.Assistente;
using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Assistente;

public static class PerfilEndpoints
{
    public sealed record EntradaPerfil(string NomeExibicao);
    public static void MapearPerfil(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistente/perfil").RequireAuthorization();
        group.MapGet("", async (AssistenteDbContext db, IPessoaAtual pessoa) =>
        {
            var perfil = await db.Pessoas.SingleOrDefaultAsync(x => x.Id == pessoa.Id);
            return perfil is null ? Results.NotFound() : Results.Ok(new { perfil.Id, perfil.NomeExibicao });
        });
        group.MapPut("", async (EntradaPerfil entrada, AssistenteDbContext db, IPessoaAtual pessoa, HttpContext context) =>
        {
            try
            {
                var perfil = await db.Pessoas.SingleOrDefaultAsync(x => x.Id == pessoa.Id);
                if (perfil is null) db.Pessoas.Add(perfil = new Pessoa(pessoa.Id, entrada.NomeExibicao));
                else perfil.AlterarNome(entrada.NomeExibicao);
                await db.SaveChangesAsync();
                return Results.Ok(new { perfil.Id, perfil.NomeExibicao });
            }
            catch (ArgumentException) { return ProblemasAssistente.Erro(context, 400, "entrada_invalida", "Informe um nome de1 a100 caracteres."); }
        });
    }
}
