using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace Finance.Infrastructure.Assistente;

/// <summary>
/// Usada pelo <c>dotnet ef</c> para o histórico SQL Server (<c>Assistente/Migrations</c>).
/// O histórico PostgreSQL usa <see cref="AssistentePostgreSqlDbContextFactory"/>.
/// </summary>
public sealed class AssistenteDbContextFactory : IDesignTimeDbContextFactory<AssistenteDbContext>
{
    public AssistenteDbContext CreateDbContext(string[] args)
    {
        var persistencia = ConfiguracaoPersistenciaAssistente.CriarParaMigrations();
        ValidarProvedor(persistencia);
        var options = new DbContextOptionsBuilder<AssistenteDbContext>();
        persistencia.Configurar(options);
        return new(options.Options);
    }

    /// <summary>
    /// Com o padrão PostgreSQL, esquecer a variável geraria migration de PostgreSQL
    /// dentro da pasta do SQL Server, sem erro nenhum. Por isso aqui ela é obrigatória.
    /// </summary>
    public static void ValidarProvedor(PersistenciaAssistente persistencia)
    {
        if (persistencia.Provedor != ProvedorBancoAssistente.SqlServer)
            throw new InvalidOperationException(
                "Defina Assistente__Banco__Provedor=SqlServer antes de criar migrations SQL Server; para PostgreSQL, use --context AssistentePostgreSqlDbContext.");
    }
}
