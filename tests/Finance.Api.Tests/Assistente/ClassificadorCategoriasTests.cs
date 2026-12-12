using Finance.Api.Assistant;

namespace Finance.Api.Tests.Assistente;

public sealed class ClassificadorCategoriasTests
{
    [Theory]
    [InlineData("IFOOD *RESTAURANTE X", "food")]
    [InlineData("SUPERMERCADO EXTRA", "food")]
    [InlineData("Lanchonete da Esquina", "food")]
    [InlineData("UBER EATS", "food")]
    [InlineData("UBER *TRIP", "transport")]
    [InlineData("99 POP", "transport")]
    [InlineData("99*POP 1234", "transport")]
    [InlineData("POSTO SHELL", "transport")]
    [InlineData("Ônibus municipal", "transport")]
    [InlineData("NETFLIX.COM", "subscriptions")]
    [InlineData("PRIME VIDEO", "subscriptions")]
    [InlineData("TIM S/A", "housing")]
    [InlineData("Condomínio Ed. Sol", "housing")]
    [InlineData("Farmácia São João", "health")]
    [InlineData("CLINICAS INTEGRADAS", "health")]
    [InlineData("CURSOS ONLINE", "education")]
    [InlineData("BAR DO ZE", "leisure")]
    [InlineData("TESOURO DIRETO", "investments")]
    [InlineData("INVESTIMENTO CDB", "investments")]
    // O intermediário sai da descrição, mas o vendedor que aparece depois dele ainda conta.
    [InlineData("PAG*SUPERMERCADO BOM", "food")]
    [InlineData("MP *POSTO SHELL", "transport")]
    public void ReconhecePalavrasERadicais(string descricao, string esperada)
        => Assert.Equal(esperada, CategoryClassifier.Suggest(descricao, -10m, "DEBIT"));

    // Intermediários de pagamento: o nome é de quem processou, não de quem vendeu.
    [Theory]
    [InlineData("MERCADO PAGO")]           // "mercado" não é supermercado aqui
    [InlineData("MERCADOPAGO*1234")]
    [InlineData("MERCADO LIVRE")]
    [InlineData("PIX ENVIADO MERCADO PAGO")]
    [InlineData("PICPAY*JOAO")]
    public void NaoAdivinhaCategoriaPeloIntermediario(string descricao)
        => Assert.Null(CategoryClassifier.Suggest(descricao, -10m, "DEBIT"));

    // Casos que a comparação por substring classificava errado.
    [Theory]
    [InlineData("PIX ENVIADO 99887766")]   // "99" dentro de um número
    [InlineData("ESTIMATIVA DE CUSTO")]    // "tim" dentro de "estimativa"
    [InlineData("UBERLANDIA PAPELARIA")]   // "uber" dentro de "uberlandia"
    [InlineData("BARBEARIA DO ZE")]        // "bar" dentro de "barbearia"
    [InlineData("SHOWROOM MOVEIS")]        // "show" dentro de "showroom"
    [InlineData("PRIME PRODUTOS")]         // "prime" sozinho não é "prime video"
    [InlineData("")]
    [InlineData("   ")]
    public void NaoClassificaPedacoDePalavra(string descricao)
        => Assert.Null(CategoryClassifier.Suggest(descricao, -10m, "DEBIT"));

    [Fact]
    public void TransferenciaVemDoTipoMesmoComDescricaoDeOutraCategoria()
        => Assert.Equal("transfer", CategoryClassifier.Suggest("PADARIA", -10m, "transfer"));

    [Theory]
    [InlineData(5000, "salary")]
    [InlineData(-5000, null)]
    public void SalarioSoParaEntradas(decimal valor, string? esperada)
        => Assert.Equal(esperada, CategoryClassifier.Suggest("SALARIO EMPRESA X", valor, "CREDIT"));

    // "Pagamento" numa entrada pode ser venda, reembolso ou PIX de alguém: não é salário.
    [Theory]
    [InlineData("PIX RECEBIDO PAGAMENTO", null)]
    [InlineData("PAGAMENTO RECEBIDO JOAO", null)]
    [InlineData("PAGAMENTO SALARIO EMPRESA X", "salary")]
    [InlineData("PROVENTOS FOLHA", "salary")]
    public void PagamentoSozinhoNaoViraSalario(string descricao, string? esperada)
        => Assert.Equal(esperada, CategoryClassifier.Suggest(descricao, 1500m, "CREDIT"));
}
