namespace Finance.Infrastructure.Contracts;
public sealed record VerificacaoConta(Guid Id, bool CorrespondeBusca);
public sealed record PaginaContasArmazenada(string Busca, int Pagina, IReadOnlyList<ContaArmazenada> Contas,
    bool TemProxima, VerificacaoConta? Verificacao);
