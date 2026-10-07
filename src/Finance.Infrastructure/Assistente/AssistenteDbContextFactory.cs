using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Data.SqlClient;
namespace Finance.Infrastructure.Assistente;

public sealed class AssistenteDbContextFactory : IDesignTimeDbContextFactory<AssistenteDbContext>
{
    public AssistenteDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Assistente");
        if (string.IsNullOrWhiteSpace(connection)) throw new InvalidOperationException("Defina ConnectionStrings__Assistente para o catalogo pessoal antes de usar migrations.");
        SqlConnectionStringBuilder parsed;
        try { parsed = new(connection); }
        catch (ArgumentException) { throw new InvalidOperationException("Conexao pessoal invalida."); }
        if (string.IsNullOrWhiteSpace(parsed.DataSource) || string.IsNullOrWhiteSpace(parsed.InitialCatalog)
            || new[] { "FinanceEstudos", "master", "tempdb", "model", "msdb" }.Contains(parsed.InitialCatalog, StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException("Informe um catalogo pessoal separado.");
        var antiga = Environment.GetEnvironmentVariable("ConnectionStrings__Finance");
        if (!string.IsNullOrWhiteSpace(antiga) && string.Equals(new SqlConnectionStringBuilder(antiga).InitialCatalog, parsed.InitialCatalog, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Catalogos devem ser diferentes.");
        return new(new DbContextOptionsBuilder<AssistenteDbContext>().UseSqlServer(connection).Options);
    }
}
