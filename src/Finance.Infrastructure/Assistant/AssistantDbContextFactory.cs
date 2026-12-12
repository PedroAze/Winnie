using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Finance.Infrastructure.Assistente;

/// <summary>
/// Usada só pelo <c>dotnet ef</c> (migrations em <c>Assistente/Migrations</c>).
/// Lê a conexão de <c>ConnectionStrings__Assistente</c>.
/// </summary>
public sealed class AssistenteDbContextFactory : IDesignTimeDbContextFactory<AssistenteDbContext>
{
    public AssistenteDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AssistenteDbContext>();
        ConfiguracaoPersistenciaAssistente.CriarParaMigrations().Configurar(options);
        return new(options.Options);
    }
}
