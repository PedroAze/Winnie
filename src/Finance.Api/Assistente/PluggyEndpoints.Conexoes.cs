using Finance.Domain.Assistente;
using Finance.Infrastructure.Assistente;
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
        IPluggyClient pluggy, IPessoaAtual pessoa, HttpContext context, CancellationToken ct)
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
            var resultado = await service.ConsultarConexoesAsync(ct);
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
        RegistrarConexaoRequest request, AssistenteDbContext db, IPessoaAtual pessoa,
        IPluggyClient pluggy, PropriedadeOpenFinance propriedade, HttpContext context, CancellationToken ct)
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
        if (item.Id != itemId || !propriedade.PertenceAPessoa(item))
            return ProblemasAssistente.Erro(context, 403, "conexao_nao_autorizada", "A conexão não está vinculada à sua pessoa.");

        var instituicao = item.Connector?.Name ?? request.Instituicao;
        var estado = item.Status ?? request.Estado ?? "autorizada";
        var conexao = await db.ConexoesOpenFinance.SingleOrDefaultAsync(x => x.ItemId == itemId, ct);
        if (conexao is null)
        {
            conexao = new ConexaoOpenFinance(Guid.NewGuid(), pessoa.Id, itemId, instituicao, estado, DateTimeOffset.UtcNow);
            db.ConexoesOpenFinance.Add(conexao);
        }
        conexao.Atualizar(instituicao, estado, item.LastUpdatedAt);

        await db.SaveChangesAsync(ct);
        return Results.Ok(new
        {
            id = conexao.Id,
            itemId = conexao.ItemId,
            instituicao = conexao.Instituicao,
            estado = conexao.Estado
        });
    }

    /// <summary>
    /// Lista as conexões salvas, revalidando cada uma no provedor e aproveitando
    /// para atualizar nome da instituição e estado.
    /// </summary>
    private static async Task<IResult> ListarConexoesSalvasAsync(
        AssistenteDbContext db, IPluggyClient pluggy, PropriedadeOpenFinance propriedade,
        HttpContext context, CancellationToken ct)
    {
        var conexoes = await db.ConexoesOpenFinance.ToListAsync(ct);
        var autorizadas = new List<ConexaoOpenFinance>();
        foreach (var conexao in conexoes)
        {
            PluggyItem item;
            try
            {
                item = await pluggy.GetItemAsync(conexao.ItemId, ct);
            }
            catch (PluggyDependencyException exception)
            {
                return PluggyIndisponivel(context, exception, "consultar conexão salva", conexao.ItemId,
                    "Não foi possível validar as conexões salvas agora.");
            }
            if (item.Id != conexao.ItemId || !propriedade.PertenceAPessoa(item)) continue;

            autorizadas.Add(conexao);
            var instituicao = await IdentificarInstituicaoAsync(pluggy, conexao, item, context, ct);
            conexao.Atualizar(instituicao, item.Status ?? conexao.Estado, item.LastUpdatedAt);
        }

        await db.SaveChangesAsync(ct);
        return Results.Ok(autorizadas
            .OrderBy(x => x.Instituicao)
            .Select(x => new
            {
                id = x.Id,
                itemId = x.ItemId,
                instituicao = x.Instituicao,
                estado = x.Estado,
                criadaEm = x.CriadaEm,
                ultimaAtualizacao = x.UltimaAtualizacaoExterna
            }));
    }

    /// <summary>
    /// Usa o nome do conector; se ele for genérico, tenta o nome da primeira conta.
    /// Falha ao listar contas não derruba a listagem — só mantém o nome atual.
    /// </summary>
    private static async Task<string?> IdentificarInstituicaoAsync(
        IPluggyClient pluggy, ConexaoOpenFinance conexao, PluggyItem item, HttpContext context, CancellationToken ct)
    {
        var instituicao = item.Connector?.Name ?? conexao.Instituicao;
        if (!EhNomeDoProvedor(instituicao)) return instituicao;
        try
        {
            var contas = await pluggy.ListAccountsAsync(conexao.ItemId, ct);
            var nomeConta = contas.Results
                .Select(x => x.MarketingName ?? x.Name)
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
            return nomeConta ?? instituicao;
        }
        catch (PluggyDependencyException exception)
        {
            RegistrarFalhaPluggy(context, exception, "identificar a instituição", conexao.ItemId);
            return instituicao;
        }
    }

    private static async Task<IResult> ListarConexoesLocaisAsync(
        AssistenteDbContext db, IPessoaAtual pessoa, CancellationToken ct)
    {
        var conexoes = await db.ConexoesOpenFinance
            .Where(x => x.PessoaId == pessoa.Id)
            .OrderBy(x => x.Instituicao)
            .Select(x => new
            {
                id = x.Id,
                instituicao = x.Instituicao,
                estado = x.Estado,
                criadaEm = x.CriadaEm,
                ultimaAtualizacao = x.UltimaAtualizacaoExterna
            })
            .ToListAsync(ct);
        return Results.Ok(conexoes);
    }

    /// <summary>Remove a conexão com as contas e transações importadas dela, numa única transação.</summary>
    private static async Task<IResult> ExcluirConexaoAsync(
        Guid conexaoId, AssistenteDbContext db, IPessoaAtual pessoa, HttpContext context, CancellationToken ct)
    {
        var existe = await db.ConexoesOpenFinance.AnyAsync(x => x.Id == conexaoId && x.PessoaId == pessoa.Id, ct);
        if (!existe) return NaoEncontrado(context, "A conexão não foi encontrada.");

        await using var transacao = await db.Database.BeginTransactionAsync(ct);
        var contas = db.ContasOpenFinance.Where(x => x.ConexaoId == conexaoId && x.PessoaId == pessoa.Id);
        var contasIds = contas.Select(x => x.Id);
        await db.TransacoesOpenFinance
            .Where(x => x.PessoaId == pessoa.Id && contasIds.Contains(x.ContaId))
            .ExecuteDeleteAsync(ct);
        await contas.ExecuteDeleteAsync(ct);
        await db.ConexoesOpenFinance
            .Where(x => x.Id == conexaoId && x.PessoaId == pessoa.Id)
            .ExecuteDeleteAsync(ct);
        await transacao.CommitAsync(ct);
        return Results.NoContent();
    }
}
