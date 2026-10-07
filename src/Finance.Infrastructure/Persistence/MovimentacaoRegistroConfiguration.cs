using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Finance.Infrastructure.Persistence;
public sealed class MovimentacaoRegistroConfiguration : IEntityTypeConfiguration<MovimentacaoRegistro>
{
    public void Configure(EntityTypeBuilder<MovimentacaoRegistro> b)
    {
        b.ToTable("Movimentacoes", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Movimentacoes_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'");
            t.HasCheckConstraint("CK_Movimentacoes_Sequencia", "[Sequencia] > 0");
            t.HasCheckConstraint("CK_Movimentacoes_Tipo", "[Tipo] IN (1,2)");
            t.HasCheckConstraint("CK_Movimentacoes_ValorPositivo", "[ValorInteiro] > 0 OR [ValorCentavos] > 0");
            foreach (var nome in new[] { "Valor", "SaldoResultante" })
                t.HasCheckConstraint("CK_Movimentacoes_" + nome,
                    $"[{nome}Inteiro] >= 0 AND [{nome}Inteiro] <= 79228162514264337593543950335 AND [{nome}Centavos] <= 99 AND ([{nome}Inteiro] < 79228162514264337593543950335 OR [{nome}Centavos] = 0)");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.HasOne<ContaRegistro>().WithMany().HasForeignKey(x => x.ContaId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.ContaId, x.Sequencia }).IsUnique();
        b.Property(x => x.ValorInteiro).HasPrecision(29, 0);
        b.Property(x => x.SaldoResultanteInteiro).HasPrecision(29, 0);
        b.Property(x => x.OcorridaEm).HasColumnType("datetimeoffset(7)");
    }
}
