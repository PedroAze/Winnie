using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace Finance.Infrastructure.Assistente;

public sealed class AssistenteDbContextFactory : IDesignTimeDbContextFactory<AssistenteDbContext>
{
    public AssistenteDbContext CreateDbContext(string[] args)
    {
        var persistencia = ConfiguracaoPersistenciaAssistente.CriarParaMigrations();
        var options = new DbContextOptionsBuilder<AssistenteDbContext>();
        persistencia.Configurar(options);
        return new(options.Options);
    }
}
