using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.Api.Tests.Assistente;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistente;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Api.Tests.Pluggy;

/// <summary>
/// Cenário com as convenções reais do Pluggy (spec 019): na conta, DEBIT negativo e CREDIT
/// positivo; no cartão, compra é DEBIT positivo e o pagamento recebido é CREDIT negativo.
/// </summary>
public sealed class ConciliacaoTests
{
    private const string Rota = "/api/assistente/open-finance";
    private const string Setembro = "dataInicial=2026-09-01&dataFinal=2026-09-30";

    private static readonly Dictionary<string, (string Id, int Dia, string Descricao, decimal Valor, string Tipo)[]> Extratos = new()
    {
        ["acc-a"] =
        [
            ("a1", 1, "SALARIO EMPRESA X", 5000m, "CREDIT"),
            ("a2", 2, "TRANSF ENVIADA CONTA B", -1000m, "DEBIT"),
            ("a3", 5, "SUPERMERCADO BOM", -200m, "DEBIT"),
            ("a4", 10, "PAGAMENTO FATURA CARTAO", -300m, "DEBIT"),
        ],
        ["acc-b"] = [("b1", 2, "TRANSF RECEBIDA CONTA A", 1000m, "CREDIT")],
        // Cenário de ordem: os 400 empatam entre a conta Y e o cartão Z (mesmo dia); os 700
        // chegam na conta Y dois dias depois, mas no cartão Z no mesmo dia, que é o mais próximo.
        ["acc-x"] = [("x1", 15, "TRANSF ENVIADA", -400m, "DEBIT"), ("x2", 20, "PAGAMENTO FATURA", -700m, "DEBIT")],
        ["acc-y"] = [("y1", 15, "TRANSF RECEBIDA", 400m, "CREDIT"), ("y2", 22, "TRANSF RECEBIDA", 700m, "CREDIT")],
        ["acc-z"] = [("z1", 15, "PAGAMENTO RECEBIDO", -400m, "CREDIT"), ("z2", 20, "PAGAMENTO RECEBIDO", -700m, "CREDIT")],
        // Investimento: aplicação e resgate na conta saem dos totais; "APLICATIVO" e "RESGATE"
        // no cartão (compra) continuam sendo gasto.
        ["acc-inv"] =
        [
            ("i1", 5, "APLIC RDB", -500m, "DEBIT"),
            ("i2", 8, "RESGATE RDB", 300m, "CREDIT"),
            ("i3", 9, "PAGAMENTO APLICATIVO", -40m, "DEBIT"),
        ],
        ["acc-cartao-inv"] = [("k1", 6, "RESGATE PONTOS LOJA", 60m, "DEBIT")],
        ["acc-cartao"] =
        [
            ("c1", 3, "CINEMA CENTRO", 100m, "DEBIT"),
            ("c2", 4, "RESTAURANTE SABOR", 250m, "DEBIT"),
            ("c3", 11, "PAGAMENTO RECEBIDO", -300m, "CREDIT"),
        ],
    };

    [Fact]
    public async Task ResumosContamCompraDoCartaoComoGastoEIgnoramMovimentacaoInterna()
    {
        using var banco = new AssistenteFixture();
        var (api, ana, contas) = await PrepararAnaAsync(banco);
        using var _ = api;

        // Uma conta por vez, como no app: o par só aparece quando as duas pontas já foram importadas.
        Assert.Equal(0, await SincronizarAsync(ana, contas["acc-a"]));
        Assert.Equal(1, await SincronizarAsync(ana, contas["acc-b"]));
        Assert.Equal(1, await SincronizarAsync(ana, contas["acc-cartao"]));

        // Gastos reais: mercado (200), cinema (100) e restaurante (250). Nem a transferência
        // nem o pagamento da fatura entram; o pagamento recebido no cartão não vira gasto.
        Assert.Equal(550m, await TotalCategoriasAsync(ana, "todas"));
        Assert.Equal(200m, await TotalCategoriasAsync(ana, "contas"));
        Assert.Equal(350m, await TotalCategoriasAsync(ana, "cartoes"));

        var mensal = await ana.GetFromJsonAsync<JsonElement>($"{Rota}/historico/resumo-mensal?fonte=todas&meses=2");
        var setembro = mensal.GetProperty("resumo").EnumerateArray().Single(x => x.GetProperty("mes").GetString() == "2026-09");
        Assert.Equal(5000m, setembro.GetProperty("entradas").GetDecimal());
        Assert.Equal(550m, setembro.GetProperty("saidas").GetDecimal());

        var historico = await ana.GetFromJsonAsync<JsonElement>($"{Rota}/historico/transacoes?{Setembro}");
        var itens = historico.GetProperty("transacoes").EnumerateArray()
            .ToDictionary(x => x.GetProperty("descricao").GetString()!);
        Assert.True(itens["TRANSF ENVIADA CONTA B"].GetProperty("movimentacaoInterna").GetBoolean());
        Assert.True(itens["PAGAMENTO RECEBIDO"].GetProperty("movimentacaoInterna").GetBoolean());
        Assert.False(itens["CINEMA CENTRO"].GetProperty("movimentacaoInterna").GetBoolean());
        Assert.Equal("saida", itens["CINEMA CENTRO"].GetProperty("sentido").GetString());
        Assert.Equal(-100m, itens["CINEMA CENTRO"].GetProperty("valorEfetivo").GetDecimal());
        Assert.Equal(100m, itens["CINEMA CENTRO"].GetProperty("valor").GetDecimal()); // como o banco mandou

        var saidas = await ana.GetFromJsonAsync<JsonElement>($"{Rota}/historico/transacoes?{Setembro}&sentido=saida");
        Assert.Contains(saidas.GetProperty("transacoes").EnumerateArray(), x => x.GetProperty("descricao").GetString() == "CINEMA CENTRO");
    }

    [Fact]
    public async Task DesfazerDevolveOsDoisAosTotaisENaoPareiaDeNovo()
    {
        using var banco = new AssistenteFixture();
        var (api, ana, contas) = await PrepararAnaAsync(banco);
        using var _ = api;
        foreach (var conta in contas.Values) await SincronizarAsync(ana, conta);
        Guid transferencia;
        await using (var db = banco.Context())
            transferencia = await db.OpenFinanceTransactions.IgnoreQueryFilters()
                .Where(x => x.ProviderTransactionId == "a2").Select(x => x.Id).SingleAsync();

        var desfazer = await ana.DeleteAsync($"{Rota}/transacoes/{transferencia}/movimentacao-interna");
        Assert.Equal(HttpStatusCode.NoContent, desfazer.StatusCode);
        Assert.Equal(1550m, await TotalCategoriasAsync(ana, "todas"));

        // Nem a conciliação sob demanda nem uma nova sincronização refazem o par recusado.
        var reprocessar = await ana.PostAsJsonAsync($"{Rota}/historico/conciliacao", new { });
        Assert.Equal(0, (await reprocessar.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("pares").GetInt32());
        await SincronizarAsync(ana, contas["acc-b"]);
        Assert.Equal(1550m, await TotalCategoriasAsync(ana, "todas"));

        var deNovo = await ana.DeleteAsync($"{Rota}/transacoes/{transferencia}/movimentacao-interna");
        Assert.Equal(HttpStatusCode.NotFound, deNovo.StatusCode);
    }

    [Fact]
    public async Task InvestimentoFicaForaDosTotaisAteAPessoaRecusar()
    {
        using var banco = new AssistenteFixture();
        var fake = new PluggyFake { Transactions = Extrato };
        using var api = Api(banco, fake);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        var conta = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-inv", "BANK");
        var cartao = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-cartao-inv", "CREDIT");
        await SincronizarAsync(ana, conta);
        await SincronizarAsync(ana, cartao);

        // Só o aplicativo (40) e a compra no cartão (60) são gasto.
        Assert.Equal(100m, await TotalCategoriasAsync(ana, "todas"));
        var mensal = await ana.GetFromJsonAsync<JsonElement>($"{Rota}/historico/resumo-mensal?fonte=contas&meses=2");
        var setembro = mensal.GetProperty("resumo").EnumerateArray().Single(x => x.GetProperty("mes").GetString() == "2026-09");
        Assert.Equal(0m, setembro.GetProperty("entradas").GetDecimal());
        Assert.Equal(40m, setembro.GetProperty("saidas").GetDecimal());

        var historico = await ana.GetFromJsonAsync<JsonElement>($"{Rota}/historico/transacoes?{Setembro}");
        var tipos = historico.GetProperty("transacoes").EnumerateArray().ToDictionary(
            x => x.GetProperty("descricao").GetString()!, x => x.GetProperty("tipoMovimentacaoInterna").GetString());
        Assert.Equal("investimento", tipos["APLIC RDB"]);
        Assert.Equal("investimento", tipos["RESGATE RDB"]);
        Assert.Null(tipos["PAGAMENTO APLICATIVO"]);
        Assert.Null(tipos["RESGATE PONTOS LOJA"]);

        Guid aplicacao;
        await using (var db = banco.Context())
            aplicacao = await db.OpenFinanceTransactions.IgnoreQueryFilters()
                .Where(x => x.ProviderTransactionId == "i1").Select(x => x.Id).SingleAsync();
        var recusar = await ana.DeleteAsync($"{Rota}/transacoes/{aplicacao}/movimentacao-interna");
        Assert.Equal(HttpStatusCode.NoContent, recusar.StatusCode);
        Assert.Equal(600m, await TotalCategoriasAsync(ana, "todas"));

        await SincronizarAsync(ana, conta); // a recusa vale para as próximas rodadas
        Assert.Equal(600m, await TotalCategoriasAsync(ana, "todas"));
        Assert.Equal(HttpStatusCode.NotFound,
            (await ana.DeleteAsync($"{Rota}/transacoes/{aplicacao}/movimentacao-interna")).StatusCode);
    }

    [Theory]
    [InlineData("acc-x", "acc-y", "acc-z")]
    [InlineData("acc-z", "acc-y", "acc-x")]
    [InlineData("acc-y", "acc-z", "acc-x")]
    public async Task OrdemDaSincronizacaoNaoMudaOsPares(string primeira, string segunda, string terceira)
    {
        using var banco = new AssistenteFixture();
        var fake = new PluggyFake { Transactions = Extrato };
        using var api = Api(banco, fake);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        var contas = new Dictionary<string, OpenFinanceAccount>
        {
            ["acc-x"] = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-x", "BANK"),
            ["acc-y"] = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-y", "BANK"),
            ["acc-z"] = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-z", "CREDIT"),
        };

        foreach (var conta in new[] { primeira, segunda, terceira })
            await SincronizarAsync(ana, contas[conta]);

        // Os 400 empatam (Y e Z no mesmo dia): ninguém pareia. Os 700 vão para o cartão, mais próximo.
        await using var db = banco.Context();
        var pares = await db.OpenFinanceTransactions.IgnoreQueryFilters()
            .Where(x => x.CounterpartId != null && x.SignedAmount < 0)
            .Join(db.OpenFinanceTransactions.IgnoreQueryFilters(), x => x.CounterpartId, y => y.Id,
                (saida, entrada) => saida.ProviderTransactionId + "-" + entrada.ProviderTransactionId)
            .ToListAsync();
        Assert.Equal(["x2-z2"], pares);
        Assert.False(await db.OpenFinanceTransactions.IgnoreQueryFilters().AnyAsync(x => x.CounterpartRejected));
    }

    [Fact]
    public async Task ParAntigoQuePassaAEmpatarESeparadoNaSincronizacaoSeguinte()
    {
        using var banco = new AssistenteFixture();
        var fake = new PluggyFake { Transactions = Extrato };
        using var api = Api(banco, fake);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        var x = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-x", "BANK");
        var y = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-y", "BANK");
        var z = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-z", "CREDIT");
        await SincronizarAsync(ana, x);
        Assert.Equal(2, await SincronizarAsync(ana, y)); // x1-y1 e x2-y2, por enquanto

        var resposta = await ana.PostAsJsonAsync($"{Rota}/contas/{z.Id}/transacoes/sincronizar", new { });
        var dados = await resposta.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(1, dados.GetProperty("conciliadas").GetInt32());   // x2-z2
        Assert.Equal(2, dados.GetProperty("paresDesfeitos").GetInt32()); // x1-y1 (empate) e x2-y2 (troca)
    }

    [Fact]
    public async Task OutraPessoaNaoDesfazNemFormaParComTransacoesDaAna()
    {
        using var banco = new AssistenteFixture();
        var fake = new PluggyFake();
        using var api = Api(banco, fake);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        using var bia = await api.PrepararPessoa(banco.PessoaB, banco, "Bia");
        fake.Transactions = Extrato;
        var contaAna = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-a", "BANK");
        // Bia recebe exatamente o valor que saiu da conta da Ana, no mesmo dia.
        var contaBia = await CriarContaAsync(banco, fake, banco.PessoaB.Email, "acc-b", "BANK");
        await SincronizarAsync(ana, contaAna);
        Assert.Equal(0, await SincronizarAsync(bia, contaBia));

        await using var db = banco.Context();
        Assert.False(await db.OpenFinanceTransactions.IgnoreQueryFilters().AnyAsync(x => x.CounterpartId != null));
        var daAna = await db.OpenFinanceTransactions.IgnoreQueryFilters().Where(x => x.ProviderTransactionId == "a2").Select(x => x.Id).SingleAsync();
        Assert.Equal(HttpStatusCode.NotFound, (await bia.DeleteAsync($"{Rota}/transacoes/{daAna}/movimentacao-interna")).StatusCode);
    }

    [Fact]
    public async Task MigrationPreencheValorEfetivoDasTransacoesJaImportadas()
    {
        using var banco = new AssistenteFixture();
        var (api, ana, contas) = await PrepararAnaAsync(banco);
        using var _ = api;
        await SincronizarAsync(ana, contas["acc-cartao"]);

        // Volta para antes da migration (a coluna some) e aplica de novo: o valor tem de ser recalculado.
        await using (var db = banco.Context())
        {
            var migrator = db.GetService<IMigrator>();
            await migrator.MigrateAsync("20261023141750_CriarAssistentePostgreSql");
            await migrator.MigrateAsync();
        }

        await using var depois = banco.Context();
        var valores = await depois.OpenFinanceTransactions.IgnoreQueryFilters()
            .ToDictionaryAsync(x => x.ProviderTransactionId, x => x.SignedAmount);
        Assert.Equal(-100m, valores["c1"]);
        Assert.Equal(300m, valores["c3"]);
    }

    private static async Task<(ApiAssistenteCenario Api, HttpClient Ana, Dictionary<string, OpenFinanceAccount> Contas)> PrepararAnaAsync(AssistenteFixture banco)
    {
        var fake = new PluggyFake { Transactions = Extrato };
        var api = Api(banco, fake);
        var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        var contas = new Dictionary<string, OpenFinanceAccount>
        {
            ["acc-a"] = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-a", "BANK"),
            ["acc-b"] = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-b", "BANK"),
            ["acc-cartao"] = await CriarContaAsync(banco, fake, banco.PessoaA.Email, "acc-cartao", "CREDIT"),
        };
        return (api, ana, contas);
    }

    private static ApiAssistenteCenario Api(AssistenteFixture banco, PluggyFake fake) => new(banco, services =>
    {
        services.RemoveAll<IPluggyClient>(); services.AddSingleton<IPluggyClient>(fake);
    });

    private static PluggyTransactionsResponse Extrato(string accountId, string? cursor)
    {
        var itens = Extratos[accountId].Select(x => new PluggyTransaction(x.Id, accountId,
            new DateTimeOffset(2026, 9, x.Dia, 12, 0, 0, TimeSpan.Zero), x.Descricao, x.Valor, "BRL", "POSTED", x.Tipo)).ToList();
        return new(itens.Count, itens, null);
    }

    private static async Task<OpenFinanceAccount> CriarContaAsync(AssistenteFixture banco, PluggyFake fake, string email, string accountId, string tipo)
    {
        await using var db = banco.Context();
        var pessoa = (await db.Users.SingleAsync(x => x.Email == email)).Id;
        var itemId = "item-" + accountId + "-" + pessoa.ToString("N")[..6];
        fake.Items.Add(new(itemId, null, "UPDATED", null, pessoa.ToString()));
        var conexao = new OpenFinanceConnection(Guid.NewGuid(), pessoa, itemId, "Banco", "UPDATED", DateTimeOffset.UtcNow);
        var conta = new OpenFinanceAccount(Guid.NewGuid(), pessoa, conexao.Id, accountId, tipo, null, null, accountId, null, 0m, "BRL", DateTimeOffset.UtcNow);
        db.OpenFinanceConnections.Add(conexao);
        db.OpenFinanceAccounts.Add(conta);
        await db.SaveChangesAsync();
        return conta;
    }

    private static async Task<int> SincronizarAsync(HttpClient cliente, OpenFinanceAccount conta)
    {
        var resposta = await cliente.PostAsJsonAsync($"{Rota}/contas/{conta.Id}/transacoes/sincronizar", new { });
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var dados = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        return dados.TryGetProperty("conciliadas", out var conciliadas) ? conciliadas.GetInt32() : -1;
    }

    private static async Task<decimal> TotalCategoriasAsync(HttpClient cliente, string fonte)
        => (await cliente.GetFromJsonAsync<JsonElement>($"{Rota}/historico/resumo-categorias?fonte={fonte}&{Setembro}"))
            .GetProperty("total").GetDecimal();
}
