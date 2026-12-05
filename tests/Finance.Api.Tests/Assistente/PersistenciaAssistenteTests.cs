using Finance.Infrastructure.Assistente;

namespace Finance.Api.Tests.Assistente;

public sealed class PersistenciaAssistenteTests
{
    [Fact]
    public void UsaSqlServerQuandoOProvedorNaoFoiInformado()
    {
        var persistencia = ConfiguracaoPersistenciaAssistente.Criar(
            "Server=.\\SQLEXPRESS;Database=FinanceAssistente;Integrated Security=True", null);

        Assert.Equal(ProvedorBancoAssistente.SqlServer, persistencia.Provedor);
        Assert.Equal("FinanceAssistente", persistencia.NomeBanco);
    }

    [Fact]
    public void AceitaPostgreSqlSomenteQuandoConfiguradoExplicitamente()
    {
        var persistencia = ConfiguracaoPersistenciaAssistente.Criar(
            "Host=localhost;Port=5432;Database=finance_assistente;Username=finance_local;Password=teste", "PostgreSql");

        Assert.Equal(ProvedorBancoAssistente.PostgreSql, persistencia.Provedor);
        Assert.Equal("finance_assistente", persistencia.NomeBanco);
    }

    [Fact]
    public void RejeitaNomeDeProvedorDesconhecido()
    {
        Assert.Throws<InvalidOperationException>(() => ConfiguracaoPersistenciaAssistente.Criar(
            "Host=localhost;Database=finance_assistente;Username=finance_local;Password=teste", "OutroBanco"));
    }
}
