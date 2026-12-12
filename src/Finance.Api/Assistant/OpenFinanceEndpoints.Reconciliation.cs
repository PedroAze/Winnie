using Finance.Infrastructure.Assistant;

namespace Finance.Api.Assistant;

public static partial class OpenFinanceEndpoints
{
    /// <summary>
    /// Internal movements: transfers between the person's own accounts, card bill payments
    /// and investment deposits/redemptions (spec 019). Reconciliation also runs on its own
    /// after every sync.
    /// </summary>
    private static void MapReconciliation(RouteGroupBuilder group)
    {
        group.MapPost("/history/reconciliation", ReconcileAsync);
        group.MapDelete("/transactions/{transactionId:guid}/internal-movement", RejectInternalMovementAsync);
    }

    private static async Task<IResult> ReconcileAsync(ReconciliationService reconciliation, CancellationToken ct)
    {
        var result = await reconciliation.ReconcileAsync(ct);
        return Results.Ok(new { pairs = result.PairsFormed, undone = result.PairsUndone });
    }

    /// <summary>
    /// The person says it is not an internal movement: the pair (both ends) or the investment
    /// goes back into the totals and is never marked again.
    /// </summary>
    private static async Task<IResult> RejectInternalMovementAsync(
        Guid transactionId, ReconciliationService reconciliation, HttpContext context, CancellationToken ct)
        => await reconciliation.RejectInternalMovementAsync(transactionId, ct)
            ? Results.NoContent()
            : NotFound(context, "A transação não foi encontrada ou não é uma movimentação interna.");
}
