using System.Globalization;
using Finance.Domain.Assistant;

namespace Finance.Domain.Tests.Assistant;

public sealed class PersonalTransactionTests
{
    private const decimal OriginalAmount = 12.34m;
    private const string EstimatedFromReceipt = "estimated_from_receipt";

    [Fact]
    public void Expense_starts_with_unidentified_category()
    {
        var transaction = NewTransaction(Data());

        Assert.Equal(OriginalAmount, transaction.Amount);
        Assert.Equal("outflow", transaction.Type);
        Assert.Equal(PersonalTransaction.UnidentifiedCategory, transaction.Category);
        Assert.Equal("automatic", transaction.Confirmation);
        Assert.Equal(EstimatedFromReceipt, transaction.DateSource);
    }

    [Theory]
    [InlineData("0.01")]
    [InlineData("10000000000000000000000000.01")]
    [InlineData("79228162514264337593543950335")]
    public void Keeps_the_exact_amount_up_to_decimal_capacity(string text)
    {
        var amount = Parse(text);

        Assert.Equal(amount, NewTransaction(Data(amount)).Amount);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("0.001")]
    [InlineData("1.999")]
    public void Invalid_amount_leaves_the_transaction_unchanged(string text)
    {
        var transaction = NewTransaction(Data());

        Assert.ThrowsAny<ArgumentException>(() => transaction.Correct(Data(Parse(text))));

        AssertUnchanged(transaction);
    }

    [Theory]
    [InlineData("currency")]
    [InlineData("type")]
    [InlineData("category")]
    [InlineData("source")]
    [InlineData("description")]
    public void Invalid_field_leaves_the_transaction_unchanged(string field)
    {
        var transaction = NewTransaction(Data());
        var invalid = field switch
        {
            "currency" => Data(20) with { Currency = "USD" },
            "type" => Data(20) with { Type = "saque" },
            "category" => Data(20) with { Category = "desconhecida" },
            "source" => Data(20) with { Source = new string('a', 201) },
            _ => Data(20) with { Description = new string('a', 501) },
        };

        Assert.ThrowsAny<ArgumentException>(() => transaction.Correct(invalid));

        AssertUnchanged(transaction);
    }

    // The Portuguese codes were migrated to English (migration TraduzirValoresGravadosParaIngles);
    // an old app build that still sends them must get a validation error, not a silent save.
    [Theory]
    [InlineData("saida", "food")]
    [InlineData("outflow", "alimentacao")]
    [InlineData("outflow", "Food")]
    public void Old_or_differently_cased_codes_are_rejected(string type, string category)
    {
        var transaction = NewTransaction(Data());

        Assert.ThrowsAny<ArgumentException>(() => transaction.Correct(Data(20) with { Type = type, Category = category }));

        AssertUnchanged(transaction);
    }

    [Fact]
    public void Correction_keeps_identity_and_origin()
    {
        var transaction = NewTransaction(Data());
        var identity = (transaction.Id, transaction.PersonId, transaction.NotificationId, transaction.Bank);

        transaction.Correct(Data() with { Type = "inflow", Category = "income" });

        Assert.Equal(identity, (transaction.Id, transaction.PersonId, transaction.NotificationId, transaction.Bank));
        Assert.Equal("automatic", transaction.Confirmation);
    }

    [Fact]
    public void Correction_trims_the_source()
    {
        var transaction = NewTransaction(Data());

        transaction.Correct(Data() with { Source = "  Empresa A  " });

        Assert.Equal("Empresa A", transaction.Source);
    }

    [Fact]
    public void Correction_can_move_the_date()
    {
        var transaction = NewTransaction(Data());

        transaction.Correct(Data() with { Date = new DateOnly(2026, 9, 30) });

        Assert.Equal(new DateOnly(2026, 9, 30), transaction.Date);
    }

    [Theory]
    [InlineData("notification")]
    [InlineData(EstimatedFromReceipt)]
    [InlineData(PersonalTransaction.ConfirmedByPerson)]
    public void Any_correction_records_the_person_as_date_source(string dateSource)
    {
        var transaction = NewTransaction(Data(), PersonalTransaction.ConfirmedByPerson, dateSource);

        transaction.Correct(Data());

        Assert.Equal(PersonalTransaction.ConfirmedByPerson, transaction.DateSource);
    }

    private static void AssertUnchanged(PersonalTransaction transaction)
    {
        Assert.Equal(OriginalAmount, transaction.Amount);
        Assert.Equal(EstimatedFromReceipt, transaction.DateSource);
    }

    private static decimal Parse(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);

    private static PersonalTransactionData Data(decimal amount = OriginalAmount)
        => new(amount, "BRL", "outflow", new DateOnly(2026, 10, 3));

    private static PersonalTransaction NewTransaction(PersonalTransactionData data,
        string confirmation = "automatic", string dateSource = EstimatedFromReceipt)
        => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "nubank", data, confirmation, dateSource);
}
