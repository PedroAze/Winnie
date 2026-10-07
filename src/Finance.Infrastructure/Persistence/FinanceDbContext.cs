using Microsoft.EntityFrameworkCore;
namespace Finance.Infrastructure.Persistence;
public sealed class FinanceDbContext : DbContext
{
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options)
    {
        Database.AutoTransactionBehavior = AutoTransactionBehavior.Always;
    }
    public DbSet<ContaRegistro> Contas => Set<ContaRegistro>();
    public DbSet<MovimentacaoRegistro> Movimentacoes => Set<MovimentacaoRegistro>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ContaRegistroConfiguration());
        modelBuilder.ApplyConfiguration(new MovimentacaoRegistroConfiguration());
    }
}
