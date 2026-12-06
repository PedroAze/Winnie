using Finance.Infrastructure.Assistente;

namespace Finance.Api.Tests.Assistente;

public sealed class PersistenciaAssistenteTests
{
    private const string PostgreSql = "Host=localhost;Port=5432;Database=finance_assistente;Username=finance_local;Password=teste";
    private const string SqlServer = "Server=.\\SQLEXPRESS;Database=FinanceAssistente;Integrated Security=True";

    // PostgreSQL é o banco do assistente desde 23/10/2026 (local e Oracle); sem
    // configuração, um ambiente novo não pode cair no SQL Server antigo.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void UsaPostgreSqlQuandoOProvedorNaoFoiInformado(string? provedor)
    {
        var persistencia = ConfiguracaoPersistenciaAssistente.Criar(PostgreSql, provedor);

        Assert.Equal(ProvedorBancoAssistente.PostgreSql, persistencia.Provedor);
        Assert.Equal("finance_assistente", persistencia.NomeBanco);
    }

    [Fact]
    public void AceitaSqlServerSomenteQuandoConfiguradoExplicitamente()
    {
        var persistencia = ConfiguracaoPersistenciaAssistente.Criar(SqlServer, "SqlServer");

        Assert.Equal(ProvedorBancoAssistente.SqlServer, persistencia.Provedor);
        Assert.Equal("FinanceAssistente", persistencia.NomeBanco);
    }

    [Fact]
    public void RejeitaNomeDeProvedorDesconhecido()
    {
        Assert.Throws<InvalidOperationException>(() => ConfiguracaoPersistenciaAssistente.Criar(PostgreSql, "OutroBanco"));
    }

    // As migrations do SQL Server (Assistente/Migrations) só podem ser geradas com
    // SQL Server declarado; com o padrão PostgreSQL, sairia SQL de outro banco na pasta errada.
    [Theory]
    [InlineData(null)]
    [InlineData("PostgreSql")]
    public void MigrationsSqlServerExigemProvedorSqlServerDeclarado(string? provedor)
    {
        var persistencia = ConfiguracaoPersistenciaAssistente.Criar(PostgreSql, provedor);

        var erro = Assert.Throws<InvalidOperationException>(
            () => AssistenteDbContextFactory.ValidarProvedor(persistencia));
        Assert.Contains("Assistente__Banco__Provedor=SqlServer", erro.Message);
    }
}
