using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Finance.Infrastructure.Persistence;
public sealed class AccountRecordConfiguration : IEntityTypeConfiguration<AccountRecord>
{
    public void Configure(EntityTypeBuilder<AccountRecord> builder)
    {
        builder.ToTable("Accounts", "dbo", table =>
        {
            table.HasCheckConstraint("CK_Accounts_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'");
            table.HasCheckConstraint("CK_Accounts_Whole", "[BalanceWhole] >= 0 AND [BalanceWhole] <= 79228162514264337593543950335");
            table.HasCheckConstraint("CK_Accounts_Cents", "[BalanceCents] <= 99");
            table.HasCheckConstraint("CK_Accounts_Max", "[BalanceWhole] < 79228162514264337593543950335 OR [BalanceCents] = 0");
            table.HasCheckConstraint("CK_Accounts_Reference", "[ReferenceBalanceWhole] >= 0 AND [ReferenceBalanceWhole] <= 79228162514264337593543950335 AND [ReferenceBalanceCents] <= 99 AND ([ReferenceBalanceWhole] < 79228162514264337593543950335 OR [ReferenceBalanceCents] = 0)");
            table.HasCheckConstraint("CK_Accounts_Sequence", "[LastSequence] >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Holder).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.BalanceWhole).HasPrecision(29, 0);
        builder.Property(x => x.BalanceCents).HasColumnType("tinyint");
        builder.Property(x => x.ReferenceBalanceWhole).HasPrecision(29, 0);
        builder.Property(x => x.TrackingStartedAt).HasColumnType("datetimeoffset(7)");
        builder.Property(x => x.Version).IsRowVersion();
    }
}
