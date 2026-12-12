using System.Text.Json;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static partial class OpenFinanceEndpoints
{
    private const int AccountTransactionsPageSize = 50;
    private const int MaxAccountTransactionsPage = 10_000;
    private const string UnknownAccountType = "desconhecido";

    private static void MapSync(RouteGroupBuilder group)
    {
        group.MapPost("/conexoes/{conexaoId:guid}/contas/sincronizar", SyncAccountsAsync);
        group.MapGet("/conexoes/{conexaoId:guid}/contas", ListAccountsAsync);
        group.MapPost("/contas/{contaId:guid}/transacoes/sincronizar", SyncTransactionsAsync);
        group.MapGet("/contas/{contaId:guid}/transacoes", ListAccountTransactionsAsync);
        group.MapPatch("/transacoes/{transacaoId:guid}/revisao", ReviewTransactionAsync);
    }

    private static async Task<IResult> SyncAccountsAsync(
        Guid conexaoId, AssistantDbContext db, IPluggyClient pluggy, HttpContext context, CancellationToken ct)
    {
        var connection = await db.OpenFinanceConnections.SingleOrDefaultAsync(x => x.Id == conexaoId, ct);
        if (connection is null) return NotFound(context, "A conexão não foi encontrada.");

        PluggyAccountsResponse providerAccounts;
        try
        {
            providerAccounts = await pluggy.ListAccountsAsync(connection.ProviderItemId, ct);
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyUnavailable(context, exception, "list accounts", conexaoId, "Não foi possível consultar as contas agora.");
        }

        var saved = await db.OpenFinanceAccounts
            .Where(x => x.ConnectionId == connection.Id)
            .ToDictionaryAsync(x => x.ProviderAccountId, ct);
        var now = DateTimeOffset.UtcNow;
        foreach (var external in providerAccounts.Results)
        {
            // An account without id or from another item means a corrupted response: abort it all (503 in the filter).
            if (string.IsNullOrWhiteSpace(external.Id) || external.ItemId != connection.ProviderItemId)
                throw new PluggyDependencyException("Provider account without a valid link to the item.");

            var type = external.Type ?? UnknownAccountType;
            if (saved.TryGetValue(external.Id, out var account))
            {
                account.Update(type, external.Subtype, external.Number, external.Name,
                    external.MarketingName, external.Balance, external.CurrencyCode, now);
            }
            else
            {
                db.OpenFinanceAccounts.Add(new OpenFinanceAccount(
                    Guid.NewGuid(), connection.PersonId, connection.Id, external.Id,
                    type, external.Subtype, external.Number, external.Name, external.MarketingName,
                    external.Balance, external.CurrencyCode, now));
            }
        }

        var institutionName = providerAccounts.Results
            .Select(x => x.Name)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
        if (IsProviderPlaceholderName(connection.Institution) && institutionName is not null)
            connection.Update(institutionName, connection.Status, connection.ProviderUpdatedAt);

        await db.SaveChangesAsync(ct);
        return Results.Ok(new { total = providerAccounts.Total });
    }

    private static async Task<IResult> ListAccountsAsync(
        Guid conexaoId, AssistantDbContext db, HttpContext context, CancellationToken ct)
    {
        if (!await db.OpenFinanceConnections.AnyAsync(x => x.Id == conexaoId, ct))
            return NotFound(context, "A conexão não foi encontrada.");

        var accounts = await db.OpenFinanceAccounts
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
                atualizadaEm = x.UpdatedAt,
            }).ToListAsync(ct);
        return Results.Ok(new { total = accounts.Count, contas = accounts });
    }

    /// <summary>
    /// Imports every page of the account's transactions. Each one gets a suggested category:
    /// first from the rule the person already taught for that merchant, then from the
    /// keyword classifier. Reconciliation runs at the end.
    /// </summary>
    private static async Task<IResult> SyncTransactionsAsync(
        Guid contaId, AssistantDbContext db, IPluggyClient pluggy, ReconciliationService reconciliation,
        HttpContext context, CancellationToken ct)
    {
        var account = await db.OpenFinanceAccounts.SingleOrDefaultAsync(x => x.Id == contaId, ct);
        if (account is null) return NotFound(context, "A conta não foi encontrada.");

        var saved = await db.OpenFinanceTransactions
            .Where(x => x.AccountId == account.Id)
            .ToDictionaryAsync(x => x.ProviderTransactionId, ct);
        // Loaded once: it used to be one database query per imported transaction.
        var rules = await db.MerchantCategoryRules
            .ToDictionaryAsync(x => x.MerchantKey, x => x.Category, StringComparer.Ordinal, ct);
        var seenIds = saved.Keys.ToHashSet(StringComparer.Ordinal);
        var imported = 0;
        try
        {
            await foreach (var external in PluggyTransactionReader.ReadAllAsync(pluggy, account.ProviderAccountId, ct))
            {
                // Inline on purpose: this way the compiler knows Description/CurrencyCode are not null.
                if (string.IsNullOrWhiteSpace(external.Id)
                    || !string.Equals(external.AccountId, account.ProviderAccountId, StringComparison.Ordinal)
                    || string.IsNullOrWhiteSpace(external.Description)
                    || string.IsNullOrWhiteSpace(external.CurrencyCode))
                    throw new PluggyDependencyException("Provider transaction incomplete or from another account.");

                var now = DateTimeOffset.UtcNow;
                if (saved.TryGetValue(external.Id, out var transaction))
                {
                    transaction.Update(external.Date, external.Description, external.Amount,
                        external.CurrencyCode, external.Status, external.Type, now);
                    transaction.SuggestCategory(SuggestCategory(transaction, rules));
                }
                else if (seenIds.Add(external.Id))
                {
                    var created = new OpenFinanceTransaction(
                        Guid.NewGuid(), account.PersonId, account.Id, external.Id,
                        external.Date, external.Description, external.Amount,
                        external.CurrencyCode, external.Status, external.Type, now);
                    created.SuggestCategory(SuggestCategory(created, rules));
                    db.OpenFinanceTransactions.Add(created);
                    imported++;
                }
            }
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyUnavailable(context, exception, "list transactions", contaId, "Não foi possível consultar as transações agora.");
        }

        await db.SaveChangesAsync(ct);
        // After saving: the other end of a transfer may be in another account already imported.
        var reconciliationResult = await reconciliation.ReconcileAsync(ct);
        return Results.Ok(new
        {
            importadas = imported,
            conciliadas = reconciliationResult.PairsFormed,
            paresDesfeitos = reconciliationResult.PairsUndone,
            proximaPagina = (string?)null,
            completa = true,
        });
    }

    // Uses the signed amount: on cards the provider sends the amount with the opposite sign
    // (spec 019), and "salary only for incoming" needs the real direction.
    private static string? SuggestCategory(OpenFinanceTransaction transaction, IReadOnlyDictionary<string, string> rules)
    {
        var key = PersonalCategories.RuleKey(transaction.Description);
        return (key is null ? null : rules.GetValueOrDefault(key))
            ?? CategoryClassifier.Suggest(transaction.Description, transaction.SignedAmount, transaction.Type);
    }

    /// <summary>The account's transactions, newest first, 50 per page.</summary>
    /// <remarks>The parameter names are the query string keys (refactor PR 4b).</remarks>
    private static async Task<IResult> ListAccountTransactionsAsync(
        Guid contaId, string? estado, string? revisao, int? pagina,
        AssistantDbContext db, HttpContext context, CancellationToken ct)
    {
        var page = pagina ?? 1;
        if (page is < 1 or > MaxAccountTransactionsPage)
            return InvalidData(context, "A página deve estar entre 1 e 10000.");
        if (!await db.OpenFinanceAccounts.AnyAsync(x => x.Id == contaId, ct))
            return NotFound(context, "A conta não foi encontrada.");

        var query = db.OpenFinanceTransactions.Where(x => x.AccountId == contaId);
        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(x => x.Status == estado);
        if (!string.IsNullOrWhiteSpace(revisao))
            query = query.Where(x => x.Review == revisao);

        var total = await query.CountAsync(ct);
        // The id breaks ties between transactions with the same date; without it the same
        // row could show up on two pages (or on none).
        var transactions = await query
            .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id)
            .Skip((page - 1) * AccountTransactionsPageSize).Take(AccountTransactionsPageSize)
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
                atualizadaEm = x.UpdatedAt,
            }).ToListAsync(ct);
        return Results.Ok(new
        {
            total,
            pagina = page,
            itensPorPagina = AccountTransactionsPageSize,
            temPaginaAnterior = page > 1,
            temProximaPagina = page * AccountTransactionsPageSize < total,
            transacoes = transactions,
        });
    }

    /// <summary>
    /// Applies the person's review. When they pick a category, the system "learns" a rule for
    /// the merchant, used in the next imports.
    /// </summary>
    /// <remarks>
    /// The body is read by hand to return 422 with a proper message on invalid JSON, instead
    /// of the generic 400 of automatic binding.
    /// </remarks>
    private static async Task<IResult> ReviewTransactionAsync(
        Guid transacaoId, HttpRequest httpRequest, AssistantDbContext db,
        ICurrentPerson person, HttpContext context, CancellationToken ct)
    {
        RevisarTransacaoRequest? request;
        try
        {
            request = await httpRequest.ReadFromJsonAsync<RevisarTransacaoRequest>(cancellationToken: ct);
        }
        catch (Exception exception) when (exception is JsonException or BadHttpRequestException or InvalidOperationException)
        {
            return InvalidData(context, "O corpo da revisão contém JSON inválido.");
        }

        if (request is null) return InvalidData(context, "Informe os dados da revisão.");
        var category = PersonalCategories.Canonical(request.Categoria);
        if (!string.IsNullOrWhiteSpace(request.Categoria) && category is null)
            return InvalidData(context, "Informe uma categoria válida.");

        var transaction = await db.OpenFinanceTransactions
            .SingleOrDefaultAsync(x => x.Id == transacaoId && x.PersonId == person.Id, ct);
        if (transaction is null) return NotFound(context, "A transação não foi encontrada.");

        try
        {
            transaction.ApplyReview(request.Revisao, category, request.DescricaoPessoal, request.RequerConciliacao);
            if (category is not null)
                await LearnCategoryRuleAsync(db, person.Id, transaction.Description, category, ct);
        }
        catch (ArgumentException)
        {
            return InvalidData(context, "Os dados de revisão são inválidos.");
        }

        await db.SaveChangesAsync(ct);
        return Results.Ok(new
        {
            id = transaction.Id,
            revisao = transaction.Review,
            categoria = transaction.PersonalCategory,
            descricaoPessoal = transaction.PersonalDescription,
            requerConciliacao = transaction.NeedsReconciliation,
        });
    }

    private static async Task LearnCategoryRuleAsync(
        AssistantDbContext db, Guid personId, string description, string category, CancellationToken ct)
    {
        var key = PersonalCategories.RuleKey(description);
        if (key is null) return; // The category applies only to this transaction.

        var rule = await db.MerchantCategoryRules
            .SingleOrDefaultAsync(x => x.PersonId == personId && x.MerchantKey == key, ct);
        if (rule is null)
            db.MerchantCategoryRules.Add(new MerchantCategoryRule(Guid.NewGuid(), personId, key, category));
        else
            rule.ChangeCategory(category);
    }
}
