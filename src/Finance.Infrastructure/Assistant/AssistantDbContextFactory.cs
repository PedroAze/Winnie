using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Finance.Infrastructure.Assistant;

/// <summary>
/// Used only by <c>dotnet ef</c>. Reads the connection from <c>ConnectionStrings__Assistente</c>.
/// </summary>
public sealed class AssistantDbContextFactory : IDesignTimeDbContextFactory<AssistantDbContext>
{
    public AssistantDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AssistantDbContext>();
        AssistantDatabaseConfiguration.CreateForMigrations().Configure(options);
        return new(options.Options);
    }
}
