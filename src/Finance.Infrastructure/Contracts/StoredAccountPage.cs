namespace Finance.Infrastructure.Contracts;
public sealed record AccountVerification(Guid Id, bool MatchesSearch);
public sealed record StoredAccountPage(string Search, int Page, IReadOnlyList<StoredAccount> Accounts,
    bool HasNext, AccountVerification? Verification);
