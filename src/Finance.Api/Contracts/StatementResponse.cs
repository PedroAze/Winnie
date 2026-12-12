using System.Globalization;
using Finance.Domain.Entities;
using Finance.Infrastructure.Contracts;
namespace Finance.Api.Contracts;
internal sealed record MovementResponse(string Id, string Type, string Amount, string OccurredAt, string ResultingBalance);
internal sealed record StatementResponse(string AccountId, string Currency, string TrackingStartedAt, bool PartialHistory,
    string ReferenceBalance, string? PositionId, string PositionBalance, IReadOnlyList<MovementResponse> Movements, string? NextPage)
{
    public static StatementResponse From(StoredStatement e) => new(
        e.AccountId.ToString("D"), "BRL", Timestamp(e.TrackingStartedAt), e.PartialHistory,
        Money(e.ReferenceBalance), e.PositionId?.ToString("D"), Money(e.PositionBalance),
        e.Movements.Select(x => new MovementResponse(x.Id.ToString("D"),
            x.Movement.Type == MovementType.Deposit ? "deposit" : "withdrawal",
            Money(x.Movement.Amount), Timestamp(x.Movement.OccurredAt), Money(x.Movement.ResultingBalance))).ToArray(),
        e.Continuation is null ? null : $"/api/accounts/{e.AccountId:D}/statement?position={e.Continuation.Position:D}&before={e.Continuation.Before:D}");
    private static string Money(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);
    private static string Timestamp(DateTimeOffset value) => value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
}
