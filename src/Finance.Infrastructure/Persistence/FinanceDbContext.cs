using Microsoft.EntityFrameworkCore;
namespace Finance.Infrastructure.Persistence;
public sealed class FinanceDbContext : DbContext
{
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options)
    {
        Database.AutoTransactionBehavior = AutoTransactionBehavior.Always;
    }
    public DbSet<AccountRecord> Accounts => Set<AccountRecord>();
    public DbSet<MovementRecord> Movements => Set<MovementRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AccountRecordConfiguration());
        modelBuilder.ApplyConfiguration(new MovementRecordConfiguration());
    }
}
