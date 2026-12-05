using System.Text.Json;
using Finance.Infrastructure.Pluggy;
using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace Finance.Api.Assistente;

public static class PluggyEndpoints
{
    private static readonly HashSet<string> CategoriasIniciais = new(StringComparer.OrdinalIgnoreCase)
    {
        "Alimentação", "Moradia", "Transporte", "Saúde", "Educação", "Lazer",
        "Assinaturas", "Salário", "Transferência", "Investimentos", "Outros"
    };

    private static string NormalizarChaveCategoria(string valor)
    {
        var semAcentos = new string(valor.Trim().Normalize(NormalizationForm.FormD)
            .Where(caractere => CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
            .ToArray());
        return semAcentos.ToLowerInvariant();
    }

    private static string? CategoriaCanonica(string? categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria)) return null;
        var chave = NormalizarChaveCategoria(categoria);
        return CategoriasIniciais.FirstOrDefault(x => NormalizarChaveCategoria(x) == chave);
    }

    private static string ChaveEstabelecimento(string descricao)
        => new string(descricao.ToUpperInvariant().Where(char.IsLetter).ToArray()).Trim();

    private static string? MascararNumero(string? numero)
    {
        if (string.IsNullOrWhiteSpace(numero)) return null;
        var normalizado = numero.Trim();
        return normalizado.Length <= 4 ? "••••" : "•••• " + normalizado[^4..];
    }

    public static void MapearPluggy(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/assistente/open-finance")
            .RequireAuthorization().AddEndpointFilter<PropriedadeOpenFinanceFilter>();
        grupo.MapPost("/conexoes",
            async (RegistrarConexaoRequest request, AssistenteDbContext db, IPessoaAtual pessoa,
                IPluggyClient pluggy, PropriedadeOpenFinance propriedade, ILoggerFactory loggerFactory, HttpContext context, CancellationToken ct) =>
            {
                if (pessoa.Id == Guid.Empty)
                    return ProblemasAssistente.Erro(context, 401, "nao_autenticado", "Entre novamente para continuar.");
                if (string.IsNullOrWhiteSpace(request.ItemId) || request.ItemId.Trim().Length > 200)
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "O identificador da conexão é inválido.");

                var itemId = request.ItemId.Trim();
                PluggyItem item;
                try
                {
                    item = await pluggy.GetItemAsync(itemId, ct);
                    if (item.Id != itemId || !propriedade.PertenceAPessoa(item))
                        return ProblemasAssistente.Erro(context, 403, "conexao_nao_autorizada", "A conexão não está vinculada à sua pessoa.");
                }
                catch (PluggyDependencyException exception)
                {
                    loggerFactory.CreateLogger("Finance.Pluggy").LogWarning(
                        "Não foi possível enriquecer a conexão {ItemId}. Operacao: {Operacao}; Status do provedor: {Status}; Correlacao: {Correlacao}",
                        itemId,
                        exception.Operation ?? "listar conexoes",
                        exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                        context.TraceIdentifier);
                    return ProblemasAssistente.Erro(context, 503, "pluggy_indisponivel", "Não foi possível validar a conexão agora.");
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

        grupo.MapGet("/conexoes-salvas",
            async (AssistenteDbContext db, IPluggyClient pluggy, PropriedadeOpenFinance propriedade, ILoggerFactory loggerFactory,
                HttpContext context, CancellationToken ct) =>
            {
                var conexoes = await db.ConexoesOpenFinance.ToListAsync(ct);
                var autorizadas = new List<Finance.Domain.Assistente.ConexaoOpenFinance>();
                foreach (var conexao in conexoes)
                {
                    try
                    {
                        var item = await pluggy.GetItemAsync(conexao.ItemId, ct);
                        if (item.Id != conexao.ItemId || !propriedade.PertenceAPessoa(item)) continue;
                        autorizadas.Add(conexao);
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
                        return ProblemasAssistente.Erro(context, 503, "pluggy_indisponivel", "Não foi possível validar as conexões salvas agora.");
                    }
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
            })
            .RequireAuthorization();

        grupo.MapGet("/conexoes-locais",
            async (AssistenteDbContext db, Finance.Infrastructure.Assistente.IPessoaAtual pessoa,
                CancellationToken ct) =>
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
            })
            .RequireAuthorization();

        grupo.MapDelete("/conexoes/{conexaoId:guid}",
            async (Guid conexaoId, AssistenteDbContext db,
                Finance.Infrastructure.Assistente.IPessoaAtual pessoa, HttpContext context,
                CancellationToken ct) =>
            {
                var conexao = await db.ConexoesOpenFinance.SingleOrDefaultAsync(
                    x => x.Id == conexaoId && x.PessoaId == pessoa.Id, ct);
                if (conexao is null)
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A conexão não foi encontrada.");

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
            })
            .RequireAuthorization();

        grupo.MapPost("/conexoes/{conexaoId:guid}/contas/sincronizar",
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
                        "Falha ao listar contas da conexão {ConexaoId}. Operacao: {Operacao}; Status do provedor: {Status}; Correlacao: {Correlacao}",
                        conexaoId,
                        exception.Operation ?? "listar contas",
                        exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                        context.TraceIdentifier);
                    return ProblemasAssistente.Erro(context, 503, "pluggy_indisponivel",
                        "Não foi possível consultar as contas agora.");
                }

                var atuais = await db.ContasOpenFinance
                    .Where(x => x.ConexaoId == conexao.Id)
                    .ToDictionaryAsync(x => x.AccountId, ct);
                foreach (var externa in contasExternas.Results)
                {
                    if (string.IsNullOrWhiteSpace(externa.Id) || externa.ItemId != conexao.ItemId)
                        throw new PluggyDependencyException("Conta externa sem vínculo válido.");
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

        grupo.MapGet("/conexoes/{conexaoId:guid}/contas",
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

        grupo.MapPost("/contas/{contaId:guid}/transacoes/sincronizar",
            async (Guid contaId, AssistenteDbContext db, IPluggyClient pluggy,
                HttpContext context, ILoggerFactory loggerFactory, CancellationToken ct) =>
            {
                var conta = await db.ContasOpenFinance
                    .SingleOrDefaultAsync(x => x.Id == contaId, ct);
                if (conta is null)
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A conta não foi encontrada.");

                var importadas = 0;
                var atuais = await db.TransacoesOpenFinance
                    .Where(x => x.ContaId == conta.Id)
                    .ToDictionaryAsync(x => x.TransactionId, ct);
                var idsProcessados = atuais.Keys.ToHashSet(StringComparer.Ordinal);
                try
                {
                    await foreach (var externa in LeitorTransacoesPluggy.LerTodasAsync(pluggy, conta.AccountId, ct))
                    {
                        if (string.IsNullOrWhiteSpace(externa.Id)
                            || !string.Equals(externa.AccountId, conta.AccountId, StringComparison.Ordinal)
                            || string.IsNullOrWhiteSpace(externa.Description)
                            || string.IsNullOrWhiteSpace(externa.CurrencyCode))
                            throw new PluggyDependencyException("Transação externa incompleta ou de outra conta.");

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
                            var regra = await db.RegrasCategoriaEstabelecimento.SingleOrDefaultAsync(x => x.PessoaId == conta.PessoaId && x.ChaveEstabelecimento == ChaveEstabelecimento(externa.Description), ct);
                            atual.SugerirCategoria(regra?.Categoria ?? ClassificadorCategorias.Sugerir(externa.Description, externa.Amount, externa.Type));
                        }

                        else if (idsProcessados.Add(externa.Id))
                        {
                            var transacao = new Finance.Domain.Assistente.TransacaoOpenFinance(
                                Guid.NewGuid(), conta.PessoaId, conta.Id, externa.Id,
                                externa.Date, externa.Description, externa.Amount,
                                externa.CurrencyCode, externa.Status, externa.Type,
                                DateTimeOffset.UtcNow);
                            var regra = await db.RegrasCategoriaEstabelecimento.SingleOrDefaultAsync(x => x.PessoaId == conta.PessoaId && x.ChaveEstabelecimento == ChaveEstabelecimento(externa.Description), ct);
                            transacao.SugerirCategoria(regra?.Categoria ?? ClassificadorCategorias.Sugerir(externa.Description, externa.Amount, externa.Type));
                            db.TransacoesOpenFinance.Add(transacao);
                            importadas++;
                        }

                    }
                }
                catch (PluggyDependencyException exception)
                {
                    loggerFactory.CreateLogger("Finance.Pluggy").LogWarning(
                        "Falha ao listar transacoes da conta {ContaId}. Operacao: {Operacao}; Status do provedor: {Status}; Correlacao: {Correlacao}",
                        contaId,
                        exception.Operation ?? "listar transacoes",
                        exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                        context.TraceIdentifier);
                    return ProblemasAssistente.Erro(context, 503, "pluggy_indisponivel",
                        "Não foi possível consultar as transações agora.");
                }

                await db.SaveChangesAsync(ct);
                return Results.Ok(new { importadas, proximaPagina = (string?)null, completa = true });
            })
            .RequireAuthorization();

        grupo.MapGet("/contas/{contaId:guid}/transacoes",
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

        grupo.MapGet("/historico/opcoes-filtro",
            async (AssistenteDbContext db, Finance.Infrastructure.Assistente.IPessoaAtual pessoa,
                CancellationToken ct) =>
            {
                var instituicoes = await db.ConexoesOpenFinance
                    .Where(x => x.PessoaId == pessoa.Id && db.ContasOpenFinance.Any(a => a.ConexaoId == x.Id
                        && db.TransacoesOpenFinance.Any(t => t.ContaId == a.Id)))
                    .OrderBy(x => x.Instituicao)
                    .Select(x => new { id = x.Id, nome = x.Instituicao ?? "Instituição conectada" })
                    .ToListAsync(ct);
                var contas = await db.ContasOpenFinance
                    .Where(x => x.PessoaId == pessoa.Id && db.TransacoesOpenFinance.Any(t => t.ContaId == x.Id))
                    .OrderBy(x => x.Nome)
                    .Select(x => new { id = x.Id, conexaoId = x.ConexaoId, nome = x.Nome ?? "Conta", tipo = x.Tipo })
                    .ToListAsync(ct);
                // O filtro deve oferecer somente categorias que ja foram atribuidas a
                // movimentacoes desta pessoa. A lista completa continua disponivel no
                // detalhe da movimentacao, onde a pessoa faz a classificacao.
                var categoriasSalvas = await db.TransacoesOpenFinance
                    .Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal != null)
                    .Select(x => x.CategoriaPessoal!)
                    .Distinct()
                    .ToListAsync(ct);
                var categorias = categoriasSalvas
                    .Select(CategoriaCanonica)
                    .OfType<string>()
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x)
                    .ToArray();
                return Results.Ok(new { instituicoes, contas, categorias });
            })
            .RequireAuthorization();

        grupo.MapPost("/historico/categorias/sugerir",
            async (AssistenteDbContext db, Finance.Infrastructure.Assistente.IPessoaAtual pessoa,
                HttpContext context, CancellationToken ct) =>
            {
                if (pessoa.Id == Guid.Empty)
                    return ProblemasAssistente.Erro(context, 401, "nao_autenticado", "Entre novamente para continuar.");

                var transacoes = await db.TransacoesOpenFinance
                    .Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal == null)
                    .ToListAsync(ct);
                var classificadas = 0;
                foreach (var transacao in transacoes)
                {
                    if (transacao.SugerirCategoria(ClassificadorCategorias.Sugerir(transacao.Descricao, transacao.Valor, transacao.Tipo)))
                        classificadas++;
                }
                if (classificadas > 0) await db.SaveChangesAsync(ct);
                return Results.Ok(new { classificadas, semSugestao = transacoes.Count - classificadas });
            })
            .RequireAuthorization();

        grupo.MapPost("/historico/estabelecimentos/enriquecer",
            async (AssistenteDbContext db, Finance.Infrastructure.Assistente.IPessoaAtual pessoa,
                EnriquecimentoCnpjService enriquecimento, HttpContext context, CancellationToken ct) =>
            {
                if (pessoa.Id == Guid.Empty)
                    return ProblemasAssistente.Erro(context, 401, "nao_autenticado", "Entre novamente para continuar.");

                var descricoes = await db.TransacoesOpenFinance
                    .Where(x => x.PessoaId == pessoa.Id)
                    .Select(x => x.Descricao)
                    .Distinct()
                    .ToListAsync(ct);
                var enriquecidos = 0;
                foreach (var descricao in descricoes)
                    if (await enriquecimento.ConsultarAsync(descricao, ct) is not null) enriquecidos++;
                return Results.Ok(new { enriquecidos, analisados = descricoes.Count });
            })
            .RequireAuthorization();

        grupo.MapPost("/historico/regras-categoria/reaplicar",
            async (AssistenteDbContext db, Finance.Infrastructure.Assistente.IPessoaAtual pessoa, CancellationToken ct) =>
            {
                var regras = await db.RegrasCategoriaEstabelecimento.ToListAsync(ct);
                var transacoes = await db.TransacoesOpenFinance.Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal == null).ToListAsync(ct);
                var aplicadas = 0;
                foreach (var transacao in transacoes)
                {
                    var regra = regras.FirstOrDefault(x => x.ChaveEstabelecimento == ChaveEstabelecimento(transacao.Descricao));
                    if (regra is not null && transacao.SugerirCategoria(regra.Categoria)) aplicadas++;
                }
                if (aplicadas > 0) await db.SaveChangesAsync(ct);
                return Results.Ok(new { aplicadas });
            }).RequireAuthorization();

        grupo.MapGet("/historico/regras-categoria", async (AssistenteDbContext db, CancellationToken ct) =>
            Results.Ok(new { regras = await db.RegrasCategoriaEstabelecimento.OrderBy(x => x.ChaveEstabelecimento)
                .Select(x => new { id = x.Id, estabelecimento = x.ChaveEstabelecimento, categoria = x.Categoria }).ToListAsync(ct) })).RequireAuthorization();

        grupo.MapDelete("/historico/regras-categoria/{id:guid}", async (Guid id, AssistenteDbContext db, CancellationToken ct) =>
        {
            var regra = await db.RegrasCategoriaEstabelecimento.SingleOrDefaultAsync(x => x.Id == id, ct);
            if (regra is null) return Results.NotFound();
            db.RegrasCategoriaEstabelecimento.Remove(regra); await db.SaveChangesAsync(ct); return Results.NoContent();
        }).RequireAuthorization();

        grupo.MapGet("/historico/transacoes",
            async ([AsParameters] HistoricoTransacoesQuery request, AssistenteDbContext db,
                Finance.Infrastructure.Assistente.IPessoaAtual pessoa, TimeProvider clock,
                HttpContext context, CancellationToken ct) =>
            {
                if (pessoa.Id == Guid.Empty)
                    return ProblemasAssistente.Erro(context, 401, "nao_autenticado", "Entre novamente para continuar.");
                if (request.Pagina < 1 || request.Pagina > 10_000)
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "A página deve ser maior que zero.");
                if (!HistoricoTransacoesQuery.SentidoValido(request.Sentido)
                    || !HistoricoTransacoesQuery.RevisaoValida(request.Revisao))
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "Os filtros informados são inválidos.");

                var hoje = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
                var dataInicial = request.DataInicial ?? hoje.AddDays(-30);
                var dataFinal = request.DataFinal ?? hoje;
                if (dataInicial > dataFinal)
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "A data inicial deve ser anterior ou igual à data final.");

                if (request.InstituicaoId.HasValue && !await db.ConexoesOpenFinance
                    .AnyAsync(x => x.Id == request.InstituicaoId && x.PessoaId == pessoa.Id, ct))
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A instituição não foi encontrada.");
                if (request.ContaId.HasValue && !await db.ContasOpenFinance
                    .AnyAsync(x => x.Id == request.ContaId && x.PessoaId == pessoa.Id
                        && (!request.InstituicaoId.HasValue || x.ConexaoId == request.InstituicaoId), ct))
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A conta não foi encontrada.");

                var inicio = new DateTimeOffset(dataInicial.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
                var fimExclusivo = new DateTimeOffset(dataFinal.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
                var busca = string.IsNullOrWhiteSpace(request.Busca) ? null : request.Busca.Trim().ToLowerInvariant();
                var categoria = CategoriaCanonica(request.Categoria);
                if (!string.IsNullOrWhiteSpace(request.Categoria) && categoria is null)
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "A categoria informada é inválida.");
                var consulta = from transacao in db.TransacoesOpenFinance
                               join conta in db.ContasOpenFinance on transacao.ContaId equals conta.Id
                               join conexao in db.ConexoesOpenFinance on conta.ConexaoId equals conexao.Id
                               where transacao.PessoaId == pessoa.Id && transacao.Data >= inicio && transacao.Data < fimExclusivo
                               select new { transacao, conta, conexao };
                if (request.InstituicaoId.HasValue) consulta = consulta.Where(x => x.conexao.Id == request.InstituicaoId.Value);
                if (request.ContaId.HasValue) consulta = consulta.Where(x => x.conta.Id == request.ContaId.Value);
                if (request.Sentido == "entrada") consulta = consulta.Where(x => x.transacao.Valor > 0m);
                if (request.Sentido == "saida") consulta = consulta.Where(x => x.transacao.Valor < 0m);
                if (!string.IsNullOrWhiteSpace(request.Revisao)) consulta = consulta.Where(x => x.transacao.Revisao == request.Revisao);
                if (categoria is not null)
                {
                    var chaveCategoria = NormalizarChaveCategoria(categoria);
                    var categoriaMinuscula = categoria.ToLowerInvariant();
                    consulta = consulta.Where(x => x.transacao.CategoriaPessoal != null
                        && (x.transacao.CategoriaPessoal.ToLower() == categoriaMinuscula
                            || x.transacao.CategoriaPessoal.ToLower() == chaveCategoria));
                }
                if (busca is not null) consulta = consulta.Where(x => x.transacao.Descricao.ToLower().Contains(busca)
                    || (x.transacao.DescricaoPessoal != null && x.transacao.DescricaoPessoal.ToLower().Contains(busca)));

                const int itensPorPagina = 25;
                var total = await consulta.CountAsync(ct);
                var itens = await consulta.OrderByDescending(x => x.transacao.Data).ThenByDescending(x => x.transacao.Id)
                    .Skip((request.Pagina - 1) * itensPorPagina).Take(itensPorPagina)
                    .Select(x => new
                    {
                        id = x.transacao.Id, data = x.transacao.Data, descricao = x.transacao.Descricao,
                        descricaoPessoal = x.transacao.DescricaoPessoal, valor = x.transacao.Valor, moeda = x.transacao.Moeda,
                        estado = x.transacao.Estado, tipo = x.transacao.Tipo, categoria = x.transacao.CategoriaPessoal,
                        revisao = x.transacao.Revisao, requerConciliacao = x.transacao.RequerConciliacao,
                        contaId = x.conta.Id, contaNome = x.conta.Nome, contaTipo = x.conta.Tipo, contaNumero = x.conta.Numero,
                        instituicaoId = x.conexao.Id, instituicaoNome = x.conexao.Instituicao
                    }).ToListAsync(ct);
                return Results.Ok(new
                {
                    total, pagina = request.Pagina, itensPorPagina, temPaginaAnterior = request.Pagina > 1,
                    temProximaPagina = request.Pagina * itensPorPagina < total,
                    filtrosAplicados = new { dataInicial, dataFinal, request.InstituicaoId, request.ContaId, request.Sentido, request.Revisao, categoria = request.Categoria?.Trim(), busca = request.Busca?.Trim() },
                    transacoes = itens.Select(x => new
                    {
                        x.id, x.data, x.descricao, x.descricaoPessoal, x.valor, x.moeda,
                        sentido = x.valor > 0m ? "entrada" : x.valor < 0m ? "saida" : "neutro",
                        x.estado, x.tipo, x.categoria, x.revisao, x.requerConciliacao,
                        conta = new { id = x.contaId, nome = x.contaNome ?? "Conta", tipo = x.contaTipo, numeroMascarado = MascararNumero(x.contaNumero) },
                        instituicao = new { id = x.instituicaoId, nome = x.instituicaoNome ?? "Instituição conectada" }
                    })
                });
            })
            .RequireAuthorization();

        grupo.MapGet("/historico/resumo-categorias",
            async (DateOnly? dataInicial, DateOnly? dataFinal, Guid? contaId, string? fonte, string? moeda,
                AssistenteDbContext db, Finance.Infrastructure.Assistente.IPessoaAtual pessoa,
                HttpContext context, CancellationToken ct) =>
            {
                var fim = dataFinal ?? DateOnly.FromDateTime(DateTime.UtcNow);
                var inicio = dataInicial ?? fim.AddMonths(-1);
                if (inicio > fim)
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "A data inicial deve ser anterior à data final.");

                var fonteEscolhida = string.IsNullOrWhiteSpace(fonte) ? "contas" : fonte.Trim().ToLowerInvariant();
                if (fonteEscolhida is not ("contas" or "cartoes" or "todas"))
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "Informe uma fonte válida para a análise.");

                var consulta = from transacao in db.TransacoesOpenFinance
                               join conta in db.ContasOpenFinance on transacao.ContaId equals conta.Id
                               where transacao.PessoaId == pessoa.Id && conta.PessoaId == pessoa.Id
                                   && transacao.Valor < 0m && transacao.Revisao != "descartada"
                                   && (transacao.Tipo == null || transacao.Tipo.ToUpper() != "TRANSFER")
                                   && transacao.Data >= inicio.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
                                   && transacao.Data < fim.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
                               select new { transacao, conta };

                if (contaId.HasValue)
                {
                    var existe = await db.ContasOpenFinance.AnyAsync(x => x.Id == contaId && x.PessoaId == pessoa.Id, ct);
                    if (!existe) return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A conta não foi encontrada.");
                    consulta = consulta.Where(x => x.conta.Id == contaId.Value);
                }
                else if (fonteEscolhida != "todas")
                {
                    var tipo = fonteEscolhida == "contas" ? "BANK" : "CREDIT";
                    consulta = consulta.Where(x => x.conta.Tipo == tipo);
                }

                var moedas = await consulta.Select(x => x.transacao.Moeda).Distinct().OrderBy(x => x).ToListAsync(ct);
                var moedaEscolhida = string.IsNullOrWhiteSpace(moeda)
                    ? moedas.FirstOrDefault(x => x == "BRL") ?? moedas.FirstOrDefault()
                    : moeda.Trim().ToUpperInvariant();
                if (moedaEscolhida is not null && !moedas.Contains(moedaEscolhida, StringComparer.OrdinalIgnoreCase))
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A moeda não possui movimentações disponíveis.");

                consulta = consulta.Where(x => x.transacao.Moeda == moedaEscolhida);
                var grupos = await consulta.GroupBy(x => x.transacao.CategoriaPessoal ?? "Sem categoria")
                    .Select(x => new { Categoria = x.Key, Valor = x.Sum(item => -item.transacao.Valor) })
                    .OrderByDescending(x => x.Valor).ToListAsync(ct);
                var total = grupos.Sum(x => x.Valor);
                return Results.Ok(new
                {
                    fonte = fonteEscolhida, moeda = moedaEscolhida, dataInicial = inicio, dataFinal = fim, total,
                    categorias = grupos.Select(x => new { categoria = x.Categoria, valor = x.Valor,
                        percentual = total == 0m ? 0m : decimal.Round(x.Valor * 100m / total, 2) }),
                    observacao = "Dados importados; não representam saldo oficial. Transferências internas não entram no total."
                });
            }).RequireAuthorization();

        grupo.MapGet("/historico/resumo-mensal",
            async (int? meses, string? moeda, Guid? contaId, string? fonte, AssistenteDbContext db,
                Finance.Infrastructure.Assistente.IPessoaAtual pessoa, TimeProvider clock,
                HttpContext context, CancellationToken ct) =>
            {
                var quantidadeMeses = meses ?? 6;
                if (quantidadeMeses is < 1 or > 24)
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "Informe entre 1 e 24 meses.");

                var fonteEscolhida = string.IsNullOrWhiteSpace(fonte) ? "contas" : fonte.Trim().ToLowerInvariant();
                if (fonteEscolhida is not ("contas" or "cartoes" or "todas"))
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "Informe uma fonte válida para o resumo.");

                var transacoes = db.TransacoesOpenFinance.Where(x => x.PessoaId == pessoa.Id);
                if (contaId.HasValue)
                {
                    var contaDaPessoa = await db.ContasOpenFinance
                        .AnyAsync(x => x.Id == contaId.Value && x.PessoaId == pessoa.Id, ct);
                    if (!contaDaPessoa)
                        return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A conta não foi encontrada.");
                    transacoes = transacoes.Where(x => x.ContaId == contaId.Value);
                }
                else if (fonteEscolhida != "todas")
                {
                    var tipoConta = fonteEscolhida == "contas" ? "BANK" : "CREDIT";
                    var contasDaFonte = db.ContasOpenFinance
                        .Where(x => x.PessoaId == pessoa.Id && x.Tipo == tipoConta)
                        .Select(x => x.Id);
                    transacoes = transacoes.Where(x => contasDaFonte.Contains(x.ContaId));
                }

                var moedas = await transacoes
                    .Select(x => x.Moeda).Distinct().OrderBy(x => x).ToListAsync(ct);
                var moedaEscolhida = string.IsNullOrWhiteSpace(moeda)
                    ? moedas.FirstOrDefault(x => x == "BRL") ?? moedas.FirstOrDefault()
                    : moeda.Trim().ToUpperInvariant();
                if (moedaEscolhida is not null && !moedas.Contains(moedaEscolhida, StringComparer.OrdinalIgnoreCase))
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A moeda não possui movimentações disponíveis.");

                var hoje = clock.GetUtcNow().UtcDateTime;
                var primeiroMes = new DateTimeOffset(hoje.Year, hoje.Month, 1, 0, 0, 0, TimeSpan.Zero)
                    .AddMonths(1 - quantidadeMeses);
                var dados = await transacoes
                    .Where(x => x.Moeda == moedaEscolhida && x.Data >= primeiroMes
                        && x.Revisao != "descartada"
                        && (x.Tipo == null || x.Tipo.ToUpper() != "TRANSFER"))
                    .GroupBy(x => new { x.Data.Year, x.Data.Month })
                    .Select(x => new
                    {
                        x.Key.Year,
                        x.Key.Month,
                        entradas = x.Sum(t => t.Valor > 0m ? t.Valor : 0m),
                        saidas = x.Sum(t => t.Valor < 0m ? -t.Valor : 0m)
                    }).ToListAsync(ct);
                var resumo = Enumerable.Range(0, quantidadeMeses).Select(indice =>
                {
                    var mes = primeiroMes.AddMonths(indice);
                    var encontrado = dados.SingleOrDefault(x => x.Year == mes.Year && x.Month == mes.Month);
                    var entradas = encontrado?.entradas ?? 0m;
                    var saidas = encontrado?.saidas ?? 0m;
                    return new { mes = mes.ToString("yyyy-MM"), entradas, saidas, resultado = entradas - saidas };
                });
                return Results.Ok(new { fonte = fonteEscolhida, moeda = moedaEscolhida, meses = quantidadeMeses, resumo, moedas });
            })
            .RequireAuthorization();

        grupo.MapPatch("/transacoes/{transacaoId:guid}/revisao",
            async (Guid transacaoId, HttpRequest httpRequest, AssistenteDbContext db,
                IPessoaAtual pessoa, HttpContext context, CancellationToken ct) =>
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
                var categoria = CategoriaCanonica(request.Categoria);
                if (!string.IsNullOrWhiteSpace(request.Categoria) && categoria is null)
                    return ProblemasAssistente.Erro(context, 422, "dados_invalidos", "Informe uma categoria válida.");

                var transacao = await db.TransacoesOpenFinance
                    .SingleOrDefaultAsync(x => x.Id == transacaoId && x.PessoaId == pessoa.Id, ct);
                if (transacao is null)
                    return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "A transação não foi encontrada.");
                try
                {
                    transacao.Revisar(
                        request.Revisao,
                        categoria,
                        request.DescricaoPessoal,
                        request.RequerConciliacao);
                    if (categoria is not null)
                    {
                        var chave = ChaveEstabelecimento(transacao.Descricao);
                        if (chave.Length >= 3)
                        {
                            var regra = await db.RegrasCategoriaEstabelecimento
                                .SingleOrDefaultAsync(x => x.PessoaId == pessoa.Id && x.ChaveEstabelecimento == chave, ct);
                            if (regra is null)
                                db.RegrasCategoriaEstabelecimento.Add(new Finance.Domain.Assistente.RegraCategoriaEstabelecimento(Guid.NewGuid(), pessoa.Id, chave, categoria));
                            else regra.AtualizarCategoria(categoria);
                        }
                    }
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

        grupo.MapPost("/connect-token",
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

        grupo.MapGet("/conexoes",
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
                        "Falha ao consultar conexoes Pluggy. Operacao: {Operacao}; Status do provedor: {Status}; Correlacao: {Correlacao}",
                        exception.Operation ?? "desconhecida",
                        exception.ProviderStatusCode?.ToString() ?? "desconhecido",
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

public sealed record HistoricoTransacoesQuery(
    int Pagina = 1,
    DateOnly? DataInicial = null,
    DateOnly? DataFinal = null,
    Guid? InstituicaoId = null,
    Guid? ContaId = null,
    string? Sentido = null,
    string? Revisao = null,
    string? Categoria = null,
    string? Busca = null)
{
    public static bool SentidoValido(string? sentido) => string.IsNullOrWhiteSpace(sentido)
        || sentido is "entrada" or "saida";

    public static bool RevisaoValida(string? revisao) => string.IsNullOrWhiteSpace(revisao)
        || revisao is "pendente" or "confirmada" or "descartada" or "requer_conciliacao";
}
