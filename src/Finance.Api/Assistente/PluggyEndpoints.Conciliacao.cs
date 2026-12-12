using Finance.Infrastructure.Assistente;

namespace Finance.Api.Assistente;

public static partial class PluggyEndpoints
{
    /// <summary>
    /// Movimentações internas: transferências entre contas da pessoa e pagamento de fatura
    /// (spec 019). A conciliação também roda sozinha depois de cada sincronização.
    /// </summary>
    private static void MapearConciliacao(RouteGroupBuilder grupo)
    {
        grupo.MapPost("/historico/conciliacao", ConciliarAsync);
        grupo.MapDelete("/transacoes/{transacaoId:guid}/contrapartida", DesfazerContrapartidaAsync);
    }

    private static async Task<IResult> ConciliarAsync(ConciliacaoService conciliacao, CancellationToken ct)
    {
        var resultado = await conciliacao.ConciliarAsync(ct);
        return Results.Ok(new { pares = resultado.Formados, desfeitos = resultado.Desfeitos });
    }

    /// <summary>A pessoa diz que o par está errado: os dois voltam aos totais e não são pareados de novo.</summary>
    private static async Task<IResult> DesfazerContrapartidaAsync(
        Guid transacaoId, ConciliacaoService conciliacao, HttpContext context, CancellationToken ct)
        => await conciliacao.DesfazerAsync(transacaoId, ct)
            ? Results.NoContent()
            : NaoEncontrado(context, "A transação não foi encontrada ou não faz parte de um par.");
}
