namespace Finance.Api.Tests;
public class IsolamentoBancoTests
{
    [Fact]
    public void RejeitaBancoManualEConfiguracaoAusente()
    {
        Assert.Throws<InvalidOperationException>(() => SqlServerFixture.ValidarConexaoAdministrativa(
            "Server=.\\SQLEXPRESS;Database=FinanceEstudos;Integrated Security=True"));
        Assert.Throws<InvalidOperationException>(() => SqlServerFixture.ValidarConexaoAdministrativa(null));
    }
    [Fact]
    public void LimpezaPreservaBancoDeOutraFixture()
    {
        using var sentinela = new SqlServerFixture();
        using (var outra = new SqlServerFixture())
        {
            Assert.Throws<InvalidOperationException>(() => outra.ValidarPropriedade(sentinela.DatabaseName));
            Assert.Throws<InvalidOperationException>(() => outra.ValidarPropriedade("FinanceEstudos"));
        }
        using var db = sentinela.Context();
        Assert.True(db.Database.CanConnect());
        Assert.Empty(db.Contas);
    }
}
