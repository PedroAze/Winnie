using Finance.Api.Assistente;

namespace Finance.Api.Tests.Assistente;

public sealed class ClassificadorCategoriasTests
{
    [Theory]
    [InlineData("IFOOD *RESTAURANTE X", "Alimentação")]
    [InlineData("SUPERMERCADO EXTRA", "Alimentação")]
    [InlineData("Lanchonete da Esquina", "Alimentação")]
    [InlineData("UBER EATS", "Alimentação")]
    [InlineData("UBER *TRIP", "Transporte")]
    [InlineData("99 POP", "Transporte")]
    [InlineData("99*POP 1234", "Transporte")]
    [InlineData("POSTO SHELL", "Transporte")]
    [InlineData("Ônibus municipal", "Transporte")]
    [InlineData("NETFLIX.COM", "Assinaturas")]
    [InlineData("PRIME VIDEO", "Assinaturas")]
    [InlineData("TIM S/A", "Moradia")]
    [InlineData("Condomínio Ed. Sol", "Moradia")]
    [InlineData("Farmácia São João", "Saúde")]
    [InlineData("CLINICAS INTEGRADAS", "Saúde")]
    [InlineData("CURSOS ONLINE", "Educação")]
    [InlineData("BAR DO ZE", "Lazer")]
    [InlineData("TESOURO DIRETO", "Investimentos")]
    [InlineData("INVESTIMENTO CDB", "Investimentos")]
    // O intermediário sai da descrição, mas o vendedor que aparece depois dele ainda conta.
    [InlineData("PAG*SUPERMERCADO BOM", "Alimentação")]
    [InlineData("MP *POSTO SHELL", "Transporte")]
    public void ReconhecePalavrasERadicais(string descricao, string esperada)
        => Assert.Equal(esperada, ClassificadorCategorias.Sugerir(descricao, -10m, "DEBIT"));

    // Intermediários de pagamento: o nome é de quem processou, não de quem vendeu.
    [Theory]
    [InlineData("MERCADO PAGO")]           // "mercado" não é supermercado aqui
    [InlineData("MERCADOPAGO*1234")]
    [InlineData("MERCADO LIVRE")]
    [InlineData("PIX ENVIADO MERCADO PAGO")]
    [InlineData("PICPAY*JOAO")]
    public void NaoAdivinhaCategoriaPeloIntermediario(string descricao)
        => Assert.Null(ClassificadorCategorias.Sugerir(descricao, -10m, "DEBIT"));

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
        => Assert.Null(ClassificadorCategorias.Sugerir(descricao, -10m, "DEBIT"));

    [Fact]
    public void TransferenciaVemDoTipoMesmoComDescricaoDeOutraCategoria()
        => Assert.Equal("Transferência", ClassificadorCategorias.Sugerir("PADARIA", -10m, "transfer"));

    [Theory]
    [InlineData(5000, "Salário")]
    [InlineData(-5000, null)]
    public void SalarioSoParaEntradas(decimal valor, string? esperada)
        => Assert.Equal(esperada, ClassificadorCategorias.Sugerir("SALARIO EMPRESA X", valor, "CREDIT"));

    // "Pagamento" numa entrada pode ser venda, reembolso ou PIX de alguém: não é salário.
    [Theory]
    [InlineData("PIX RECEBIDO PAGAMENTO", null)]
    [InlineData("PAGAMENTO RECEBIDO JOAO", null)]
    [InlineData("PAGAMENTO SALARIO EMPRESA X", "Salário")]
    [InlineData("PROVENTOS FOLHA", "Salário")]
    public void PagamentoSozinhoNaoViraSalario(string descricao, string? esperada)
        => Assert.Equal(esperada, ClassificadorCategorias.Sugerir(descricao, 1500m, "CREDIT"));
}
