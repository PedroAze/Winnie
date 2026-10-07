using Finance.Domain.Assistente;
using Finance.Infrastructure.Assistente.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Assistente;

public sealed class AssistenteDbContext(DbContextOptions<AssistenteDbContext> options, IPessoaAtual? pessoa = null)
    : IdentityDbContext<UsuarioIdentity, IdentityRole<Guid>, Guid>(options)
{
    public Guid PessoaId => pessoa?.Id ?? Guid.Empty;
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<Instalacao> Instalacoes => Set<Instalacao>();
    public DbSet<Observacao> Observacoes => Set<Observacao>();
    public DbSet<MovimentacaoRegistro> Movimentacoes => Set<MovimentacaoRegistro>();
    public DbSet<ConexaoOpenFinance> ConexoesOpenFinance => Set<ConexaoOpenFinance>();
    public DbSet<ContaOpenFinance> ContasOpenFinance => Set<ContaOpenFinance>();
    public DbSet<TransacaoOpenFinance> TransacoesOpenFinance => Set<TransacaoOpenFinance>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<UsuarioIdentity>().HasIndex(x => x.NormalizedEmail).IsUnique().HasFilter("[NormalizedEmail] IS NOT NULL");
        model.Entity<Pessoa>(e =>
        {
            e.ToTable("Pessoas"); e.HasKey(x => x.Id);
            e.Property(x => x.NomeExibicao).HasMaxLength(100).IsRequired();
            e.HasOne<UsuarioIdentity>().WithOne().HasForeignKey<Pessoa>(x => x.Id).OnDelete(DeleteBehavior.NoAction);
            e.HasQueryFilter(x => x.Id == PessoaId);
        });
        model.Entity<Instalacao>(e =>
        {
            e.Property(x => x.Origens).HasMaxLength(100);
            e.ToTable("Instalacoes"); e.HasKey(x => x.Id); e.HasAlternateKey(x => new { x.Id, x.PessoaId });
            e.HasOne<Pessoa>().WithMany().HasForeignKey(x => x.PessoaId).OnDelete(DeleteBehavior.NoAction);
            e.HasQueryFilter(x => x.PessoaId == PessoaId);
        });
        model.Entity<Observacao>(e =>
        {
            e.ToTable("Observacoes"); e.HasKey(x => x.Id); e.HasAlternateKey(x => new { x.Id, x.PessoaId });
            e.HasIndex(x => new { x.PessoaId, x.InstalacaoId, x.EventoId }).IsUnique();
            e.HasOne<Instalacao>().WithMany().HasForeignKey(x => new { x.InstalacaoId, x.PessoaId })
                .HasPrincipalKey(x => new { x.Id, x.PessoaId }).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.Banco).HasMaxLength(20); e.Property(x => x.Pacote).HasMaxLength(256);
            e.Property(x => x.Hmac).HasMaxLength(128); e.Property(x => x.Estado).HasMaxLength(20);
            e.Property(x => x.Motivo).HasMaxLength(500); e.Property(x => x.Parser).HasMaxLength(100);
            e.Property(x => x.VersaoParser).HasMaxLength(100);
            e.Property<string>("TextoProtegido").HasMaxLength(100000);
            e.Property<byte[]>("Versao").IsRowVersion();
            e.HasQueryFilter(x => x.PessoaId == PessoaId);
        });
        model.Entity<MovimentacaoRegistro>(e =>
        {
            e.ToTable("MovimentacoesPessoais", t =>
            {
                t.HasCheckConstraint("CK_Movimentacao_Valor", "[ValorInteiro] >= 0 AND [ValorInteiro] <= 79228162514264337593543950335 AND [ValorCentavos] <= 99 AND ([ValorInteiro] > 0 OR [ValorCentavos] > 0)");
                t.HasCheckConstraint("CK_Movimentacao_Moeda", "[Moeda] = 'BRL'");
                t.HasCheckConstraint("CK_Movimentacao_Tipo", "[Tipo] IN ('entrada', 'saida')");
            });
            e.HasKey(x => x.Id); e.HasIndex(x => x.ObservacaoId).IsUnique();
            e.HasOne<Observacao>().WithOne().HasForeignKey<MovimentacaoRegistro>(x => new { x.ObservacaoId, x.PessoaId })
                .HasPrincipalKey<Observacao>(x => new { x.Id, x.PessoaId }).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.ValorInteiro).HasPrecision(29, 0); e.Property(x => x.Versao).IsRowVersion();
            e.Property(x => x.Banco).HasMaxLength(20); e.Property(x => x.Tipo).HasMaxLength(10);
            e.Property(x => x.Moeda).HasMaxLength(3); e.Property(x => x.Categoria).HasMaxLength(30);
            e.Property(x => x.Fonte).HasMaxLength(200).UseCollation("Latin1_General_100_BIN2");
            e.Property(x => x.Descricao).HasMaxLength(500); e.Property(x => x.Confirmacao).HasMaxLength(20);
            e.Property(x => x.ProcedenciaData).HasMaxLength(30);
            e.HasQueryFilter(x => x.PessoaId == PessoaId);
        });
        model.Entity<ConexaoOpenFinance>(e =>
        {
            e.ToTable("ConexoesOpenFinance");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.PessoaId, x.ItemId }).IsUnique();
            e.HasOne<Pessoa>().WithMany().HasForeignKey(x => x.PessoaId).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.Provedor).HasMaxLength(30).IsRequired();
            e.Property(x => x.ItemId).HasMaxLength(200).IsRequired().UseCollation("Latin1_General_100_BIN2");
            e.Property(x => x.Instituicao).HasMaxLength(200);
            e.Property(x => x.Estado).HasMaxLength(50).IsRequired();
            e.HasQueryFilter(x => x.PessoaId == PessoaId);
        });
        model.Entity<ContaOpenFinance>(e =>
        {
            e.ToTable("ContasOpenFinance");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ConexaoId, x.AccountId }).IsUnique();
            e.HasOne<Pessoa>().WithMany().HasForeignKey(x => x.PessoaId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<ConexaoOpenFinance>().WithMany().HasForeignKey(x => new { x.ConexaoId, x.PessoaId })
                .HasPrincipalKey(x => new { x.Id, x.PessoaId }).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.AccountId).HasMaxLength(200).IsRequired().UseCollation("Latin1_General_100_BIN2");
            e.Property(x => x.Tipo).HasMaxLength(30).IsRequired();
            e.Property(x => x.Subtipo).HasMaxLength(50);
            e.Property(x => x.Numero).HasMaxLength(100);
            e.Property(x => x.Nome).HasMaxLength(200);
            e.Property(x => x.NomeComercial).HasMaxLength(200);
            e.Property(x => x.Saldo).HasPrecision(19, 4);
            e.Property(x => x.Moeda).HasMaxLength(3);
            e.HasQueryFilter(x => x.PessoaId == PessoaId);
        });
        model.Entity<TransacaoOpenFinance>(e =>
        {
            e.ToTable("TransacoesOpenFinance");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ContaId, x.TransactionId }).IsUnique();
            e.HasOne<Pessoa>().WithMany().HasForeignKey(x => x.PessoaId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne<ContaOpenFinance>().WithMany().HasForeignKey(x => new { x.ContaId, x.PessoaId })
                .HasPrincipalKey(x => new { x.Id, x.PessoaId }).OnDelete(DeleteBehavior.NoAction);
            e.Property(x => x.TransactionId).HasMaxLength(200).IsRequired().UseCollation("Latin1_General_100_BIN2");
            e.Property(x => x.Descricao).HasMaxLength(500).IsRequired();
            e.Property(x => x.Valor).HasPrecision(19, 4);
            e.Property(x => x.Moeda).HasMaxLength(3).IsRequired();
            e.Property(x => x.Estado).HasMaxLength(30);
            e.Property(x => x.Tipo).HasMaxLength(50);
            e.Property(x => x.CategoriaPessoal).HasMaxLength(100);
            e.Property(x => x.DescricaoPessoal).HasMaxLength(500);
            e.Property(x => x.Revisao).HasMaxLength(30).IsRequired();
            e.Property(x => x.ConciliacaoDefinidaPelaPessoa).IsRequired();
            e.HasQueryFilter(x => x.PessoaId == PessoaId);
        });
    }
}
