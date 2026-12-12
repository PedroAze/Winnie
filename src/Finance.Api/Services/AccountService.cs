using Finance.Api.Contracts;
using Finance.Api.Serialization;
using Finance.Domain.Entities;
using Finance.Infrastructure.Services;
namespace Finance.Api.Services;

internal sealed class AccountService(AccountsSqlServer accounts)
{
    public async Task<AccountResponse> CreateAsync(string holder, CancellationToken cancellationToken)
    {
        var result = await accounts.CreateAsync(holder, cancellationToken);
        return AccountResponse.From(result.Id, result.Account);
    }
    public async Task<AccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await accounts.FindAsync(id, cancellationToken);
        return result is null ? null : AccountResponse.From(result.Id, result.Account);
    }
    public async Task<AccountResponse?> ApplyMovementAsync(Guid id, MovementType type, string amount,
        CancellationToken cancellationToken)
    {
        var result = await accounts.ApplyMovementAsync(id, type, () => MoneyText.ParseExactly(amount), cancellationToken);
        return result is null ? null : AccountResponse.From(result.Id, result.Account);
    }
}
