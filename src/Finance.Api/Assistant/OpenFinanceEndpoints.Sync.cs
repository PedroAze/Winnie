using System.Text.Json;
using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.OpenFinance;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static partial class OpenFinanceEndpoints
{
    private const int AccountTransactionsPageSize = 50;
    private const int MaxAccountTransactionsPage = 10_000;
    private const string UnknownAccountType = "unknown";

    private static void MapSync(RouteGroupBuilder group)
    {
        group.MapPost("/connections/{connectionId:guid}/accounts/sync", SyncAccountsAsync);
        group.MapGet("/connections/{connectionId:guid}/accounts", ListAccountsAsync);
        group.MapPost("/accounts/{accountId:guid}/transactions/sync", SyncTransactionsAsync);
        group.MapGet("/accounts/{accountId:guid}/transactions", ListAccountTransactionsAsync);
        group.MapPatch("/transactions/{transactionId:guid}/review", ReviewTransactionAsync);
    }

    private static async Task<IResult> SyncAccountsAsync(
        Guid connectionId, AssistantDbContext db, IOpenFinanceProvider provider, HttpContext context, CancellationToken ct)
    {
        var connection = await db.OpenFinanceConnections.SingleOrDefaultAsync(x => x.Id == connectionId, ct);
        if (connection is null) return NotFound(context, "A conexão não foi encontrada.");

        IReadOnlyList<ProviderAccount> providerAccounts;
        try
        {
            providerAccounts = await provider.ListAccountsAsync(connection.ProviderItemId, ct);
        }
        catch (OpenFinanceProviderException exception)
        {
            return ProviderUnavailable(context, exception, "list accounts", connectionId, "Não foi possível consultar as contas agora.");
        }

        var saved = await db.OpenFinanceAccounts
            .Where(x => x.ConnectionId == connection.Id)
            .ToDictionaryAsync(x => x.ProviderAccountId, ct);
        var now = DateTimeOffset.UtcNow;
        foreach (var external in providerAccounts)
        {
            // An account without id or from another item means a corrupted response: abort it all (503 in the filter).
            if (string.IsNullOrWhiteSpace(external.Id) || external.ConnectionId != connection.ProviderItemId)
                throw new OpenFinanceProviderException("Provider account without a valid link to the item.");

            var type = external.Type ?? UnknownAccountType;
            if (saved.TryGetValue(external.Id, out var account))
            {
                account.Update(type, external.Subtype, external.Number, external.Name,
                    external.MarketingName, external.Balance, external.Currency, now);
            }
            else
            {
                db.OpenFinanceAccounts.Add(new OpenFinanceAccount(
                    Guid.NewGuid(), connection.PersonId, connection.Id, external.Id,
                    type, external.Subtype, external.Number, external.Name, external.MarketingName,
                    external.Balance, external.Currency, now));
            }
        }

        var institutionName = providerAccounts
            .Select(x => x.Name)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
        if (IsProviderPlaceholderName(connection.Institution) && institutionName is not null)
            connection.Update(institutionName, connection.Status, connection.ProviderUpdatedAt);

        await db.SaveChangesAsync(ct);
        return Results.Ok(new { total = providerAccounts.Count });
    }

    private static async Task<IResult> ListAccountsAsync(
        Guid connectionId, AssistantDbContext db, HttpContext context, CancellationToken ct)
    {
        if (!await db.OpenFinanceConnections.AnyAsync(x => x.Id == connectionId, ct))
            return NotFound(context, "A conexão não foi encontrada.");

        var accounts = await db.OpenFinanceAccounts
            .Where(x => x.ConnectionId == connectionId)
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                id = x.Id,
                accountId = x.ProviderAccountId,
                type = x.Type,
                subtype = x.Subtype,
                number = x.Number,
                name = x.Name,
                marketingName = x.MarketingName,
                balance = x.Balance,
                currency = x.Currency,
                updatedAt = x.UpdatedAt,
            }).ToListAsync(ct);
        return Results.Ok(new { total = accounts.Count, accounts = accounts });
    }

    /// <summary>
    /// Imports every page of the account's transactions. Each one gets a suggested category:
    /// first from the rule the person already taught for that merchant, then from the
    /// keyword classifier. Reconciliation runs at the end.
    /// </summary>
    private static async Task<IResult> SyncTransactionsAsync(
        Guid accountId, AssistantDbContext db, IOpenFinanceProvider provider, ReconciliationService reconciliation,
        HttpContext context, CancellationToken ct)
    {
        var account = await db.OpenFinanceAccounts.SingleOrDefaultAsync(x => x.Id == accountId, ct);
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
            await foreach (var external in ProviderTransactionReader.ReadAllAsync(provider, account.ProviderAccountId, ct))
            {
                // Inline on purpose: this way the compiler knows Description/Currency are not null.
                if (string.IsNullOrWhiteSpace(external.Id)
                    || !string.Equals(external.AccountId, account.ProviderAccountId, StringComparison.Ordinal)
                    || string.IsNullOrWhiteSpace(external.Description)
                    || string.IsNullOrWhiteSpace(external.Currency))
                    throw new OpenFinanceProviderException("Provider transaction incomplete or from another account.");

                var now = DateTimeOffset.UtcNow;
                if (saved.TryGetValue(external.Id, out var transaction))
                {
                    transaction.Update(external.Date, external.Description, external.Amount,
                        external.Currency, external.Status, external.Type, now);
                    transaction.SuggestCategory(SuggestCategory(transaction, rules));
                }
                else if (seenIds.Add(external.Id))
                {
                    var created = new OpenFinanceTransaction(
                        Guid.NewGuid(), account.PersonId, account.Id, external.Id,
                        external.Date, external.Description, external.Amount,
                        external.Currency, external.Status, external.Type, now);
                    created.SuggestCategory(SuggestCategory(created, rules));
                    db.OpenFinanceTransactions.Add(created);
                    imported++;
                }
            }
        }
        catch (OpenFinanceProviderException exception)
        {
            return ProviderUnavailable(context, exception, "list transactions", accountId, "Não foi possível consultar as transações agora.");
        }

        await db.SaveChangesAsync(ct);
        // After saving: the other end of a transfer may be in another account already imported.
        var reconciliationResult = await reconciliation.ReconcileAsync(ct);
        return Results.Ok(new
        {
            imported = imported,
            reconciled = reconciliationResult.PairsFormed,
            pairsUndone = reconciliationResult.PairsUndone,
            nextPage = (string?)null,
            complete = true,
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
    /// <remarks>The parameter names are the query string keys.</remarks>
    private static async Task<IResult> ListAccountTransactionsAsync(
        Guid accountId, string? status, string? review, int? page,
        AssistantDbContext db, HttpContext context, CancellationToken ct)
    {
        var pageNumber = page ?? 1;
        if (pageNumber is < 1 or > MaxAccountTransactionsPage)
            return InvalidData(context, "A página deve estar entre 1 e 10000.");
        if (!await db.OpenFinanceAccounts.AnyAsync(x => x.Id == accountId, ct))
            return NotFound(context, "A conta não foi encontrada.");

        var query = db.OpenFinanceTransactions.Where(x => x.AccountId == accountId);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(review))
            query = query.Where(x => x.Review == review);

        var total = await query.CountAsync(ct);
        // The id breaks ties between transactions with the same date; without it the same
        // row could show up on two pages (or on none).
        var transactions = await query
            .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id)
            .Skip((pageNumber - 1) * AccountTransactionsPageSize).Take(AccountTransactionsPageSize)
            .Select(x => new
            {
                id = x.Id,
                transactionId = x.ProviderTransactionId,
                date = x.Date,
                description = x.Description,
                amount = x.Amount,
                currency = x.Currency,
                status = x.Status,
                type = x.Type,
                category = x.PersonalCategory,
                personalDescription = x.PersonalDescription,
                review = x.Review,
                needsReconciliation = x.NeedsReconciliation,
                updatedAt = x.UpdatedAt,
            }).ToListAsync(ct);
        return Results.Ok(new
        {
            total,
            page = pageNumber,
            pageSize = AccountTransactionsPageSize,
            hasPreviousPage = pageNumber > 1,
            hasNextPage = pageNumber * AccountTransactionsPageSize < total,
            transactions = transactions,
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
        Guid transactionId, HttpRequest httpRequest, AssistantDbContext db,
        ICurrentPerson person, HttpContext context, CancellationToken ct)
    {
        TransactionReviewRequest? request;
        try
        {
            request = await httpRequest.ReadFromJsonAsync<TransactionReviewRequest>(cancellationToken: ct);
        }
        catch (Exception exception) when (exception is JsonException or BadHttpRequestException or InvalidOperationException)
        {
            return InvalidData(context, "O corpo da revisão contém JSON inválido.");
        }

        if (request is null) return InvalidData(context, "Informe os dados da revisão.");
        var category = PersonalCategories.Canonical(request.Category);
        if (!string.IsNullOrWhiteSpace(request.Category) && category is null)
            return InvalidData(context, "Informe uma categoria válida.");

        var transaction = await db.OpenFinanceTransactions
            .SingleOrDefaultAsync(x => x.Id == transactionId && x.PersonId == person.Id, ct);
        if (transaction is null) return NotFound(context, "A transação não foi encontrada.");

        try
        {
            transaction.ApplyReview(request.Review, category, request.PersonalDescription, request.NeedsReconciliation);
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
            review = transaction.Review,
            category = transaction.PersonalCategory,
            personalDescription = transaction.PersonalDescription,
            needsReconciliation = transaction.NeedsReconciliation,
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
