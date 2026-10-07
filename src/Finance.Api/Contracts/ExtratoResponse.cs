using System.Globalization;
using Finance.Domain.Entities;
using Finance.Infrastructure.Contracts;
namespace Finance.Api.Contracts;
internal sealed record MovimentoResponse(string Id, string Tipo, string Valor, string OcorridaEm, string SaldoResultante);
internal sealed record ExtratoResponse(string ContaId, string Moeda, string InicioAcompanhamento, bool HistoricoParcial,
    string SaldoReferencia, string? PosicaoId, string SaldoPosicao, IReadOnlyList<MovimentoResponse> Movimentos, string? ProximaPagina)
{
    public static ExtratoResponse De(ExtratoArmazenado e) => new(
        e.ContaId.ToString("D"), "BRL", Data(e.InicioAcompanhamento), e.HistoricoParcial,
        Dinheiro(e.SaldoReferencia), e.PosicaoId?.ToString("D"), Dinheiro(e.SaldoPosicao),
        e.Movimentos.Select(x => new MovimentoResponse(x.Id.ToString("D"),
            x.Movimento.Tipo == TipoMovimentacao.Deposito ? "deposito" : "saque",
            Dinheiro(x.Movimento.Valor), Data(x.Movimento.OcorridaEm), Dinheiro(x.Movimento.SaldoResultante))).ToArray(),
        e.Continuacao is null ? null : $"/api/contas/{e.ContaId:D}/extrato?posicao={e.Continuacao.Posicao:D}&antes={e.Continuacao.Antes:D}");
    private static string Dinheiro(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);
    private static string Data(DateTimeOffset value) => value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
}
