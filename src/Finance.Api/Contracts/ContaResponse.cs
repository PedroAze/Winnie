using System.Globalization;
using Finance.Domain.Entities;

namespace Finance.Api.Contracts;

internal sealed record ContaResponse(string Id, string Titular, string Saldo, string Moeda)
{
    public static ContaResponse De(Guid id, Conta conta) =>
        new(id.ToString("D"), conta.Titular, conta.Saldo.ToString("F2", CultureInfo.InvariantCulture), "BRL");
}
