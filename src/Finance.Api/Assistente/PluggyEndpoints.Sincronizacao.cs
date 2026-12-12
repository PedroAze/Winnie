using System.Text.Json;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

public static partial class PluggyEndpoints
{
    private static void MapearSincronizacao(RouteGroupBuilder grupo)
    {
        grupo.MapPost("/conexoes/{conexaoId:guid}/contas/sincronizar", SincronizarContasAsync);
        grupo.MapGet("/conexoes/{conexaoId:guid}/contas", ListarContasAsync);
        grupo.MapPost("/contas/{contaId:guid}/transacoes/sincronizar", SincronizarTransacoesAsync);
        grupo.MapGet("/contas/{contaId:guid}/transacoes", ListarTransacoesAsync);
        grupo.MapPatch("/transacoes/{transacaoId:guid}/revisao", RevisarTransacaoAsync);
    }

    private static async Task<IResult> SincronizarContasAsync(
        Guid conexaoId, AssistantDbContext db, IPluggyClient pluggy, HttpContext context, CancellationToken ct)
    {
        var conexao = await db.OpenFinanceConnections.SingleOrDefaultAsync(x => x.Id == conexaoId, ct);
        if (conexao is null) return NaoEncontrado(context, "A conexão não foi encontrada.");

        PluggyAccountsResponse contasExternas;
        try
        {
            contasExternas = await pluggy.ListAccountsAsync(conexao.ProviderItemId, ct);
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyIndisponivel(context, exception, "listar contas", conexaoId,
                "Não foi possível consultar as contas agora.");
        }

        var atuais = await db.OpenFinanceAccounts
            .Where(x => x.ConnectionId == conexao.Id)
            .ToDictionaryAsync(x => x.ProviderAccountId, ct);
        var agora = DateTimeOffset.UtcNow;
        foreach (var externa in contasExternas.Results)
        {
            // Conta sem id ou de outro item indica resposta corrompida: aborta tudo (503 no filtro).
            if (string.IsNullOrWhiteSpace(externa.Id) || externa.ItemId != conexao.ProviderItemId)
                throw new PluggyDependencyException("Conta externa sem vínculo válido.");

            var tipo = externa.Type ?? "desconhecido";
            if (atuais.TryGetValue(externa.Id, out var atual))
            {
                atual.Update(tipo, externa.Subtype, externa.Number, externa.Name,
                    externa.MarketingName, externa.Balance, externa.CurrencyCode, agora);
            }
            else
            {
                db.OpenFinanceAccounts.Add(new OpenFinanceAccount(
                    Guid.NewGuid(), conexao.PersonId, conexao.Id, externa.Id,
                    tipo, externa.Subtype, externa.Number, externa.Name, externa.MarketingName,
                    externa.Balance, externa.CurrencyCode, agora));
            }
        }

        var nomeInstituicao = contasExternas.Results
            .Select(x => x.Name)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
        if (EhNomeDoProvedor(conexao.Institution) && nomeInstituicao is not null)
            conexao.Update(nomeInstituicao, conexao.Status, conexao.ProviderUpdatedAt);

        await db.SaveChangesAsync(ct);
        return Results.Ok(new { total = contasExternas.Total });
    }

    private static async Task<IResult> ListarContasAsync(
        Guid conexaoId, AssistantDbContext db, HttpContext context, CancellationToken ct)
    {
        if (!await db.OpenFinanceConnections.AnyAsync(x => x.Id == conexaoId, ct))
            return NaoEncontrado(context, "A conexão não foi encontrada.");

        var contas = await db.OpenFinanceAccounts
            .Where(x => x.ConnectionId == conexaoId)
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                id = x.Id,
                accountId = x.ProviderAccountId,
                tipo = x.Type,
                subtipo = x.Subtype,
                numero = x.Number,
                nome = x.Name,
                nomeComercial = x.MarketingName,
                saldo = x.Balance,
                moeda = x.Currency,
                atualizadaEm = x.UpdatedAt
            }).ToListAsync(ct);
        return Results.Ok(new { total = contas.Count, contas });
    }

    /// <summary>
    /// Importa todas as páginas de transações da conta. Cada transação recebe uma
    /// categoria sugerida: primeiro pela regra que a pessoa já ensinou para aquele
    /// estabelecimento, depois pelo classificador por palavras-chave.
    /// </summary>
    private static async Task<IResult> SincronizarTransacoesAsync(
        Guid contaId, AssistantDbContext db, IPluggyClient pluggy, ReconciliationService conciliacao,
        HttpContext context, CancellationToken ct)
    {
        var conta = await db.OpenFinanceAccounts.SingleOrDefaultAsync(x => x.Id == contaId, ct);
        if (conta is null) return NaoEncontrado(context, "A conta não foi encontrada.");

        var atuais = await db.OpenFinanceTransactions
            .Where(x => x.AccountId == conta.Id)
            .ToDictionaryAsync(x => x.ProviderTransactionId, ct);
        // Carregadas uma vez: antes era uma consulta ao banco por transação importada.
        var regras = await db.MerchantCategoryRules
            .ToDictionaryAsync(x => x.MerchantKey, x => x.Category, StringComparer.Ordinal, ct);
        var idsProcessados = atuais.Keys.ToHashSet(StringComparer.Ordinal);
        var importadas = 0;
        try
        {
            await foreach (var externa in PluggyTransactionReader.ReadAllAsync(pluggy, conta.ProviderAccountId, ct))
            {
                // Inline de propósito: assim o compilador sabe que Description/CurrencyCode não são nulos.
                if (string.IsNullOrWhiteSpace(externa.Id)
                    || !string.Equals(externa.AccountId, conta.ProviderAccountId, StringComparison.Ordinal)
                    || string.IsNullOrWhiteSpace(externa.Description)
                    || string.IsNullOrWhiteSpace(externa.CurrencyCode))
                    throw new PluggyDependencyException("Transação externa incompleta ou de outra conta.");

                var agora = DateTimeOffset.UtcNow;
                if (atuais.TryGetValue(externa.Id, out var atual))
                {
                    atual.Update(externa.Date, externa.Description, externa.Amount,
                        externa.CurrencyCode, externa.Status, externa.Type, agora);
                    atual.SuggestCategory(SugerirCategoria(atual, regras));
                }
                else if (idsProcessados.Add(externa.Id))
                {
                    var nova = new OpenFinanceTransaction(
                        Guid.NewGuid(), conta.PersonId, conta.Id, externa.Id,
                        externa.Date, externa.Description, externa.Amount,
                        externa.CurrencyCode, externa.Status, externa.Type, agora);
                    nova.SuggestCategory(SugerirCategoria(nova, regras));
                    db.OpenFinanceTransactions.Add(nova);
                    importadas++;
                }
            }
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyIndisponivel(context, exception, "listar transações", contaId,
                "Não foi possível consultar as transações agora.");
        }

        await db.SaveChangesAsync(ct);
        // Depois de salvar: a outra ponta de uma transferência pode estar em outra conta já importada.
        var conciliacaoFeita = await conciliacao.ReconcileAsync(ct);
        return Results.Ok(new
        {
            importadas, conciliadas = conciliacaoFeita.PairsFormed, paresDesfeitos = conciliacaoFeita.PairsUndone,
            proximaPagina = (string?)null, completa = true
        });
    }

    // Usa o ValorEfetivo: no cartão o valor do banco vem com o sinal invertido (spec 019),
    // e "salário só para entradas" precisa do sentido real.
    private static string? SugerirCategoria(OpenFinanceTransaction transacao, IReadOnlyDictionary<string, string> regras)
    {
        var chave = CategoriasPessoais.ChaveDeRegra(transacao.Description);
        return (chave is null ? null : regras.GetValueOrDefault(chave))
            ?? ClassificadorCategorias.Sugerir(transacao.Description, transacao.SignedAmount, transacao.Type);
    }

    private const int ItensPorPaginaTransacoes = 50;

    /// <summary>Transações de uma conta, da mais recente para a mais antiga, 50 por página.</summary>
    private static async Task<IResult> ListarTransacoesAsync(
        Guid contaId, string? estado, string? revisao, int? pagina,
        AssistantDbContext db, HttpContext context, CancellationToken ct)
    {
        var numeroPagina = pagina ?? 1;
        if (numeroPagina is < 1 or > 10_000)
            return DadosInvalidos(context, "A página deve estar entre 1 e 10000.");
        if (!await db.OpenFinanceAccounts.AnyAsync(x => x.Id == contaId, ct))
            return NaoEncontrado(context, "A conta não foi encontrada.");

        var consulta = db.OpenFinanceTransactions.Where(x => x.AccountId == contaId);
        if (!string.IsNullOrWhiteSpace(estado))
            consulta = consulta.Where(x => x.Status == estado);
        if (!string.IsNullOrWhiteSpace(revisao))
            consulta = consulta.Where(x => x.Review == revisao);

        var total = await consulta.CountAsync(ct);
        // O Id desempata transações com a mesma data; sem ele, a mesma linha poderia
        // aparecer em duas páginas (ou em nenhuma).
        var transacoes = await consulta
            .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id)
            .Skip((numeroPagina - 1) * ItensPorPaginaTransacoes).Take(ItensPorPaginaTransacoes)
            .Select(x => new
            {
                id = x.Id,
                transactionId = x.ProviderTransactionId,
                data = x.Date,
                descricao = x.Description,
                valor = x.Amount,
                moeda = x.Currency,
                estado = x.Status,
                tipo = x.Type,
                categoria = x.PersonalCategory,
                descricaoPessoal = x.PersonalDescription,
                revisao = x.Review,
                requerConciliacao = x.NeedsReconciliation,
                atualizadaEm = x.UpdatedAt
            }).ToListAsync(ct);
        return Results.Ok(new
        {
            total,
            pagina = numeroPagina,
            itensPorPagina = ItensPorPaginaTransacoes,
            temPaginaAnterior = numeroPagina > 1,
            temProximaPagina = numeroPagina * ItensPorPaginaTransacoes < total,
            transacoes
        });
    }

    /// <summary>
    /// Aplica a revisão da pessoa. Quando ela escolhe uma categoria, o sistema
    /// "aprende" uma regra para o estabelecimento, usada nas próximas importações.
    /// </summary>
    /// <remarks>
    /// O corpo é lido manualmente para devolver 422 com mensagem própria em JSON
    /// inválido, em vez do 400 genérico do binding automático.
    /// </remarks>
    private static async Task<IResult> RevisarTransacaoAsync(
        Guid transacaoId, HttpRequest httpRequest, AssistantDbContext db,
        ICurrentPerson pessoa, HttpContext context, CancellationToken ct)
    {
        RevisarTransacaoRequest? request;
        try
        {
            request = await httpRequest.ReadFromJsonAsync<RevisarTransacaoRequest>(cancellationToken: ct);
        }
        catch (Exception exception) when (exception is JsonException or BadHttpRequestException or InvalidOperationException)
        {
            return DadosInvalidos(context, "O corpo da revisão contém JSON inválido.");
        }

        if (request is null) return DadosInvalidos(context, "Informe os dados da revisão.");
        var categoria = CategoriasPessoais.Canonica(request.Categoria);
        if (!string.IsNullOrWhiteSpace(request.Categoria) && categoria is null)
            return DadosInvalidos(context, "Informe uma categoria válida.");

        var transacao = await db.OpenFinanceTransactions
            .SingleOrDefaultAsync(x => x.Id == transacaoId && x.PersonId == pessoa.Id, ct);
        if (transacao is null) return NaoEncontrado(context, "A transação não foi encontrada.");

        try
        {
            transacao.ApplyReview(request.Revisao, categoria, request.DescricaoPessoal, request.RequerConciliacao);
            if (categoria is not null)
                await AprenderRegraCategoriaAsync(db, pessoa.Id, transacao.Description, categoria, ct);
        }
        catch (ArgumentException)
        {
            return DadosInvalidos(context, "Os dados de revisão são inválidos.");
        }

        await db.SaveChangesAsync(ct);
        return Results.Ok(new
        {
            id = transacao.Id,
            revisao = transacao.Review,
            categoria = transacao.PersonalCategory,
            descricaoPessoal = transacao.PersonalDescription,
            requerConciliacao = transacao.NeedsReconciliation
        });
    }

    private static async Task AprenderRegraCategoriaAsync(
        AssistantDbContext db, Guid pessoaId, string descricao, string categoria, CancellationToken ct)
    {
        var chave = CategoriasPessoais.ChaveDeRegra(descricao);
        if (chave is null) return; // A categoria vale só para esta transação.

        var regra = await db.MerchantCategoryRules
            .SingleOrDefaultAsync(x => x.PersonId == pessoaId && x.MerchantKey == chave, ct);
        if (regra is null)
            db.MerchantCategoryRules.Add(new MerchantCategoryRule(Guid.NewGuid(), pessoaId, chave, categoria));
        else
            regra.ChangeCategory(categoria);
    }
}
