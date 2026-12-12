using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Finance.Infrastructure.Persistence;
public sealed class MovementRecordConfiguration : IEntityTypeConfiguration<MovementRecord>
{
    public void Configure(EntityTypeBuilder<MovementRecord> b)
    {
        b.ToTable("Movements", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Movements_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'");
            t.HasCheckConstraint("CK_Movements_Sequence", "[Sequence] > 0");
            t.HasCheckConstraint("CK_Movements_Type", "[Type] IN (1,2)");
            t.HasCheckConstraint("CK_Movements_PositiveAmount", "[AmountWhole] > 0 OR [AmountCents] > 0");
            foreach (var name in new[] { "Amount", "ResultingBalance" })
                t.HasCheckConstraint("CK_Movements_" + name,
                    $"[{name}Whole] >= 0 AND [{name}Whole] <= 79228162514264337593543950335 AND [{name}Cents] <= 99 AND ([{name}Whole] < 79228162514264337593543950335 OR [{name}Cents] = 0)");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.HasOne<AccountRecord>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.AccountId, x.Sequence }).IsUnique();
        b.Property(x => x.AmountWhole).HasPrecision(29, 0);
        b.Property(x => x.ResultingBalanceWhole).HasPrecision(29, 0);
        b.Property(x => x.OccurredAt).HasColumnType("datetimeoffset(7)");
    }
}
