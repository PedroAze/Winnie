using Finance.Api.Assistant;

namespace Finance.Api.Tests.Assistant;

public sealed class CategoryClassifierTests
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
    // The intermediary is stripped, but the seller that follows it still counts.
    [InlineData("PAG*SUPERMERCADO BOM", "food")]
    [InlineData("MP *POSTO SHELL", "transport")]
    public void RecognizesWordsAndStems(string description, string expected)
        => Assert.Equal(expected, CategoryClassifier.Suggest(description, -10m, "DEBIT"));

    // Payment intermediaries: the name belongs to whoever processed the payment, not the seller.
    [Theory]
    [InlineData("MERCADO PAGO")]           // "mercado" is not a supermarket here
    [InlineData("MERCADOPAGO*1234")]
    [InlineData("MERCADO LIVRE")]
    [InlineData("PIX ENVIADO MERCADO PAGO")]
    [InlineData("PICPAY*JOAO")]
    public void DoesNotGuessCategoryFromTheIntermediary(string description)
        => Assert.Null(CategoryClassifier.Suggest(description, -10m, "DEBIT"));

    // Cases the substring comparison used to get wrong.
    [Theory]
    [InlineData("PIX ENVIADO 99887766")]   // "99" inside a number
    [InlineData("ESTIMATIVA DE CUSTO")]    // "tim" inside "estimativa"
    [InlineData("UBERLANDIA PAPELARIA")]   // "uber" inside "uberlandia"
    [InlineData("BARBEARIA DO ZE")]        // "bar" inside "barbearia"
    [InlineData("SHOWROOM MOVEIS")]        // "show" inside "showroom"
    [InlineData("PRIME PRODUTOS")]         // "prime" alone is not "prime video"
    [InlineData("")]
    [InlineData("   ")]
    public void DoesNotClassifyPartOfAWord(string description)
        => Assert.Null(CategoryClassifier.Suggest(description, -10m, "DEBIT"));

    [Fact]
    public void TransferComesFromTheTypeEvenWithAnotherCategorysDescription()
        => Assert.Equal("transfer", CategoryClassifier.Suggest("PADARIA", -10m, "transfer"));

    [Theory]
    [InlineData(5000, "salary")]
    [InlineData(-5000, null)]
    public void SalaryOnlyForIncoming(decimal amount, string? expected)
        => Assert.Equal(expected, CategoryClassifier.Suggest("SALARIO EMPRESA X", amount, "CREDIT"));

    // "Pagamento" on an incoming transaction may be a sale, a refund or someone's Pix: not salary.
    [Theory]
    [InlineData("PIX RECEBIDO PAGAMENTO", null)]
    [InlineData("PAGAMENTO RECEBIDO JOAO", null)]
    [InlineData("PAGAMENTO SALARIO EMPRESA X", "salary")]
    [InlineData("PROVENTOS FOLHA", "salary")]
    public void PaymentAloneDoesNotBecomeSalary(string description, string? expected)
        => Assert.Equal(expected, CategoryClassifier.Suggest(description, 1500m, "CREDIT"));
}
