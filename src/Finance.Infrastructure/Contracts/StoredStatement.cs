using Finance.Domain.Entities;
namespace Finance.Infrastructure.Contracts;
public sealed record StoredMovement(Guid Id, Movement Movement);
public sealed record StoredStatement(Guid AccountId, DateTimeOffset TrackingStartedAt,
    bool PartialHistory, decimal ReferenceBalance, Guid? PositionId, decimal PositionBalance,
    IReadOnlyList<StoredMovement> Movements, StatementContinuation? Continuation);
