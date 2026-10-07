using Finance.Domain.Entities;
namespace Finance.Infrastructure.Contracts;
public sealed record MovimentoArmazenado(Guid Id, Movimentacao Movimento);
public sealed record ExtratoArmazenado(Guid ContaId, DateTimeOffset InicioAcompanhamento,
    bool HistoricoParcial, decimal SaldoReferencia, Guid? PosicaoId, decimal SaldoPosicao,
    IReadOnlyList<MovimentoArmazenado> Movimentos, ContinuacaoExtrato? Continuacao);
