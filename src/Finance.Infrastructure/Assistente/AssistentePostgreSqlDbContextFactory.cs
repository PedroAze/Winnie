using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Finance.Infrastructure.Assistente;

public sealed class AssistentePostgreSqlDbContextFactory : IDesignTimeDbContextFactory<AssistentePostgreSqlDbContext>
{
    public AssistentePostgreSqlDbContext CreateDbContext(string[] args)
    {
        var persistencia = ConfiguracaoPersistenciaAssistente.CriarParaMigrations();
        if (persistencia.Provedor != ProvedorBancoAssistente.PostgreSql)
            throw new InvalidOperationException("Defina Assistente__Banco__Provedor=PostgreSql antes de criar migrations PostgreSQL.");

        var options = new DbContextOptionsBuilder<AssistentePostgreSqlDbContext>();
        persistencia.Configurar(options);
        return new(options.Options);
    }
}
