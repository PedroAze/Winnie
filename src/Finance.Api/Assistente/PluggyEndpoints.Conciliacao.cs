using Finance.Infrastructure.Assistente;

namespace Finance.Api.Assistente;

public static partial class PluggyEndpoints
{
    /// <summary>
    /// Movimentações internas: transferências entre contas da pessoa, pagamento de fatura e
    /// aplicação/resgate de investimento (spec 019). A conciliação também roda sozinha depois
    /// de cada sincronização.
    /// </summary>
    private static void MapearConciliacao(RouteGroupBuilder grupo)
    {
        grupo.MapPost("/historico/conciliacao", ConciliarAsync);
        grupo.MapDelete("/transacoes/{transacaoId:guid}/movimentacao-interna", DesfazerMovimentacaoInternaAsync);
    }

    private static async Task<IResult> ConciliarAsync(ConciliacaoService conciliacao, CancellationToken ct)
    {
        var resultado = await conciliacao.ConciliarAsync(ct);
        return Results.Ok(new { pares = resultado.Formados, desfeitos = resultado.Desfeitos });
    }

    /// <summary>
    /// A pessoa diz que não é movimentação interna: o par (as duas pontas) ou o investimento
    /// volta aos totais e não é marcado de novo.
    /// </summary>
    private static async Task<IResult> DesfazerMovimentacaoInternaAsync(
        Guid transacaoId, ConciliacaoService conciliacao, HttpContext context, CancellationToken ct)
        => await conciliacao.DesfazerAsync(transacaoId, ct)
            ? Results.NoContent()
            : NaoEncontrado(context, "A transação não foi encontrada ou não é uma movimentação interna.");
}
