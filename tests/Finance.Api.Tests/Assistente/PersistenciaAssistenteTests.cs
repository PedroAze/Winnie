using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Tests.Assistente;

public sealed class PersistenciaAssistenteTests
{
    private const string PostgreSql = "Host=localhost;Port=5432;Database=finance_assistente;Username=finance_local;Password=teste";

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("PostgreSql")]
    public void UsaPostgreSqlComOuSemProvedorDeclarado(string? provedor)
    {
        var persistencia = AssistantDatabaseConfiguration.Create(PostgreSql, provedor);

        Assert.Equal("finance_assistente", persistencia.DatabaseName);
    }

    // Uma configuração antiga apontando para o SQL Server não pode ser ignorada em silêncio.
    [Fact]
    public void ConfiguracaoAntigaComSqlServerFalhaExplicandoOQueMudou()
    {
        var erro = Assert.Throws<InvalidOperationException>(() => AssistantDatabaseConfiguration.Create(
            "Server=.\\SQLEXPRESS;Database=FinanceAssistente;Integrated Security=True", "SqlServer"));

        Assert.Contains("only PostgreSQL", erro.Message);
    }

    [Fact]
    public void RejeitaNomeDeProvedorDesconhecido()
    {
        Assert.Throws<InvalidOperationException>(() => AssistantDatabaseConfiguration.Create(PostgreSql, "OutroBanco"));
    }

    [Theory]
    [InlineData("postgres")]
    [InlineData("template1")]
    [InlineData("FinanceEstudos")]
    public void RecusaBancoReservadoOuDoLaboratorio(string banco)
    {
        Assert.Throws<InvalidOperationException>(() => AssistantDatabaseConfiguration.Create(
            $"Host=localhost;Database={banco};Username=x;Password=x", null));
    }

    // O banco pessoal já tem esta migration aplicada; trocar o ID faria o EF tentar recriar tudo.
    [Fact]
    public void HistoricoDeMigrationsMantemOIdJaAplicadoNosBancosExistentes()
    {
        using var db = new AssistantDbContext(new DbContextOptionsBuilder<AssistantDbContext>()
            .UseNpgsql("Host=localhost;Database=finance_verificacao").Options);

        var migrations = db.Database.GetMigrations();

        Assert.Equal("20261023141750_CriarAssistentePostgreSql", migrations.First());
    }
}
