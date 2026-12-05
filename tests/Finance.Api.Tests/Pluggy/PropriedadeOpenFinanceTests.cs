using Finance.Infrastructure.Assistente;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.Options;

namespace Finance.Api.Tests.Pluggy;

public sealed class PropriedadeOpenFinanceTests
{
    private sealed record Pessoa(Guid Id) : IPessoaAtual;

    [Fact]
    public async Task ListaSomenteItensDoUsuarioSemExporTotalAlheio()
    {
        var pessoa = new Pessoa(Guid.NewGuid());
        var fake = new PluggyFake();
        fake.Items.Add(new("meu", null, null, null, pessoa.Id.ToString()));
        fake.Items.Add(new("outro", null, null, null, Guid.NewGuid().ToString()));
        fake.Items.Add(new("sem-dono", null, null, null));
        var regra = new PropriedadeOpenFinance(Options.Create(new PluggyOptions()), pessoa);
        var result = await new OpenFinanceService(fake, pessoa, regra).ConsultarConexoesAsync(default);
        Assert.Equal(1, result.Total);
        Assert.Equal("meu", Assert.Single(result.Connections).Id);
    }

    [Fact]
    public void LegadoExigeVinculoAdministrativoESemSubstituirDonoDoProvedor()
    {
        var pessoa = new Pessoa(Guid.NewGuid());
        var options = new PluggyOptions();
        options.ProprietariosLegados["legado"] = pessoa.Id;
        var regra = new PropriedadeOpenFinance(Options.Create(options), pessoa);
        Assert.True(regra.PertenceAPessoa(new("legado", null, null, null)));
        Assert.False(regra.PertenceAPessoa(new("desconhecido", null, null, null)));
        Assert.False(regra.PertenceAPessoa(new("legado", null, null, null, Guid.NewGuid().ToString())));
        Assert.False(new PropriedadeOpenFinance(Options.Create(options), new Pessoa(Guid.Empty))
            .PertenceAPessoa(new("legado", null, null, null)));
    }

    [Fact]
    public async Task LeMaisDeVintePaginasEAceitaPaginaVaziaComContinuacao()
    {
        var calls = 0;
        var fake = new PluggyFake { Transactions = (_, cursor) =>
        {
            var page = cursor is null ? 0 : int.Parse(cursor);
            calls++;
            return new(0, [], page < 24 ? (page + 1).ToString() : null);
        }};
        await foreach (var _ in LeitorTransacoesPluggy.LerTodasAsync(fake, "conta", default)) { }
        Assert.Equal(25, calls);
    }

    [Fact]
    public async Task CursorRepetidoFalhaSemLoopInfinito()
    {
        var fake = new PluggyFake { Transactions = (_, _) => new(0, [], "repetido") };
        await Assert.ThrowsAsync<PluggyDependencyException>(async () =>
        {
            await foreach (var _ in LeitorTransacoesPluggy.LerTodasAsync(fake, "conta", default)) { }
        });
    }
}
