using System.Text.Json.Serialization;
using System.Globalization;
using Finance.Domain.Entities;

namespace Finance.Api.Contracts;

internal sealed record AccountResponse(string Id, [property: JsonPropertyName("titular")] string Holder, [property: JsonPropertyName("saldo")] string Balance, [property: JsonPropertyName("moeda")] string Currency)
{
    public static AccountResponse From(Guid id, Account account) =>
        new(id.ToString("D"), account.Holder, account.Balance.ToString("F2", CultureInfo.InvariantCulture), "BRL");
}
