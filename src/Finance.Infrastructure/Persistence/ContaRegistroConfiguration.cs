using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Finance.Infrastructure.Persistence;
public sealed class ContaRegistroConfiguration : IEntityTypeConfiguration<ContaRegistro>
{
    public void Configure(EntityTypeBuilder<ContaRegistro> builder)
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
        builder.Property(x => x.SaldoReferenciaInteiro).HasPrecision(29, 0);
        builder.Property(x => x.InicioAcompanhamento).HasColumnType("datetimeoffset(7)");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Titular).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.SaldoInteiro).HasPrecision(29, 0);
        builder.Property(x => x.SaldoCentavos).HasColumnType("tinyint");
        builder.Property(x => x.Versao).IsRowVersion();
    }
}
