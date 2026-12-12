using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static partial class OpenFinanceEndpoints
{
    private const int HistoryPageSize = 25;
    private const int MaxHistoryPage = 10_000;
    private const int DefaultHistoryDays = 30;
    private const int DefaultSummaryMonths = 6;
    private const int MaxSummaryMonths = 24;
    private const string ProviderTransferType = "TRANSFER";
    private const string PreferredCurrency = "BRL";
    private const string UncategorizedLabel = "Sem categoria";
    private const string UnnamedInstitution = "Instituição conectada";
    private const string UnnamedAccount = "Conta";
    private const string ImportedDataNotice =
        "Dados importados; não representam saldo oficial. Transferências entre suas contas e pagamento de fatura não entram no total.";

    // Values of the "source" query parameter.
    private const string BankAccountsSource = "accounts";
    private const string CardsSource = "cards";
    private const string AllSources = "all";

    // Values of "internalMovementType" in the history.
    private const string InvestmentMovement = "investment";
    private const string BetweenAccountsMovement = "between_accounts";

    private static void MapHistory(RouteGroupBuilder group)
    {
        group.MapGet("/history/filter-options", ListFilterOptionsAsync);
        group.MapGet("/history/transactions", SearchHistoryAsync);
        group.MapGet("/history/category-summary", SummarizeByCategoryAsync);
        group.MapGet("/history/monthly-summary", SummarizeByMonthAsync);
    }

    /// <summary>
    /// Offers only institutions, accounts and categories that already have transactions, so a
    /// filter never leads to an empty list.
    /// </summary>
    private static async Task<IResult> ListFilterOptionsAsync(
        AssistantDbContext db, ICurrentPerson person, CancellationToken ct)
    {
        var institutions = await db.OpenFinanceConnections
            .Where(x => x.PersonId == person.Id && db.OpenFinanceAccounts.Any(a => a.ConnectionId == x.Id
                && db.OpenFinanceTransactions.Any(t => t.AccountId == a.Id)))
            .OrderBy(x => x.Institution)
            .Select(x => new { id = x.Id, name = x.Institution ?? UnnamedInstitution })
            .ToListAsync(ct);
        var accounts = await db.OpenFinanceAccounts
            .Where(x => x.PersonId == person.Id && db.OpenFinanceTransactions.Any(t => t.AccountId == x.Id))
            .OrderBy(x => x.Name)
            .Select(x => new { id = x.Id, connectionId = x.ConnectionId, name = x.Name ?? UnnamedAccount, type = x.Type })
            .ToListAsync(ct);
        // The full category list lives in the transaction detail, where the person classifies.
        var usedCategories = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == person.Id && x.PersonalCategory != null)
            .Select(x => x.PersonalCategory!)
            .Distinct()
            .ToListAsync(ct);
        var categories = usedCategories
            .Select(PersonalCategories.Canonical)
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x)
            .ToArray();
        return Results.Ok(new { institutions = institutions, accounts = accounts, categories = categories });
    }

    private static async Task<IResult> SearchHistoryAsync(
        [AsParameters] TransactionHistoryQuery request, AssistantDbContext db,
        ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        if (person.Id == Guid.Empty) return NotAuthenticated(context);
        if (request.Page is < 1 or > MaxHistoryPage)
            return InvalidData(context, "A página deve ser maior que zero.");
        if (!TransactionHistoryQuery.IsValidDirection(request.Direction) || !TransactionHistoryQuery.IsValidReview(request.Review))
            return InvalidData(context, "Os filtros informados são inválidos.");

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var startDate = request.StartDate ?? today.AddDays(-DefaultHistoryDays);
        var endDate = request.EndDate ?? today;
        if (startDate > endDate)
            return InvalidData(context, "A data inicial deve ser anterior ou igual à data final.");

        if (request.InstitutionId.HasValue && !await db.OpenFinanceConnections
            .AnyAsync(x => x.Id == request.InstitutionId && x.PersonId == person.Id, ct))
            return NotFound(context, "A instituição não foi encontrada.");
        if (request.AccountId.HasValue && !await db.OpenFinanceAccounts
            .AnyAsync(x => x.Id == request.AccountId && x.PersonId == person.Id
                && (!request.InstitutionId.HasValue || x.ConnectionId == request.InstitutionId), ct))
            return NotFound(context, "A conta não foi encontrada.");

        var category = PersonalCategories.Canonical(request.Category);
        if (!string.IsNullOrWhiteSpace(request.Category) && category is null)
            return InvalidData(context, "A categoria informada é inválida.");

        var (start, endExclusive) = UtcDayRange(startDate, endDate);
        var query = from transaction in db.OpenFinanceTransactions
                    join account in db.OpenFinanceAccounts on transaction.AccountId equals account.Id
                    join connection in db.OpenFinanceConnections on account.ConnectionId equals connection.Id
                    where transaction.PersonId == person.Id && transaction.Date >= start && transaction.Date < endExclusive
                    select new { transaction, account, connection };
        if (request.InstitutionId.HasValue) query = query.Where(x => x.connection.Id == request.InstitutionId.Value);
        if (request.AccountId.HasValue) query = query.Where(x => x.account.Id == request.AccountId.Value);
        if (request.Direction == TransactionHistoryQuery.Inflow) query = query.Where(x => x.transaction.SignedAmount > 0m);
        if (request.Direction == TransactionHistoryQuery.Outflow) query = query.Where(x => x.transaction.SignedAmount < 0m);
        if (!string.IsNullOrWhiteSpace(request.Review)) query = query.Where(x => x.transaction.Review == request.Review);
        if (category is not null)
        {
            // Accepts both the official spelling ("saúde") and the one without accents ("saude").
            var withoutAccents = PersonalCategories.ComparisonKey(category);
            var lowercase = category.ToLowerInvariant();
            query = query.Where(x => x.transaction.PersonalCategory != null
                && (x.transaction.PersonalCategory.ToLower() == lowercase
                    || x.transaction.PersonalCategory.ToLower() == withoutAccents));
        }
        var search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim().ToLowerInvariant();
        if (search is not null) query = query.Where(x => x.transaction.Description.ToLower().Contains(search)
            || (x.transaction.PersonalDescription != null && x.transaction.PersonalDescription.ToLower().Contains(search)));

        var total = await query.CountAsync(ct);
        var rows = await query.OrderByDescending(x => x.transaction.Date).ThenByDescending(x => x.transaction.Id)
            .Skip((request.Page - 1) * HistoryPageSize).Take(HistoryPageSize)
            .Select(x => new
            {
                x.transaction.Id, x.transaction.Date, x.transaction.Description, x.transaction.PersonalDescription,
                x.transaction.Amount, x.transaction.SignedAmount, x.transaction.Currency,
                IsInternalMovement = x.transaction.CounterpartId != null || x.transaction.IsInvestment,
                x.transaction.IsInvestment, x.transaction.Status, x.transaction.Type, x.transaction.PersonalCategory,
                x.transaction.Review, x.transaction.NeedsReconciliation,
                AccountId = x.account.Id, AccountName = x.account.Name, AccountType = x.account.Type, AccountNumber = x.account.Number,
                InstitutionId = x.connection.Id, InstitutionName = x.connection.Institution,
            }).ToListAsync(ct);

        return Results.Ok(new
        {
            total,
            page = request.Page,
            pageSize = HistoryPageSize,
            hasPreviousPage = request.Page > 1,
            hasNextPage = request.Page * HistoryPageSize < total,
            appliedFilters = new
            {
                startDate = startDate,
                endDate = endDate,
                institutionId = request.InstitutionId,
                accountId = request.AccountId,
                direction = request.Direction,
                review = request.Review,
                category = request.Category?.Trim(),
                search = request.Search?.Trim(),
            },
            transactions = rows.Select(x => new
            {
                // valor: as the bank sent it; valorEfetivo and sentido: from the person's point of view (spec 019).
                id = x.Id,
                date = x.Date,
                description = x.Description,
                personalDescription = x.PersonalDescription,
                amount = x.Amount,
                signedAmount = x.SignedAmount,
                currency = x.Currency,
                direction = x.SignedAmount > 0m ? TransactionHistoryQuery.Inflow : x.SignedAmount < 0m ? TransactionHistoryQuery.Outflow : TransactionHistoryQuery.Neutral,
                status = x.Status,
                type = x.Type,
                category = x.PersonalCategory,
                review = x.Review,
                needsReconciliation = x.NeedsReconciliation,
                isInternalMovement = x.IsInternalMovement,
                internalMovementType = x.IsInvestment ? InvestmentMovement : x.IsInternalMovement ? BetweenAccountsMovement : null,
                account = new { id = x.AccountId, name = x.AccountName ?? UnnamedAccount, type = x.AccountType, maskedNumber = MaskAccountNumber(x.AccountNumber) },
                institution = new { id = x.InstitutionId, name = x.InstitutionName ?? UnnamedInstitution },
            }),
        });
    }

    /// <summary>
    /// Adds up the period's outgoing transactions by category. Ignores incoming ones, discarded
    /// ones and internal movements (transfers between own accounts, bill payment, investment).
    /// </summary>
    /// <remarks>The parameter names are the query string keys.</remarks>
    private static async Task<IResult> SummarizeByCategoryAsync(
        DateOnly? startDate, DateOnly? endDate, Guid? accountId, string? source, string? currency,
        AssistantDbContext db, ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        var periodEnd = endDate ?? DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var periodStart = startDate ?? periodEnd.AddMonths(-1);
        if (periodStart > periodEnd) return InvalidData(context, "A data inicial deve ser anterior à data final.");

        var normalizedSource = NormalizeSource(source);
        if (normalizedSource is null) return InvalidData(context, "Informe uma fonte válida para a análise.");

        var (start, endExclusive) = UtcDayRange(periodStart, periodEnd);
        var query = from transaction in db.OpenFinanceTransactions
                    join account in db.OpenFinanceAccounts on transaction.AccountId equals account.Id
                    where transaction.PersonId == person.Id && account.PersonId == person.Id
                        && transaction.SignedAmount < 0m && transaction.Review != ReviewStates.Discarded
                        && transaction.CounterpartId == null && !transaction.IsInvestment
                        && (transaction.Type == null || transaction.Type.ToUpper() != ProviderTransferType)
                        && transaction.Date >= start && transaction.Date < endExclusive
                    select new { transaction, account };

        if (accountId.HasValue)
        {
            if (!await AccountBelongsToPersonAsync(db, accountId.Value, person.Id, ct))
                return NotFound(context, "A conta não foi encontrada.");
            query = query.Where(x => x.account.Id == accountId.Value);
        }
        else if (AccountTypeOf(normalizedSource) is { } accountType)
        {
            query = query.Where(x => x.account.Type == accountType);
        }

        var currencies = await query.Select(x => x.transaction.Currency).Distinct().OrderBy(x => x).ToListAsync(ct);
        if (!TryChooseCurrency(currencies, currency, out var chosenCurrency))
            return NotFound(context, "A moeda não possui movimentações disponíveis.");

        var groups = await query
            .Where(x => x.transaction.Currency == chosenCurrency)
            .GroupBy(x => x.transaction.PersonalCategory ?? UncategorizedLabel)
            .Select(x => new { Category = x.Key, Amount = x.Sum(item => -item.transaction.SignedAmount) })
            .OrderByDescending(x => x.Amount)
            .ToListAsync(ct);
        var total = groups.Sum(x => x.Amount);
        return Results.Ok(new
        {
            source = normalizedSource,
            currency = chosenCurrency,
            startDate = periodStart,
            endDate = periodEnd,
            total,
            categories = groups.Select(x => new
            {
                category = x.Category,
                amount = x.Amount,
                percentage = total == 0m ? 0m : decimal.Round(x.Amount * 100m / total, 2),
            }),
            note = ImportedDataNotice,
        });
    }

    /// <summary>Incoming, outgoing and result for each of the last N months (months without data show zero).</summary>
    /// <remarks>The parameter names are the query string keys.</remarks>
    private static async Task<IResult> SummarizeByMonthAsync(
        int? months, string? currency, Guid? accountId, string? source, AssistantDbContext db,
        ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        var monthCount = months ?? DefaultSummaryMonths;
        if (monthCount is < 1 or > MaxSummaryMonths) return InvalidData(context, "Informe entre 1 e 24 meses.");

        var normalizedSource = NormalizeSource(source);
        if (normalizedSource is null) return InvalidData(context, "Informe uma fonte válida para o resumo.");

        var transactions = db.OpenFinanceTransactions.Where(x => x.PersonId == person.Id);
        if (accountId.HasValue)
        {
            if (!await AccountBelongsToPersonAsync(db, accountId.Value, person.Id, ct))
                return NotFound(context, "A conta não foi encontrada.");
            transactions = transactions.Where(x => x.AccountId == accountId.Value);
        }
        else if (AccountTypeOf(normalizedSource) is { } accountType)
        {
            var sourceAccounts = db.OpenFinanceAccounts
                .Where(x => x.PersonId == person.Id && x.Type == accountType)
                .Select(x => x.Id);
            transactions = transactions.Where(x => sourceAccounts.Contains(x.AccountId));
        }

        var currencies = await transactions.Select(x => x.Currency).Distinct().OrderBy(x => x).ToListAsync(ct);
        if (!TryChooseCurrency(currencies, currency, out var chosenCurrency))
            return NotFound(context, "A moeda não possui movimentações disponíveis.");

        var now = clock.GetUtcNow().UtcDateTime;
        var firstMonth = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero).AddMonths(1 - monthCount);
        var totalsByMonth = await transactions
            .Where(x => x.Currency == chosenCurrency && x.Date >= firstMonth
                && x.Review != ReviewStates.Discarded && x.CounterpartId == null && !x.IsInvestment
                && (x.Type == null || x.Type.ToUpper() != ProviderTransferType))
            .GroupBy(x => new { x.Date.Year, x.Date.Month })
            .Select(x => new
            {
                x.Key.Year,
                x.Key.Month,
                Incoming = x.Sum(t => t.SignedAmount > 0m ? t.SignedAmount : 0m),
                Outgoing = x.Sum(t => t.SignedAmount < 0m ? -t.SignedAmount : 0m),
            }).ToListAsync(ct);
        var summary = Enumerable.Range(0, monthCount).Select(index =>
        {
            var month = firstMonth.AddMonths(index);
            var found = totalsByMonth.SingleOrDefault(x => x.Year == month.Year && x.Month == month.Month);
            var incoming = found?.Incoming ?? 0m;
            var outgoing = found?.Outgoing ?? 0m;
            return new { month = month.ToString("yyyy-MM"), inflows = incoming, outflows = outgoing, net = incoming - outgoing };
        });
        return Results.Ok(new { source = normalizedSource, currency = chosenCurrency, months = monthCount, summary = summary, currencies = currencies });
    }

    /// <summary>Whole days in UTC: [start 00:00, day after the end 00:00).</summary>
    private static (DateTimeOffset Start, DateTimeOffset EndExclusive) UtcDayRange(DateOnly start, DateOnly end)
        => (new DateTimeOffset(start.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero),
            new DateTimeOffset(end.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero));

    /// <summary>"accounts" (default), "cards" or "all"; null when the value is not recognized.</summary>
    private static string? NormalizeSource(string? source)
    {
        var normalized = string.IsNullOrWhiteSpace(source) ? BankAccountsSource : source.Trim().ToLowerInvariant();
        return normalized is BankAccountsSource or CardsSource or AllSources ? normalized : null;
    }

    /// <summary>The Pluggy account type of the source; null for "all" (no filter).</summary>
    private static string? AccountTypeOf(string source) => source switch
    {
        BankAccountsSource => BankAccountType,
        CardsSource => CreditCardAccountType,
        _ => null,
    };

    /// <summary>
    /// Without a requested currency, prefers BRL, else the first available. Fails only when
    /// the person asks for a currency that does not appear in the transactions.
    /// </summary>
    private static bool TryChooseCurrency(IReadOnlyList<string> available, string? requested, out string? chosen)
    {
        chosen = string.IsNullOrWhiteSpace(requested)
            ? available.FirstOrDefault(x => x == PreferredCurrency) ?? available.FirstOrDefault()
            : requested.Trim().ToUpperInvariant();
        return chosen is null || available.Contains(chosen, StringComparer.OrdinalIgnoreCase);
    }

    private static Task<bool> AccountBelongsToPersonAsync(AssistantDbContext db, Guid accountId, Guid personId, CancellationToken ct)
        => db.OpenFinanceAccounts.AnyAsync(x => x.Id == accountId && x.PersonId == personId, ct);
}
