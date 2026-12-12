using System.Globalization;
using Finance.Domain.Entities;

namespace Finance.Api.Contracts;

internal sealed record AccountResponse(string Id, string Holder, string Balance, string Currency)
{
    public static AccountResponse From(Guid id, Account account) =>
        new(id.ToString("D"), account.Holder, account.Balance.ToString("F2", CultureInfo.InvariantCulture), "BRL");
}
