using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Finance.Infrastructure.Persistence;
public sealed class MovementRecordConfiguration : IEntityTypeConfiguration<MovementRecord>
{
    public void Configure(EntityTypeBuilder<MovementRecord> b)
    {
        b.ToTable("Movimentacoes", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Movimentacoes_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'");
            t.HasCheckConstraint("CK_Movimentacoes_Sequencia", "[Sequencia] > 0");
            t.HasCheckConstraint("CK_Movimentacoes_Tipo", "[Tipo] IN (1,2)");
            t.HasCheckConstraint("CK_Movimentacoes_ValorPositivo", "[ValorInteiro] > 0 OR [ValorCentavos] > 0");
            foreach (var name in new[] { "Valor", "SaldoResultante" })
                t.HasCheckConstraint("CK_Movimentacoes_" + name,
                    $"[{name}Inteiro] >= 0 AND [{name}Inteiro] <= 79228162514264337593543950335 AND [{name}Centavos] <= 99 AND ([{name}Inteiro] < 79228162514264337593543950335 OR [{name}Centavos] = 0)");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.HasOne<AccountRecord>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.AccountId, x.Sequence }).IsUnique();
        b.Property(x => x.AmountWhole).HasPrecision(29, 0);
        b.Property(x => x.ResultingBalanceWhole).HasPrecision(29, 0);
        b.Property(x => x.OccurredAt).HasColumnType("datetimeoffset(7)");
        // Temporary: keeps the old column names until the rename migration.
        b.Property(x => x.AccountId).HasColumnName("ContaId");
        b.Property(x => x.Sequence).HasColumnName("Sequencia");
        b.Property(x => x.Type).HasColumnName("Tipo");
        b.Property(x => x.AmountWhole).HasColumnName("ValorInteiro");
        b.Property(x => x.AmountCents).HasColumnName("ValorCentavos");
        b.Property(x => x.ResultingBalanceWhole).HasColumnName("SaldoResultanteInteiro");
        b.Property(x => x.ResultingBalanceCents).HasColumnName("SaldoResultanteCentavos");
        b.Property(x => x.OccurredAt).HasColumnName("OcorridaEm");
    }
}
