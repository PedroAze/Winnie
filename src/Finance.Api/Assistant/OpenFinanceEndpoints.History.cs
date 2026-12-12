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

    // Values of the "fonte" query parameter.
    private const string BankAccountsSource = "contas";
    private const string CardsSource = "cartoes";
    private const string AllSources = "todas";

    private static void MapHistory(RouteGroupBuilder group)
    {
        group.MapGet("/historico/opcoes-filtro", ListFilterOptionsAsync);
        group.MapGet("/historico/transacoes", SearchHistoryAsync);
        group.MapGet("/historico/resumo-categorias", SummarizeByCategoryAsync);
        group.MapGet("/historico/resumo-mensal", SummarizeByMonthAsync);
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
            .Select(x => new { id = x.Id, nome = x.Institution ?? UnnamedInstitution })
            .ToListAsync(ct);
        var accounts = await db.OpenFinanceAccounts
            .Where(x => x.PersonId == person.Id && db.OpenFinanceTransactions.Any(t => t.AccountId == x.Id))
            .OrderBy(x => x.Name)
            .Select(x => new { id = x.Id, conexaoId = x.ConnectionId, nome = x.Name ?? UnnamedAccount, tipo = x.Type })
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
        return Results.Ok(new { instituicoes = institutions, contas = accounts, categorias = categories });
    }

    private static async Task<IResult> SearchHistoryAsync(
        [AsParameters] HistoricoTransacoesQuery request, AssistantDbContext db,
        ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        if (person.Id == Guid.Empty) return NotAuthenticated(context);
        if (request.Pagina is < 1 or > MaxHistoryPage)
            return InvalidData(context, "A página deve ser maior que zero.");
        if (!HistoricoTransacoesQuery.IsValidDirection(request.Sentido) || !HistoricoTransacoesQuery.IsValidReview(request.Revisao))
            return InvalidData(context, "Os filtros informados são inválidos.");

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var startDate = request.DataInicial ?? today.AddDays(-DefaultHistoryDays);
        var endDate = request.DataFinal ?? today;
        if (startDate > endDate)
            return InvalidData(context, "A data inicial deve ser anterior ou igual à data final.");

        if (request.InstituicaoId.HasValue && !await db.OpenFinanceConnections
            .AnyAsync(x => x.Id == request.InstituicaoId && x.PersonId == person.Id, ct))
            return NotFound(context, "A instituição não foi encontrada.");
        if (request.ContaId.HasValue && !await db.OpenFinanceAccounts
            .AnyAsync(x => x.Id == request.ContaId && x.PersonId == person.Id
                && (!request.InstituicaoId.HasValue || x.ConnectionId == request.InstituicaoId), ct))
            return NotFound(context, "A conta não foi encontrada.");

        var category = PersonalCategories.Canonical(request.Categoria);
        if (!string.IsNullOrWhiteSpace(request.Categoria) && category is null)
            return InvalidData(context, "A categoria informada é inválida.");

        var (start, endExclusive) = UtcDayRange(startDate, endDate);
        var query = from transaction in db.OpenFinanceTransactions
                    join account in db.OpenFinanceAccounts on transaction.AccountId equals account.Id
                    join connection in db.OpenFinanceConnections on account.ConnectionId equals connection.Id
                    where transaction.PersonId == person.Id && transaction.Date >= start && transaction.Date < endExclusive
                    select new { transaction, account, connection };
        if (request.InstituicaoId.HasValue) query = query.Where(x => x.connection.Id == request.InstituicaoId.Value);
        if (request.ContaId.HasValue) query = query.Where(x => x.account.Id == request.ContaId.Value);
        if (request.Sentido == "entrada") query = query.Where(x => x.transaction.SignedAmount > 0m);
        if (request.Sentido == "saida") query = query.Where(x => x.transaction.SignedAmount < 0m);
        if (!string.IsNullOrWhiteSpace(request.Revisao)) query = query.Where(x => x.transaction.Review == request.Revisao);
        if (category is not null)
        {
            // Accepts both the official spelling ("saúde") and the one without accents ("saude").
            var withoutAccents = PersonalCategories.ComparisonKey(category);
            var lowercase = category.ToLowerInvariant();
            query = query.Where(x => x.transaction.PersonalCategory != null
                && (x.transaction.PersonalCategory.ToLower() == lowercase
                    || x.transaction.PersonalCategory.ToLower() == withoutAccents));
        }
        var search = string.IsNullOrWhiteSpace(request.Busca) ? null : request.Busca.Trim().ToLowerInvariant();
        if (search is not null) query = query.Where(x => x.transaction.Description.ToLower().Contains(search)
            || (x.transaction.PersonalDescription != null && x.transaction.PersonalDescription.ToLower().Contains(search)));

        var total = await query.CountAsync(ct);
        var rows = await query.OrderByDescending(x => x.transaction.Date).ThenByDescending(x => x.transaction.Id)
            .Skip((request.Pagina - 1) * HistoryPageSize).Take(HistoryPageSize)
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
            pagina = request.Pagina,
            itensPorPagina = HistoryPageSize,
            temPaginaAnterior = request.Pagina > 1,
            temProximaPagina = request.Pagina * HistoryPageSize < total,
            filtrosAplicados = new
            {
                dataInicial = startDate,
                dataFinal = endDate,
                instituicaoId = request.InstituicaoId,
                contaId = request.ContaId,
                sentido = request.Sentido,
                revisao = request.Revisao,
                categoria = request.Categoria?.Trim(),
                busca = request.Busca?.Trim(),
            },
            transacoes = rows.Select(x => new
            {
                // valor: as the bank sent it; valorEfetivo and sentido: from the person's point of view (spec 019).
                id = x.Id,
                data = x.Date,
                descricao = x.Description,
                descricaoPessoal = x.PersonalDescription,
                valor = x.Amount,
                valorEfetivo = x.SignedAmount,
                moeda = x.Currency,
                sentido = x.SignedAmount > 0m ? "entrada" : x.SignedAmount < 0m ? "saida" : "neutro",
                estado = x.Status,
                tipo = x.Type,
                categoria = x.PersonalCategory,
                revisao = x.Review,
                requerConciliacao = x.NeedsReconciliation,
                movimentacaoInterna = x.IsInternalMovement,
                tipoMovimentacaoInterna = x.IsInvestment ? "investimento" : x.IsInternalMovement ? "entre_contas" : null,
                conta = new { id = x.AccountId, nome = x.AccountName ?? UnnamedAccount, tipo = x.AccountType, numeroMascarado = MaskAccountNumber(x.AccountNumber) },
                instituicao = new { id = x.InstitutionId, nome = x.InstitutionName ?? UnnamedInstitution },
            }),
        });
    }

    /// <summary>
    /// Adds up the period's outgoing transactions by category. Ignores incoming ones, discarded
    /// ones and internal movements (transfers between own accounts, bill payment, investment).
    /// </summary>
    /// <remarks>The parameter names are the query string keys (refactor PR 4b).</remarks>
    private static async Task<IResult> SummarizeByCategoryAsync(
        DateOnly? dataInicial, DateOnly? dataFinal, Guid? contaId, string? fonte, string? moeda,
        AssistantDbContext db, ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        var endDate = dataFinal ?? DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var startDate = dataInicial ?? endDate.AddMonths(-1);
        if (startDate > endDate) return InvalidData(context, "A data inicial deve ser anterior à data final.");

        var source = NormalizeSource(fonte);
        if (source is null) return InvalidData(context, "Informe uma fonte válida para a análise.");

        var (start, endExclusive) = UtcDayRange(startDate, endDate);
        var query = from transaction in db.OpenFinanceTransactions
                    join account in db.OpenFinanceAccounts on transaction.AccountId equals account.Id
                    where transaction.PersonId == person.Id && account.PersonId == person.Id
                        && transaction.SignedAmount < 0m && transaction.Review != ReviewStates.Discarded
                        && transaction.CounterpartId == null && !transaction.IsInvestment
                        && (transaction.Type == null || transaction.Type.ToUpper() != ProviderTransferType)
                        && transaction.Date >= start && transaction.Date < endExclusive
                    select new { transaction, account };

        if (contaId.HasValue)
        {
            if (!await AccountBelongsToPersonAsync(db, contaId.Value, person.Id, ct))
                return NotFound(context, "A conta não foi encontrada.");
            query = query.Where(x => x.account.Id == contaId.Value);
        }
        else if (AccountTypeOf(source) is { } accountType)
        {
            query = query.Where(x => x.account.Type == accountType);
        }

        var currencies = await query.Select(x => x.transaction.Currency).Distinct().OrderBy(x => x).ToListAsync(ct);
        if (!TryChooseCurrency(currencies, moeda, out var currency))
            return NotFound(context, "A moeda não possui movimentações disponíveis.");

        var groups = await query
            .Where(x => x.transaction.Currency == currency)
            .GroupBy(x => x.transaction.PersonalCategory ?? UncategorizedLabel)
            .Select(x => new { Category = x.Key, Amount = x.Sum(item => -item.transaction.SignedAmount) })
            .OrderByDescending(x => x.Amount)
            .ToListAsync(ct);
        var total = groups.Sum(x => x.Amount);
        return Results.Ok(new
        {
            fonte = source,
            moeda = currency,
            dataInicial = startDate,
            dataFinal = endDate,
            total,
            categorias = groups.Select(x => new
            {
                categoria = x.Category,
                valor = x.Amount,
                percentual = total == 0m ? 0m : decimal.Round(x.Amount * 100m / total, 2),
            }),
            observacao = ImportedDataNotice,
        });
    }

    /// <summary>Incoming, outgoing and result for each of the last N months (months without data show zero).</summary>
    /// <remarks>The parameter names are the query string keys (refactor PR 4b).</remarks>
    private static async Task<IResult> SummarizeByMonthAsync(
        int? meses, string? moeda, Guid? contaId, string? fonte, AssistantDbContext db,
        ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        var monthCount = meses ?? DefaultSummaryMonths;
        if (monthCount is < 1 or > MaxSummaryMonths) return InvalidData(context, "Informe entre 1 e 24 meses.");

        var source = NormalizeSource(fonte);
        if (source is null) return InvalidData(context, "Informe uma fonte válida para o resumo.");

        var transactions = db.OpenFinanceTransactions.Where(x => x.PersonId == person.Id);
        if (contaId.HasValue)
        {
            if (!await AccountBelongsToPersonAsync(db, contaId.Value, person.Id, ct))
                return NotFound(context, "A conta não foi encontrada.");
            transactions = transactions.Where(x => x.AccountId == contaId.Value);
        }
        else if (AccountTypeOf(source) is { } accountType)
        {
            var sourceAccounts = db.OpenFinanceAccounts
                .Where(x => x.PersonId == person.Id && x.Type == accountType)
                .Select(x => x.Id);
            transactions = transactions.Where(x => sourceAccounts.Contains(x.AccountId));
        }

        var currencies = await transactions.Select(x => x.Currency).Distinct().OrderBy(x => x).ToListAsync(ct);
        if (!TryChooseCurrency(currencies, moeda, out var currency))
            return NotFound(context, "A moeda não possui movimentações disponíveis.");

        var now = clock.GetUtcNow().UtcDateTime;
        var firstMonth = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero).AddMonths(1 - monthCount);
        var totalsByMonth = await transactions
            .Where(x => x.Currency == currency && x.Date >= firstMonth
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
            return new { mes = month.ToString("yyyy-MM"), entradas = incoming, saidas = outgoing, resultado = incoming - outgoing };
        });
        return Results.Ok(new { fonte = source, moeda = currency, meses = monthCount, resumo = summary, moedas = currencies });
    }

    /// <summary>Whole days in UTC: [start 00:00, day after the end 00:00).</summary>
    private static (DateTimeOffset Start, DateTimeOffset EndExclusive) UtcDayRange(DateOnly start, DateOnly end)
        => (new DateTimeOffset(start.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero),
            new DateTimeOffset(end.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero));

    /// <summary>"contas" (default), "cartoes" or "todas"; null when the value is not recognized.</summary>
    private static string? NormalizeSource(string? source)
    {
        var normalized = string.IsNullOrWhiteSpace(source) ? BankAccountsSource : source.Trim().ToLowerInvariant();
        return normalized is BankAccountsSource or CardsSource or AllSources ? normalized : null;
    }

    /// <summary>The Pluggy account type of the source; null for "todas" (no filter).</summary>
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
