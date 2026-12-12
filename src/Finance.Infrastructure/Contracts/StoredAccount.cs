using Finance.Domain.Entities;
namespace Finance.Infrastructure.Contracts;
public sealed record StoredAccount(Guid Id, Account Account);
