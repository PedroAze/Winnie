using Finance.Infrastructure.Pluggy;

namespace Finance.Infrastructure.Assistente;

public sealed class OpenFinanceService(IPluggyClient pluggy, IPessoaAtual pessoa)
{
    public async Task<OpenFinanceConnectionsResult> ConsultarConexoesAsync(
        CancellationToken cancellationToken)
    {
        if (pessoa.Id == Guid.Empty)
            throw new InvalidOperationException("A pessoa autenticada é obrigatória.");

        var items = await pluggy.ListItemsAsync(cancellationToken);
        return new(
            items.Total,
            items.Results.Select(item => new OpenFinanceConnection(
                item.Id,
                item.Connector?.Name,
                item.Status,
                item.LastUpdatedAt,
                "MeuPluggy")).ToArray());
    }
}

public sealed record OpenFinanceConnectionsResult(
    int Total,
    IReadOnlyList<OpenFinanceConnection> Connections);

public sealed record OpenFinanceConnection(
    string Id,
    string? Institution,
    string? Status,
    DateTimeOffset? LastUpdatedAt,
    string Origin);
