using System.Net;
using System.Text.Json;
using Finance.Api.Tests.Assistente;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Pluggy;

public sealed class TransacoesDaContaTests
{
    private const string Rota = "/api/assistente/open-finance";

    [Fact]
    public async Task PaginasCobremTodasAsTransacoesSemRepetirMesmoComDatasIguais()
    {
        using var banco = new AssistenteFixture();
        var (api, ana, conta) = await PrepararAsync(banco);
        using var _ = api;
        // 120 transações, 10 por dia: datas repetidas obrigam um desempate estável entre páginas.
        var inicio = new DateTimeOffset(2026, 11, 1, 12, 0, 0, TimeSpan.Zero);
        await using (var db = banco.Context())
        {
            for (var i = 0; i < 120; i++)
                db.OpenFinanceTransactions.Add(new OpenFinanceTransaction(Guid.NewGuid(), conta.PersonId, conta.Id, $"t-{i:000}",
                    inicio.AddDays(i / 10), $"COMPRA {i}", -1m, "BRL", "POSTED", "DEBIT", DateTimeOffset.UtcNow));
            await db.SaveChangesAsync();
        }

        var primeira = await PaginaAsync(ana, conta.Id, 1);
        Assert.Equal(120, primeira.GetProperty("total").GetInt32());
        Assert.Equal(50, primeira.GetProperty("transacoes").GetArrayLength());
        Assert.False(primeira.GetProperty("temPaginaAnterior").GetBoolean());
        Assert.True(primeira.GetProperty("temProximaPagina").GetBoolean());
        Assert.Equal(inicio.AddDays(11), primeira.GetProperty("transacoes")[0].GetProperty("data").GetDateTimeOffset());

        var ultima = await PaginaAsync(ana, conta.Id, 3);
        Assert.Equal(20, ultima.GetProperty("transacoes").GetArrayLength());
        Assert.True(ultima.GetProperty("temPaginaAnterior").GetBoolean());
        Assert.False(ultima.GetProperty("temProximaPagina").GetBoolean());

        var ids = new List<string>();
        foreach (var pagina in new[] { primeira, await PaginaAsync(ana, conta.Id, 2), ultima })
            ids.AddRange(pagina.GetProperty("transacoes").EnumerateArray().Select(x => x.GetProperty("transactionId").GetString()!));
        Assert.Equal(120, ids.Distinct().Count());
    }

    [Fact]
    public async Task SemPaginaInformadaDevolveAPrimeira()
    {
        using var banco = new AssistenteFixture();
        var (api, ana, conta) = await PrepararAsync(banco);
        using var _ = api;

        var resposta = await ana.GetAsync($"{Rota}/contas/{conta.Id}/transacoes");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var dados = JsonDocument.Parse(await resposta.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal(1, dados.GetProperty("pagina").GetInt32());
        Assert.Equal(0, dados.GetProperty("total").GetInt32());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10_001)]
    public async Task PaginaForaDoIntervaloEhDadoInvalido(int pagina)
    {
        using var banco = new AssistenteFixture();
        var (api, ana, conta) = await PrepararAsync(banco);
        using var _ = api;

        var resposta = await ana.GetAsync($"{Rota}/contas/{conta.Id}/transacoes?pagina={pagina}");

        Assert.Equal((HttpStatusCode)422, resposta.StatusCode);
        Assert.Equal("dados_invalidos", await CodigoAsync(resposta));
    }

    private static async Task<(ApiAssistenteCenario Api, HttpClient Ana, OpenFinanceAccount Conta)> PrepararAsync(AssistenteFixture banco)
    {
        var fake = new PluggyFake();
        var api = new ApiAssistenteCenario(banco, services =>
        {
            services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
        });
        var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        await using var db = banco.Context();
        var conta = await ContasOpenFinanceDeTeste.CriarAsync(db, fake, banco.PessoaA.Email, "item-ana", "account-ana");
        return (api, ana, conta);
    }

    private static async Task<JsonElement> PaginaAsync(HttpClient cliente, Guid contaId, int pagina)
    {
        var resposta = await cliente.GetAsync($"{Rota}/contas/{contaId}/transacoes?pagina={pagina}");
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return JsonDocument.Parse(await resposta.Content.ReadAsStringAsync()).RootElement;
    }

    private static async Task<string?> CodigoAsync(HttpResponseMessage resposta)
        => JsonDocument.Parse(await resposta.Content.ReadAsStringAsync()).RootElement.GetProperty("codigo").GetString();
}
