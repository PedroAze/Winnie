using Finance.Domain.Assistant;
using Finance.Infrastructure.Persistence;

namespace Finance.Infrastructure.Assistente.Persistence;

/// <summary>
/// Table row for a <see cref="PersonalTransaction"/>. The amount is split into whole and cents
/// columns so the database check constraint can guarantee exact monetary values.
/// </summary>
public sealed class PersonalTransactionRecord
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public Guid NotificationId { get; set; }
    public string Bank { get; set; } = "";
    public decimal AmountWhole { get; set; }
    public byte AmountCents { get; set; }
    public string Type { get; set; } = "";
    public string Currency { get; set; } = "BRL";
    public DateOnly Date { get; set; }
    public string DateSource { get; set; } = "";
    public string Confirmation { get; set; } = "";
    public string Category { get; set; } = PersonalTransaction.UnidentifiedCategory;
    public string? Source { get; set; }
    public string? Description { get; set; }
    public byte[] Version { get; set; } = [];

    public PersonalTransaction ToDomain() => new(Id, PersonId, NotificationId, Bank,
        new(ValorMonetarioPersistido.Restaurar(AmountWhole, AmountCents), Currency, Type, Date, Category, Source, Description),
        Confirmation, DateSource);

    public static PersonalTransactionRecord From(PersonalTransaction transaction)
    {
        var record = new PersonalTransactionRecord
        {
            Id = transaction.Id, PersonId = transaction.PersonId, NotificationId = transaction.NotificationId, Bank = transaction.Bank,
        };
        record.Apply(transaction);
        return record;
    }

    public void Apply(PersonalTransaction transaction)
    {
        if (transaction.Id != Id || transaction.PersonId != PersonId
            || transaction.NotificationId != NotificationId || transaction.Bank != Bank)
            throw new InvalidOperationException("The origin of a personal transaction cannot change.");
        (AmountWhole, AmountCents) = ValorMonetarioPersistido.Separar(transaction.Amount);
        Type = transaction.Type;
        Currency = transaction.Currency;
        Date = transaction.Date;
        DateSource = transaction.DateSource;
        Confirmation = transaction.Confirmation;
        Category = transaction.Category;
        Source = transaction.Source;
        Description = transaction.Description;
    }
}
