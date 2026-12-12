using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace Finance.Infrastructure.Assistant;

public sealed class AssistantDbContext(DbContextOptions<AssistantDbContext> options, ICurrentPerson? person = null)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    // Every personal entity is filtered by this id, so a query never sees another person's rows.
    public Guid CurrentPersonId => person?.Id ?? Guid.Empty;
    public DbSet<Person> People => Set<Person>();
    public DbSet<Installation> Installations => Set<Installation>();
    public DbSet<CapturedNotification> CapturedNotifications => Set<CapturedNotification>();
    public DbSet<PersonalTransactionRecord> PersonalTransactions => Set<PersonalTransactionRecord>();
    public DbSet<OpenFinanceConnection> OpenFinanceConnections => Set<OpenFinanceConnection>();
    public DbSet<OpenFinanceAccount> OpenFinanceAccounts => Set<OpenFinanceAccount>();
    public DbSet<OpenFinanceTransaction> OpenFinanceTransactions => Set<OpenFinanceTransaction>();
    public DbSet<CnpjCompany> CnpjCompanies => Set<CnpjCompany>();
    public DbSet<MerchantCategoryRule> MerchantCategoryRules => Set<MerchantCategoryRule>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<ApplicationUser>().HasIndex(x => x.NormalizedEmail).IsUnique()
            .HasFilter("\"NormalizedEmail\" IS NOT NULL");
        model.Entity<Person>(e =>
        {
            e.ToTable("People"); e.HasKey(x => x.Id);
            e.Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
            e.HasOne<ApplicationUser>().WithOne().HasForeignKey<Person>(x => x.Id).OnDelete(DeleteBehavior.NoAction);
            e.HasQueryFilter(x => x.Id == CurrentPersonId);
        });
        model.Entity<Installation>(e =>
        {
            e.Property(x => x.Sources).HasMaxLength(100);
            e.ToTable("Installations"); e.HasKey(x => x.Id); e.HasAlternateKey(x => new { x.Id, x.PersonId });
            e.HasOne<Person>().WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.NoAction);
            e.HasQueryFilter(x => x.PersonId == CurrentPersonId);
        });
        model.Entity<CapturedNotification>(e =>
        {
            e.ToTable("CapturedNotifications"); e.HasKey(x => x.Id); e.HasAlternateKey(x => new { x.Id, x.PersonId });
            e.HasIndex(x => new { x.PersonId, x.InstallationId, x.EventId }).IsUnique();
            e.HasOne<Installation>().WithMany().HasForeignKey(x => new { x.InstallationId, x.PersonId })
                .HasPrincipalKey(x => new { x.Id, x.PersonId }).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.Bank).HasMaxLength(20); e.Property(x => x.PackageName).HasMaxLength(256);
            // PostgreSQL requires UTC in timestamptz. The local date is already kept in
            // LocalReceivedDate, so the instant can be stored unambiguously.
            e.Property(x => x.FirstReceivedAt).HasConversion(
                value => value.ToUniversalTime(),
                value => value);
            e.Property(x => x.Hmac).HasMaxLength(128); e.Property(x => x.Status).HasMaxLength(20);
            e.Property(x => x.Reason).HasMaxLength(500); e.Property(x => x.Parser).HasMaxLength(100);
            e.Property(x => x.ParserVersion).HasMaxLength(100);
            e.Property<string>("ProtectedText").HasMaxLength(100000);
            e.Property<byte[]>("Version").IsConcurrencyToken();
            e.HasQueryFilter(x => x.PersonId == CurrentPersonId);
        });
        model.Entity<PersonalTransactionRecord>(e =>
        {
            e.ToTable("PersonalTransactions", t =>
            {
                t.HasCheckConstraint("CK_PersonalTransaction_Amount", "\"AmountWhole\" >= 0 AND \"AmountWhole\" <= 79228162514264337593543950335 AND \"AmountCents\" <= 99 AND (\"AmountWhole\" > 0 OR \"AmountCents\" > 0)");
                t.HasCheckConstraint("CK_PersonalTransaction_Currency", "\"Currency\" = 'BRL'");
                t.HasCheckConstraint("CK_PersonalTransaction_Type", "\"Type\" IN ('inflow', 'outflow')");
            });
            e.HasKey(x => x.Id); e.HasIndex(x => x.NotificationId).IsUnique();
            e.HasOne<CapturedNotification>().WithOne().HasForeignKey<PersonalTransactionRecord>(x => new { x.NotificationId, x.PersonId })
                .HasPrincipalKey<CapturedNotification>(x => new { x.Id, x.PersonId }).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.AmountWhole).HasPrecision(29, 0);
            e.Property(x => x.Version).IsConcurrencyToken();
            e.Property(x => x.Bank).HasMaxLength(20); e.Property(x => x.Type).HasMaxLength(10);
            e.Property(x => x.Currency).HasMaxLength(3); e.Property(x => x.Category).HasMaxLength(30);
            e.Property(x => x.Source).HasMaxLength(200);
            e.Property(x => x.Description).HasMaxLength(500); e.Property(x => x.Confirmation).HasMaxLength(20);
            e.Property(x => x.DateSource).HasMaxLength(30);
            e.HasQueryFilter(x => x.PersonId == CurrentPersonId);
        });
        model.Entity<OpenFinanceConnection>(e =>
        {
            e.ToTable("OpenFinanceConnections");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.PersonId, x.ProviderItemId }).IsUnique();
            e.HasOne<Person>().WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.Provider).HasMaxLength(30).IsRequired();
            e.Property(x => x.ProviderItemId).HasMaxLength(200).IsRequired();
            e.Property<string>(x => x.Institution).HasMaxLength(200);
            e.Property(x => x.Status).HasMaxLength(50).IsRequired();
            e.HasQueryFilter(x => x.PersonId == CurrentPersonId);
        });
        model.Entity<OpenFinanceAccount>(e =>
        {
            e.ToTable("OpenFinanceAccounts");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ConnectionId, x.ProviderAccountId }).IsUnique();
            e.HasOne<Person>().WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<OpenFinanceConnection>().WithMany().HasForeignKey(x => new { x.ConnectionId, x.PersonId })
                .HasPrincipalKey(x => new { x.Id, x.PersonId }).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.ProviderAccountId).HasMaxLength(200).IsRequired();
            e.Property(x => x.Type).HasMaxLength(30).IsRequired();
            e.Property(x => x.Subtype).HasMaxLength(50);
            e.Property(x => x.Number).HasMaxLength(100);
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.MarketingName).HasMaxLength(200);
            e.Property(x => x.Balance).HasPrecision(19, 4);
            e.Property(x => x.Currency).HasMaxLength(3);
            e.HasQueryFilter(x => x.PersonId == CurrentPersonId);
        });
        model.Entity<OpenFinanceTransaction>(e =>
        {
            e.ToTable("OpenFinanceTransactions");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.AccountId, x.ProviderTransactionId }).IsUnique();
            e.HasOne<Person>().WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<OpenFinanceAccount>().WithMany().HasForeignKey(x => new { x.AccountId, x.PersonId })
                .HasPrincipalKey(x => new { x.Id, x.PersonId }).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.ProviderTransactionId).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(500).IsRequired();
            e.Property(x => x.Amount).HasPrecision(19, 4);
            e.Property(x => x.SignedAmount).HasPrecision(19, 4);
            e.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.Type).HasMaxLength(50);
            e.Property(x => x.PersonalCategory).HasMaxLength(100);
            e.Property(x => x.PersonalDescription).HasMaxLength(500);
            e.Property(x => x.Review).HasMaxLength(30).IsRequired();
            e.Property(x => x.ReconciliationSetByPerson).IsRequired();
            e.HasQueryFilter(x => x.PersonId == CurrentPersonId);
        });
        model.Entity<CnpjCompany>(e =>
        {
            e.ToTable("CnpjCompanies"); e.HasKey(x => x.Cnpj);
            e.Property(x => x.Cnpj).HasMaxLength(14); e.Property(x => x.TradeName).HasMaxLength(200);
            e.Property(x => x.LegalName).HasMaxLength(300); e.Property(x => x.Activity).HasMaxLength(300);
        });
        model.Entity<MerchantCategoryRule>(e =>
        {
            e.ToTable("MerchantCategoryRules"); e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.PersonId, x.MerchantKey }).IsUnique();
            e.Property(x => x.MerchantKey).HasMaxLength(300).IsRequired();
            e.Property(x => x.Category).HasMaxLength(100).IsRequired();
            e.HasQueryFilter(x => x.PersonId == CurrentPersonId);
        });
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AssignNewVersions();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        AssignNewVersions();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    // PostgreSQL has no rowversion column: every write gets a new random version, which the
    // concurrency token compares on the next update (optimistic concurrency for reviews).
    private void AssignNewVersions()
    {
        foreach (var entry in ChangeTracker.Entries<PersonalTransactionRecord>()
                     .Where(x => x.State is EntityState.Added or EntityState.Modified))
            entry.Entity.Version = RandomNumberGenerator.GetBytes(8);

        foreach (var entry in ChangeTracker.Entries<CapturedNotification>()
                     .Where(x => x.State is EntityState.Added or EntityState.Modified))
            entry.Property<byte[]>("Version").CurrentValue = RandomNumberGenerator.GetBytes(8);
    }
}
