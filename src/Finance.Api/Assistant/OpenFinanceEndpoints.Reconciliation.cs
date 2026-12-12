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
        group.MapPost("/historico/conciliacao", ReconcileAsync);
        group.MapDelete("/transacoes/{transacaoId:guid}/movimentacao-interna", RejectInternalMovementAsync);
    }

    private static async Task<IResult> ReconcileAsync(ReconciliationService reconciliation, CancellationToken ct)
    {
        var result = await reconciliation.ReconcileAsync(ct);
        return Results.Ok(new { pares = result.PairsFormed, desfeitos = result.PairsUndone });
    }

    /// <summary>
    /// The person says it is not an internal movement: the pair (both ends) or the investment
    /// goes back into the totals and is never marked again.
    /// </summary>
    private static async Task<IResult> RejectInternalMovementAsync(
        Guid transacaoId, ReconciliationService reconciliation, HttpContext context, CancellationToken ct)
        => await reconciliation.RejectInternalMovementAsync(transacaoId, ct)
            ? Results.NoContent()
            : NotFound(context, "A transação não foi encontrada ou não é uma movimentação interna.");
}
