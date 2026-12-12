using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

public static partial class PluggyEndpoints
{
    private static void MapearConexoes(RouteGroupBuilder grupo)
    {
        grupo.MapPost("/connect-token", CriarConnectTokenAsync);
        grupo.MapGet("/conexoes", ConsultarConexoesNoProvedorAsync);
        grupo.MapPost("/conexoes", RegistrarConexaoAsync);
        grupo.MapGet("/conexoes-salvas", ListarConexoesSalvasAsync);
        grupo.MapGet("/conexoes-locais", ListarConexoesLocaisAsync);
        grupo.MapDelete("/conexoes/{conexaoId:guid}", ExcluirConexaoAsync);
    }

    private static async Task<IResult> CriarConnectTokenAsync(
        IPluggyClient pluggy, ICurrentPerson pessoa, HttpContext context, CancellationToken ct)
    {
        if (pessoa.Id == Guid.Empty) return NaoAutenticado(context);
        try
        {
            var token = await pluggy.CreateConnectTokenAsync(pessoa.Id.ToString(), ct);
            return Results.Ok(new { accessToken = token.AccessToken });
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyIndisponivel(context, exception, "criar token de conexão", null,
                "Não foi possível iniciar a conexão do Open Finance agora.");
        }
    }

    private static async Task<IResult> ConsultarConexoesNoProvedorAsync(
        OpenFinanceService service, HttpContext context, CancellationToken ct)
    {
        try
        {
            var resultado = await service.ListConnectionsAsync(ct);
            return Results.Ok(new
            {
                total = resultado.Total,
                conexoes = resultado.Connections.Select(item => new
                {
                    id = item.Id,
                    instituicao = item.Institution,
                    estado = item.Status,
                    ultimaAtualizacao = item.LastUpdatedAt,
                    origem = item.Origin
                })
            });
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyIndisponivel(context, exception, "consultar conexões", null,
                "Não foi possível consultar as conexões do Open Finance agora.");
        }
    }

    /// <summary>
    /// Grava localmente a conexão criada pelo widget do Pluggy, mas só depois de
    /// confirmar no provedor que o item pertence à pessoa autenticada.
    /// </summary>
    private static async Task<IResult> RegistrarConexaoAsync(
        RegistrarConexaoRequest request, AssistantDbContext db, ICurrentPerson pessoa,
        IPluggyClient pluggy, OpenFinanceOwnership propriedade, HttpContext context, CancellationToken ct)
    {
        if (pessoa.Id == Guid.Empty) return NaoAutenticado(context);
        if (string.IsNullOrWhiteSpace(request.ItemId) || request.ItemId.Trim().Length > 200)
            return DadosInvalidos(context, "O identificador da conexão é inválido.");

        var itemId = request.ItemId.Trim();
        PluggyItem item;
        try
        {
            item = await pluggy.GetItemAsync(itemId, ct);
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyIndisponivel(context, exception, "consultar a conexão", itemId,
                "Não foi possível validar a conexão agora.");
        }
        if (item.Id != itemId || !propriedade.BelongsToCurrentPerson(item))
            return ProblemasAssistente.Erro(context, 403, "conexao_nao_autorizada", "A conexão não está vinculada à sua pessoa.");

        var instituicao = item.Connector?.Name ?? request.Instituicao;
        var estado = item.Status ?? request.Estado ?? "autorizada";
        var conexao = await db.OpenFinanceConnections.SingleOrDefaultAsync(x => x.ProviderItemId == itemId, ct);
        if (conexao is null)
        {
            conexao = new OpenFinanceConnection(Guid.NewGuid(), pessoa.Id, itemId, instituicao, estado, DateTimeOffset.UtcNow);
            db.OpenFinanceConnections.Add(conexao);
        }
        conexao.Update(instituicao, estado, item.LastUpdatedAt);

        await db.SaveChangesAsync(ct);
        return Results.Ok(new
        {
            id = conexao.Id,
            itemId = conexao.ProviderItemId,
            instituicao = conexao.Institution,
            estado = conexao.Status
        });
    }

    /// <summary>
    /// Lista as conexões salvas, revalidando cada uma no provedor e aproveitando
    /// para atualizar nome da instituição e estado.
    /// </summary>
    private static async Task<IResult> ListarConexoesSalvasAsync(
        AssistantDbContext db, IPluggyClient pluggy, OpenFinanceOwnership propriedade,
        HttpContext context, CancellationToken ct)
    {
        var conexoes = await db.OpenFinanceConnections.ToListAsync(ct);
        var autorizadas = new List<OpenFinanceConnection>();
        foreach (var conexao in conexoes)
        {
            PluggyItem item;
            try
            {
                item = await pluggy.GetItemAsync(conexao.ProviderItemId, ct);
            }
            catch (PluggyDependencyException exception)
            {
                return PluggyIndisponivel(context, exception, "consultar conexão salva", conexao.ProviderItemId,
                    "Não foi possível validar as conexões salvas agora.");
            }
            if (item.Id != conexao.ProviderItemId || !propriedade.BelongsToCurrentPerson(item)) continue;

            autorizadas.Add(conexao);
            var instituicao = await IdentificarInstituicaoAsync(pluggy, conexao, item, context, ct);
            conexao.Update(instituicao, item.Status ?? conexao.Status, item.LastUpdatedAt);
        }

        await db.SaveChangesAsync(ct);
        return Results.Ok(autorizadas
            .OrderBy(x => x.Institution)
            .Select(x => new
            {
                id = x.Id,
                itemId = x.ProviderItemId,
                instituicao = x.Institution,
                estado = x.Status,
                criadaEm = x.CreatedAt,
                ultimaAtualizacao = x.ProviderUpdatedAt
            }));
    }

    /// <summary>
    /// Usa o nome do conector; se ele for genérico, tenta o nome da primeira conta.
    /// Falha ao listar contas não derruba a listagem — só mantém o nome atual.
    /// </summary>
    private static async Task<string?> IdentificarInstituicaoAsync(
        IPluggyClient pluggy, OpenFinanceConnection conexao, PluggyItem item, HttpContext context, CancellationToken ct)
    {
        var instituicao = item.Connector?.Name ?? conexao.Institution;
        if (!EhNomeDoProvedor(instituicao)) return instituicao;
        try
        {
            var contas = await pluggy.ListAccountsAsync(conexao.ProviderItemId, ct);
            var nomeConta = contas.Results
                .Select(x => x.MarketingName ?? x.Name)
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
            return nomeConta ?? instituicao;
        }
        catch (PluggyDependencyException exception)
        {
            RegistrarFalhaPluggy(context, exception, "identificar a instituição", conexao.ProviderItemId);
            return instituicao;
        }
    }

    private static async Task<IResult> ListarConexoesLocaisAsync(
        AssistantDbContext db, ICurrentPerson pessoa, CancellationToken ct)
    {
        var conexoes = await db.OpenFinanceConnections
            .Where(x => x.PersonId == pessoa.Id)
            .OrderBy(x => x.Institution)
            .Select(x => new
            {
                id = x.Id,
                instituicao = x.Institution,
                estado = x.Status,
                criadaEm = x.CreatedAt,
                ultimaAtualizacao = x.ProviderUpdatedAt
            })
            .ToListAsync(ct);
        return Results.Ok(conexoes);
    }

    /// <summary>Remove a conexão com as contas e transações importadas dela, numa única transação.</summary>
    private static async Task<IResult> ExcluirConexaoAsync(
        Guid conexaoId, AssistantDbContext db, ICurrentPerson pessoa, HttpContext context, CancellationToken ct)
    {
        var existe = await db.OpenFinanceConnections.AnyAsync(x => x.Id == conexaoId && x.PersonId == pessoa.Id, ct);
        if (!existe) return NaoEncontrado(context, "A conexão não foi encontrada.");

        await using var transacao = await db.Database.BeginTransactionAsync(ct);
        var contas = db.OpenFinanceAccounts.Where(x => x.ConnectionId == conexaoId && x.PersonId == pessoa.Id);
        var contasIds = contas.Select(x => x.Id);
        await db.OpenFinanceTransactions
            .Where(x => x.PersonId == pessoa.Id && contasIds.Contains(x.AccountId))
            .ExecuteDeleteAsync(ct);
        await contas.ExecuteDeleteAsync(ct);
        await db.OpenFinanceConnections
            .Where(x => x.Id == conexaoId && x.PersonId == pessoa.Id)
            .ExecuteDeleteAsync(ct);
        await transacao.CommitAsync(ct);
        return Results.NoContent();
    }
}
