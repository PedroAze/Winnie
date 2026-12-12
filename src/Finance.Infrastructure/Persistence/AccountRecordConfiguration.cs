using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Finance.Infrastructure.Persistence;
public sealed class AccountRecordConfiguration : IEntityTypeConfiguration<AccountRecord>
{
    public void Configure(EntityTypeBuilder<AccountRecord> builder)
    {
        builder.ToTable("Contas", "dbo", table =>
        {
            table.HasCheckConstraint("CK_Contas_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'");
            table.HasCheckConstraint("CK_Contas_Inteiro", "[SaldoInteiro] >= 0 AND [SaldoInteiro] <= 79228162514264337593543950335");
            table.HasCheckConstraint("CK_Contas_Centavos", "[SaldoCentavos] <= 99");
            table.HasCheckConstraint("CK_Contas_Maximo", "[SaldoInteiro] < 79228162514264337593543950335 OR [SaldoCentavos] = 0");
        });
        builder.ToTable("Contas", "dbo", table => {
            table.HasCheckConstraint("CK_Contas_Referencia", "[SaldoReferenciaInteiro] >= 0 AND [SaldoReferenciaInteiro] <= 79228162514264337593543950335 AND [SaldoReferenciaCentavos] <= 99 AND ([SaldoReferenciaInteiro] < 79228162514264337593543950335 OR [SaldoReferenciaCentavos] = 0)");
            table.HasCheckConstraint("CK_Contas_Sequencia", "[UltimaSequencia] >= 0");
        });
        builder.Property(x => x.ReferenceBalanceWhole).HasPrecision(29, 0);
        builder.Property(x => x.TrackingStartedAt).HasColumnType("datetimeoffset(7)");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Holder).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.BalanceWhole).HasPrecision(29, 0);
        builder.Property(x => x.BalanceCents).HasColumnType("tinyint");
        builder.Property(x => x.Version).IsRowVersion();
        // Temporary: keeps the old column names until the rename migration.
        builder.Property(x => x.Holder).HasColumnName("Titular");
        builder.Property(x => x.BalanceWhole).HasColumnName("SaldoInteiro");
        builder.Property(x => x.BalanceCents).HasColumnName("SaldoCentavos");
        builder.Property(x => x.Version).HasColumnName("Versao");
        builder.Property(x => x.ReferenceBalanceWhole).HasColumnName("SaldoReferenciaInteiro");
        builder.Property(x => x.ReferenceBalanceCents).HasColumnName("SaldoReferenciaCentavos");
        builder.Property(x => x.TrackingStartedAt).HasColumnName("InicioAcompanhamento");
        builder.Property(x => x.PartialHistory).HasColumnName("HistoricoParcial");
        builder.Property(x => x.LastSequence).HasColumnName("UltimaSequencia");
    }
}
