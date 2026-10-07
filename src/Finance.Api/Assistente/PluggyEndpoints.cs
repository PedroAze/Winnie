using System.Text.Json;
using Finance.Infrastructure.Pluggy;
using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

public static class PluggyEndpoints
{
    public static void MapearPluggy(this WebApplication app)
    {
        app.MapPost("/api/assistente/open-finance/conexoes",
            async (RegistrarConexaoRequest request, AssistenteDbContext db, IPessoaAtual pessoa,
                IPluggyClient pluggy, ILoggerFactory loggerFactory, HttpContext context, CancellationToken ct) =>
            {
                if (pessoa.Id == Guid.Empty)
                    return ProblemasAssistente.Erro(context, 401, "nao_autenticado", "Entre novamente para continuar.");
                if (string.IsNullOrWhiteSpace(request.ItemId) || request.ItemId.Trim().Length > 200)
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "O identificador da conexão é inválido.");

                var itemId = request.ItemId.Trim();
                PluggyItem? item = null;
                try
                {
                    item = await pluggy.GetItemAsync(itemId, ct);
                }
                catch (PluggyDependencyException exception)
                {
                    loggerFactory.CreateLogger("Finance.Pluggy").LogWarning(
                        "Não foi possível enriquecer a conexão {ItemId}. Operacao: {Operacao}; Status do provedor: {Status}; Correlacao: {Correlacao}",
                        itemId,
                        exception.Operation ?? "listar conexoes",
                        exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                        context.TraceIdentifier);
                }

                var instituicao = item?.Connector?.Name ?? request.Instituicao;
                var estado = item?.Status ?? request.Estado ?? "autorizada";
                var ultimaAtualizacao = item?.LastUpdatedAt;
                var conexao = await db.ConexoesOpenFinance
                    .SingleOrDefaultAsync(x => x.ItemId == itemId, ct);
                if (conexao is null)
                {
                    conexao = new Finance.Domain.Assistente.ConexaoOpenFinance(
                        Guid.NewGuid(), pessoa.Id, itemId, instituicao, estado,
                        DateTimeOffset.UtcNow);
                    conexao.Atualizar(instituicao, estado, ultimaAtualizacao);
                    db.ConexoesOpenFinance.Add(conexao);
                }
                else
                {
                    conexao.Atualizar(instituicao, estado, ultimaAtualizacao);
                }

                await db.SaveChangesAsync(ct);
                return Results.Ok(new
                {
                    id = conexao.Id,
                    itemId = conexao.ItemId,
                    instituicao = conexao.Instituicao,
                    estado = conexao.Estado
                });
            })
            .RequireAuthorization();

        app.MapGet("/api/assistente/open-finance/conexoes-salvas",
            async (AssistenteDbContext db, IPluggyClient pluggy, ILoggerFactory loggerFactory,
                HttpContext context, CancellationToken ct) =>
            {
                var conexoes = await db.ConexoesOpenFinance.ToListAsync(ct);
                foreach (var conexao in conexoes)
                {
                    try
                    {
                        var item = await pluggy.GetItemAsync(conexao.ItemId, ct);
                        var instituicao = item.Connector?.Name ?? conexao.Instituicao;
                        try
                        {
                            var contas = await pluggy.ListAccountsAsync(conexao.ItemId, ct);
                            var nomeConta = contas.Results
                                .Select(x => x.MarketingName ?? x.Name)
                                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
                            if (EhNomeDoProvedor(instituicao) && !string.IsNullOrWhiteSpace(nomeConta))
                                instituicao = nomeConta;
                        }
                        catch (PluggyDependencyException exception)
                        {
                            loggerFactory.CreateLogger("Finance.Pluggy").LogWarning(
                                "Não foi possível identificar a instituição da conexão {ItemId}. Operacao: {Operacao}; Status do provedor: {Status}; Correlacao: {Correlacao}",
                                conexao.ItemId,
                                exception.Operation ?? "listar contas",
                                exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                                context.TraceIdentifier);
                        }
                        conexao.Atualizar(
                            instituicao,
                            item.Status ?? conexao.Estado,
                            item.LastUpdatedAt);
                    }
                    catch (PluggyDependencyException exception)
                    {
                        loggerFactory.CreateLogger("Finance.Pluggy").LogWarning(
                            "Não foi possível atualizar a conexão salva {ItemId}. Operacao: {Operacao}; Status do provedor: {Status}; Correlacao: {Correlacao}",
                            conexao.ItemId,
                            exception.Operation ?? "consultar conexao",
                            exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                            context.TraceIdentifier);
                    }
                }

                await db.SaveChangesAsync(ct);
                return Results.Ok(conexoes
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
            })
            .RequireAuthorization();

        app.MapPost("/api/assistente/open-finance/conexoes/{conexaoId:guid}/contas/sincronizar",
            async (Guid conexaoId, AssistenteDbContext db, IPluggyClient pluggy,
                HttpContext context, ILoggerFactory loggerFactory, CancellationToken ct) =>
            {
                var conexao = await db.ConexoesOpenFinance
                    .SingleOrDefaultAsync(x => x.Id == conexaoId, ct);
                if (conexao is null)
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A conexão não foi encontrada.");

                PluggyAccountsResponse contasExternas;
                try
                {
                    contasExternas = await pluggy.ListAccountsAsync(conexao.ItemId, ct);
                }
                catch (PluggyDependencyException exception)
                {
                    loggerFactory.CreateLogger("Finance.Pluggy").LogWarning(
                        "Falha ao listar contas da conexão {ConexaoId}. Operacao: {Operacao}; Status do provedor: {Status}; Detalhe: {Detalhe}; Correlacao: {Correlacao}",
                        conexaoId,
                        exception.Operation ?? "listar contas",
                        exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                        exception.ProviderDetail ?? "sem detalhe",
                        context.TraceIdentifier);
                    return ProblemasAssistente.Erro(context, 503, "pluggy_indisponivel",
                        "Não foi possível consultar as contas agora.");
                }

                var atuais = await db.ContasOpenFinance
                    .Where(x => x.ConexaoId == conexao.Id)
                    .ToDictionaryAsync(x => x.AccountId, ct);
                foreach (var externa in contasExternas.Results)
                {
                    if (string.IsNullOrWhiteSpace(externa.Id))
                        continue;
                    if (atuais.TryGetValue(externa.Id, out var atual))
                    {
                        atual.Atualizar(
                            externa.Type ?? "desconhecido",
                            externa.Subtype,
                            externa.Number,
                            externa.Name,
                            externa.MarketingName,
                            externa.Balance,
                            externa.CurrencyCode,
                            DateTimeOffset.UtcNow);
                    }
                    else
                    {
                        db.ContasOpenFinance.Add(new Finance.Domain.Assistente.ContaOpenFinance(
                            Guid.NewGuid(), conexao.PessoaId, conexao.Id, externa.Id,
                            externa.Type ?? "desconhecido", externa.Subtype, externa.Number,
                            externa.Name, externa.MarketingName, externa.Balance,
                            externa.CurrencyCode, DateTimeOffset.UtcNow));
                    }
                }

                var nomeInstituicao = contasExternas.Results
                    .Select(x => x.Name)
                    .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
                if (EhNomeDoProvedor(conexao.Instituicao) && !string.IsNullOrWhiteSpace(nomeInstituicao))
                    conexao.Atualizar(nomeInstituicao, conexao.Estado, conexao.UltimaAtualizacaoExterna);

                await db.SaveChangesAsync(ct);
                return Results.Ok(new { total = contasExternas.Total });
            })
            .RequireAuthorization();

        app.MapGet("/api/assistente/open-finance/conexoes/{conexaoId:guid}/contas",
            async (Guid conexaoId, AssistenteDbContext db, HttpContext context, CancellationToken ct) =>
            {
                if (!await db.ConexoesOpenFinance.AnyAsync(x => x.Id == conexaoId, ct))
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A conexão não foi encontrada.");

                var contas = await db.ContasOpenFinance
                    .Where(x => x.ConexaoId == conexaoId)
                    .OrderBy(x => x.Nome)
                    .Select(x => new
                    {
                        id = x.Id,
                        accountId = x.AccountId,
                        tipo = x.Tipo,
                        subtipo = x.Subtipo,
                        numero = x.Numero,
                        nome = x.Nome,
                        nomeComercial = x.NomeComercial,
                        saldo = x.Saldo,
                        moeda = x.Moeda,
                        atualizadaEm = x.AtualizadaEm
                    }).ToListAsync(ct);
                return Results.Ok(new { total = contas.Count, contas });
            })
            .RequireAuthorization();

        app.MapPost("/api/assistente/open-finance/contas/{contaId:guid}/transacoes/sincronizar",
            async (Guid contaId, AssistenteDbContext db, IPluggyClient pluggy,
                HttpContext context, ILoggerFactory loggerFactory, CancellationToken ct) =>
            {
                var conta = await db.ContasOpenFinance
                    .SingleOrDefaultAsync(x => x.Id == contaId, ct);
                if (conta is null)
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A conta não foi encontrada.");

                var importadas = 0;
                var cursor = (string?)null;
                var atuais = await db.TransacoesOpenFinance
                    .Where(x => x.ContaId == conta.Id)
                    .ToDictionaryAsync(x => x.TransactionId, ct);
                var idsProcessados = atuais.Keys.ToHashSet(StringComparer.Ordinal);
                try
                {
                    for (var pagina = 0; pagina < 20; pagina++)
                    {
                        var resposta = await pluggy.ListTransactionsAsync(conta.AccountId, cursor, ct);
                        foreach (var externa in resposta.Results)
                        {
                            if (string.IsNullOrWhiteSpace(externa.Id)
                                || !string.Equals(externa.AccountId, conta.AccountId, StringComparison.Ordinal)
                                || string.IsNullOrWhiteSpace(externa.Description)
                                || string.IsNullOrWhiteSpace(externa.CurrencyCode))
                                continue;

                            if (atuais.TryGetValue(externa.Id, out var atual))
                            {
                                atual.Atualizar(
                                    externa.Date,
                                    externa.Description,
                                    externa.Amount,
                                    externa.CurrencyCode,
                                    externa.Status,
                                    externa.Type,
                                    DateTimeOffset.UtcNow);
                            }

                            else if (idsProcessados.Add(externa.Id))
                            {
                                db.TransacoesOpenFinance.Add(new Finance.Domain.Assistente.TransacaoOpenFinance(
                                    Guid.NewGuid(), conta.PessoaId, conta.Id, externa.Id,
                                    externa.Date, externa.Description, externa.Amount,
                                    externa.CurrencyCode, externa.Status, externa.Type,
                                    DateTimeOffset.UtcNow));
                                importadas++;
                            }

                        }

                        cursor = resposta.NextCursor;
                        if (string.IsNullOrWhiteSpace(cursor))
                            break;
                    }
                }
                catch (PluggyDependencyException exception)
                {
                    loggerFactory.CreateLogger("Finance.Pluggy").LogWarning(
                        "Falha ao listar transacoes da conta {ContaId}. Operacao: {Operacao}; Status do provedor: {Status}; Detalhe: {Detalhe}; Correlacao: {Correlacao}",
                        contaId,
                        exception.Operation ?? "listar transacoes",
                        exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                        exception.ProviderDetail ?? "sem detalhe",
                        context.TraceIdentifier);
                    return ProblemasAssistente.Erro(context, 503, "pluggy_indisponivel",
                        "Não foi possível consultar as transações agora.");
                }

                await db.SaveChangesAsync(ct);
                return Results.Ok(new { importadas, proximaPagina = cursor });
            })
            .RequireAuthorization();

        app.MapGet("/api/assistente/open-finance/contas/{contaId:guid}/transacoes",
            async (Guid contaId, string? estado, string? revisao, AssistenteDbContext db,
                HttpContext context, CancellationToken ct) =>
            {
                if (!await db.ContasOpenFinance.AnyAsync(x => x.Id == contaId, ct))
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A conta não foi encontrada.");

                var consulta = db.TransacoesOpenFinance.Where(x => x.ContaId == contaId);
                if (!string.IsNullOrWhiteSpace(estado))
                    consulta = consulta.Where(x => x.Estado == estado);
                if (!string.IsNullOrWhiteSpace(revisao))
                    consulta = consulta.Where(x => x.Revisao == revisao);

                var transacoes = await consulta
                    .OrderByDescending(x => x.Data)
                    .Select(x => new
                    {
                        id = x.Id,
                        transactionId = x.TransactionId,
                        data = x.Data,
                        descricao = x.Descricao,
                        valor = x.Valor,
                        moeda = x.Moeda,
                        estado = x.Estado,
                        tipo = x.Tipo,
                        categoria = x.CategoriaPessoal,
                        descricaoPessoal = x.DescricaoPessoal,
                        revisao = x.Revisao,
                        requerConciliacao = x.RequerConciliacao,
                        atualizadaEm = x.AtualizadaEm
                    }).ToListAsync(ct);
                return Results.Ok(new { total = transacoes.Count, transacoes });
            })
            .RequireAuthorization();

        app.MapPatch("/api/assistente/open-finance/transacoes/{transacaoId:guid}/revisao",
            async (Guid transacaoId, HttpRequest httpRequest, AssistenteDbContext db,
                HttpContext context, CancellationToken ct) =>
            {
                RevisarTransacaoRequest? request;
                try
                {
                    request = await httpRequest.ReadFromJsonAsync<RevisarTransacaoRequest>(
                        cancellationToken: ct);
                }
                catch (Exception exception) when (exception is JsonException
                    or BadHttpRequestException
                    or InvalidOperationException)
                {
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos",
                        "O corpo da revisão contém JSON inválido.");
                }

                if (request is null)
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos",
                        "Informe os dados da revisão.");

                var transacao = await db.TransacoesOpenFinance
                    .SingleOrDefaultAsync(x => x.Id == transacaoId, ct);
                if (transacao is null)
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A transação não foi encontrada.");
                try
                {
                    transacao.Revisar(
                        request.Revisao,
                        request.Categoria,
                        request.DescricaoPessoal,
                        request.RequerConciliacao);
                    await db.SaveChangesAsync(ct);
                    return Results.Ok(new
                    {
                        id = transacao.Id,
                        revisao = transacao.Revisao,
                        categoria = transacao.CategoriaPessoal,
                        descricaoPessoal = transacao.DescricaoPessoal,
                        requerConciliacao = transacao.RequerConciliacao
                    });
                }
                catch (ArgumentException)
                {
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "Os dados de revisão são inválidos.");
                }
            })
            .RequireAuthorization();

        app.MapPost("/api/assistente/open-finance/connect-token",
            async (IPluggyClient pluggy, Finance.Infrastructure.Assistente.IPessoaAtual pessoa,
                HttpContext context, ILoggerFactory loggerFactory, CancellationToken ct) =>
            {
                try
                {
                    if (pessoa.Id == Guid.Empty)
                        return ProblemasAssistente.Erro(context, 401, "nao_autenticado", "Entre novamente para continuar.");

                    var token = await pluggy.CreateConnectTokenAsync(pessoa.Id.ToString(), ct);
                    return Results.Ok(new { accessToken = token.AccessToken });
                }
                catch (PluggyDependencyException exception)
                {
                    loggerFactory.CreateLogger("Finance.Pluggy").LogWarning(
                        "Falha ao criar token de conexao Pluggy. Operacao: {Operacao}; Status do provedor: {Status}; Correlacao: {Correlacao}",
                        exception.Operation ?? "desconhecida",
                        exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                        context.TraceIdentifier);
                    return ProblemasAssistente.Erro(context, 503,
                        "pluggy_indisponivel",
                        "Não foi possível iniciar a conexão do Open Finance agora.");
                }
            })
            .RequireAuthorization();

        app.MapGet("/api/assistente/open-finance/conexoes",
            async (Finance.Infrastructure.Assistente.OpenFinanceService service,
                HttpContext context, ILoggerFactory loggerFactory, CancellationToken ct) =>
            {
                try
                {
                    var connections = await service.ConsultarConexoesAsync(ct);
                    return Results.Ok(new
                    {
                        total = connections.Total,
                        conexoes = connections.Connections.Select(item => new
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
                    loggerFactory.CreateLogger("Finance.Pluggy").LogWarning(
                        "Falha ao consultar conexoes Pluggy. Operacao: {Operacao}; Status do provedor: {Status}; Detalhe: {Detalhe}; Correlacao: {Correlacao}",
                        exception.Operation ?? "desconhecida",
                        exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                        exception.ProviderDetail ?? "sem detalhe",
                        context.TraceIdentifier);
                    return ProblemasAssistente.Erro(context, 503,
                        "pluggy_indisponivel",
                        "Não foi possível consultar as conexões do Open Finance agora.");
                }
            })
            .RequireAuthorization();

        static bool EhNomeDoProvedor(string? nome) =>
            string.IsNullOrWhiteSpace(nome)
            || nome.Contains("pluggy", StringComparison.OrdinalIgnoreCase)
            || nome.Equals("Instituição bancária", StringComparison.OrdinalIgnoreCase);
    }
}

public sealed record RegistrarConexaoRequest(string ItemId, string? Instituicao = null, string? Estado = null);

public sealed record RevisarTransacaoRequest(
    string Revisao,
    string? Categoria = null,
    string? DescricaoPessoal = null,
    bool? RequerConciliacao = null);
