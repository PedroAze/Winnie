using System.Net;
using Npgsql;

namespace Finance.Api.Tests.Assistente;

public class FixturePessoalTests
{
    [Fact]
    public async Task BancoProprioNaoUsaSchemaAntigoNemPermiteLimparOutroCatalogo()
    {
        using var banco = new AssistenteFixture(migrar: false);
        Assert.Throws<InvalidOperationException>(() => banco.ValidarPropriedade("FinanceEstudos"));
        Assert.Throws<InvalidOperationException>(() => banco.ValidarPropriedade("FinanceAssistente"));
        Assert.NotEqual(banco.PessoaA.Email, banco.PessoaB.Email);
        using var connection = new NpgsqlConnection(banco.ConnectionString);
        await connection.OpenAsync();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public'";
        Assert.Equal(0L, (long)(await command.ExecuteScalarAsync())!);
        using var api = new ApiAssistenteCenario(banco);
        Assert.Equal(HttpStatusCode.NotFound, (await api.Client.GetAsync("/api/contas")).StatusCode);
    }

    [Fact]
    public async Task CaixaDeEmailERelogioNaoMisturamCenarios()
    {
        var first = new CaixaEmailTeste();
        var second = new CaixaEmailTeste();
        var sender = new EmailSenderTeste<object>(first);
        await sender.SendConfirmationLinkAsync(new object(), "a@example.test", "https://example.test/confirmacao");
        Assert.Single(first.Ler("a@example.test", "confirmacao"));
        Assert.Empty(first.Ler("b@example.test", "confirmacao"));
        Assert.Empty(second.Ler("a@example.test", "confirmacao"));
        var clock = new RelogioTeste();
        var other = new RelogioTeste();
        clock.Avancar(TimeSpan.FromMinutes(31));
        Assert.Equal(TimeSpan.FromMinutes(31), clock.GetUtcNow() - other.GetUtcNow());
    }
}
