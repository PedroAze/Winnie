using System.Text.Json.Serialization;
using System.Globalization;
using Finance.Domain.Entities;
using Finance.Infrastructure.Contracts;
namespace Finance.Api.Contracts;
internal sealed record MovementResponse(string Id, [property: JsonPropertyName("tipo")] string Type, [property: JsonPropertyName("valor")] string Amount, [property: JsonPropertyName("ocorridaEm")] string OccurredAt, [property: JsonPropertyName("saldoResultante")] string ResultingBalance);
internal sealed record StatementResponse([property: JsonPropertyName("contaId")] string AccountId, [property: JsonPropertyName("moeda")] string Currency, [property: JsonPropertyName("inicioAcompanhamento")] string TrackingStartedAt, [property: JsonPropertyName("historicoParcial")] bool PartialHistory,
    [property: JsonPropertyName("saldoReferencia")] string ReferenceBalance, [property: JsonPropertyName("posicaoId")] string? PositionId, [property: JsonPropertyName("saldoPosicao")] string PositionBalance, [property: JsonPropertyName("movimentos")] IReadOnlyList<MovementResponse> Movements, [property: JsonPropertyName("proximaPagina")] string? NextPage)
{
    public static StatementResponse From(StoredStatement e) => new(
        e.AccountId.ToString("D"), "BRL", Timestamp(e.TrackingStartedAt), e.PartialHistory,
        Money(e.ReferenceBalance), e.PositionId?.ToString("D"), Money(e.PositionBalance),
        e.Movements.Select(x => new MovementResponse(x.Id.ToString("D"),
            x.Movement.Type == MovementType.Deposit ? "deposito" : "saque",
            Money(x.Movement.Amount), Timestamp(x.Movement.OccurredAt), Money(x.Movement.ResultingBalance))).ToArray(),
        e.Continuation is null ? null : $"/api/contas/{e.AccountId:D}/extrato?posicao={e.Continuation.Position:D}&antes={e.Continuation.Before:D}");
    private static string Money(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);
    private static string Timestamp(DateTimeOffset value) => value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
}
