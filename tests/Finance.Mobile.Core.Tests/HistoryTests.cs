using System.Net;
using System.Text.Json;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class HistoryTests
{
    private static object Transaction(string id, string? description = "COMPRA LOJA", string? personal = null,
        decimal signedAmount = -12.5m, string? internalType = null, string? accountName = "Conta") => new
    {
        id,
        date = new DateTimeOffset(2026, 12, 10, 15, 0, 0, TimeSpan.Zero),
        description,
        personalDescription = personal,
        signedAmount,
        currency = "BRL",
        category = (string?)null,
        review = "pending",
        needsReconciliation = false,
        internalMovementType = internalType,
        account = new { name = accountName },
        institution = new { name = "Banco A" },
    };

    private static object Page(params object[] transactions) => new
    {
        total = transactions.Length,
        page = 1,
        hasPreviousPage = false,
        hasNextPage = true,
        appliedFilters = new { startDate = "2026-11-13", endDate = "2026-12-13" },
        transactions,
    };

    [Fact]
    public void AnEmptyFilterAsksOnlyForThePage()
    {
        Assert.Equal("open-finance/history/transactions?page=1", HistoryFilter.None.Route);
    }

    [Fact]
    public void EveryFilterGoesToTheQueryTrimmedAndEscaped()
    {
        var filter = new HistoryFilter(
            Search: "  pão & café ",
            StartDate: new DateOnly(2026, 11, 1),
            EndDate: new DateOnly(2026, 11, 30),
            InstitutionId: "i1",
            AccountId: "a1",
            Direction: HistoryDirection.Outflows,
            Review: "reviewed",
            Category: "food",
            Page: 3);

        Assert.Equal(
            "open-finance/history/transactions?page=3&search=p%C3%A3o%20%26%20caf%C3%A9&startDate=2026-11-01&endDate=2026-11-30"
            + "&institutionId=i1&accountId=a1&direction=outflow&review=reviewed&category=food",
            filter.Route);
    }

    [Theory]
    [InlineData(HistoryDirection.All, null)]
    [InlineData(HistoryDirection.Inflows, "direction=inflow")]
    [InlineData(HistoryDirection.Outflows, "direction=outflow")]
    public void DirectionIsSentOnlyWhenChosen(HistoryDirection direction, string? expected)
    {
        var route = new HistoryFilter(Direction: direction).Route;

        if (expected is null) Assert.DoesNotContain("direction", route);
        else Assert.Contains(expected, route);
    }

    [Fact]
    public void ABlankSearchIsLeftOut()
    {
        Assert.Equal(HistoryFilter.None.Route, new HistoryFilter(Search: "   ").Route);
    }

    [Fact]
    public async Task OptionsUseNamesWithFallbacks()
    {
        var api = new RoutedApi().Answer("filter-options", new
        {
            institutions = new object[] { new { id = "i1", name = "Banco A" }, new { id = "i2", name = (string?)null } },
            accounts = new object[] { new { id = "a1", name = (string?)null } },
            categories = new[] { "food", "transport" },
        });

        var options = await new HistoryService(api.Client).LoadOptionsAsync();

        Assert.Equal([new NamedOption("i1", "Banco A"), new NamedOption("i2", "Instituição")], options.Institutions);
        Assert.Equal(new NamedOption("a1", "Conta"), Assert.Single(options.Accounts));
        Assert.Equal(["food", "transport"], options.Categories);
    }

    [Fact]
    public async Task APageCarriesItsSummaryAndItems()
    {
        var api = new RoutedApi().Answer("history/transactions", Page(Transaction("t1"), Transaction("t2", internalType: HistoryItem.Investment)));

        var page = await new HistoryService(api.Client).LoadPageAsync(HistoryFilter.None);

        Assert.Equal("2 resultado(s) · página 1\nPeríodo: 2026-11-13 a 2026-12-13", page.Summary);
        Assert.False(page.HasPreviousPage);
        Assert.True(page.HasNextPage);
        Assert.Equal(-12.5m, page.Items[0].SignedAmount);
        Assert.Null(page.Items[0].InternalMark);
        Assert.Equal("↔ Investimento (fora dos totais)", page.Items[1].InternalMark);
    }

    [Fact]
    public async Task ThePersonalDescriptionWinsButTheDetailKeepsTheOriginal()
    {
        var api = new RoutedApi().Answer("history/transactions", Page(
            Transaction("t1", description: "PIX 123", personal: "Aluguel"),
            Transaction("t2", description: null, personal: null, accountName: null)));

        var items = (await new HistoryService(api.Client).LoadPageAsync(HistoryFilter.None)).Items;

        Assert.Equal("Aluguel", items[0].Title);
        Assert.Equal("PIX 123", items[0].OriginalDescription);
        Assert.Equal("Sem descrição", items[1].Title);
        Assert.Equal("Sem descrição", items[1].OriginalDescription);
        Assert.Equal("Conta", items[1].Account);
    }

    [Fact]
    public async Task BulkActionsReportWhatTheyDid()
    {
        var api = new RoutedApi()
            .Answer("categories/suggest", new { classified = 4, withoutSuggestion = 1 })
            .Answer("merchants/enrich", new { enriched = 2, analyzed = 9 });
        var service = new HistoryService(api.Client);

        Assert.StartsWith("4 sugestão(ões) criada(s).", await service.SuggestCategoriesAsync());
        Assert.Equal("2 estabelecimento(s) identificado(s) em 9 descrição(ões).", await service.EnrichMerchantsAsync());
        Assert.All(api.Methods, x => Assert.Equal(HttpMethod.Post, x));
    }

    [Fact]
    public async Task FailuresAreLeftToTheScreen()
    {
        var api = new RoutedApi().Fail("history/transactions", HttpStatusCode.InternalServerError);

        await Assert.ThrowsAsync<ApiFailure>(() => new HistoryService(api.Client).LoadPageAsync(HistoryFilter.None));
    }

    [Fact]
    public async Task SavingAReviewSendsTheChoicesAndDropsABlankDescription()
    {
        var api = new RoutedApi().Answer("t1/review", new { });
        var service = new TransactionReviewService(api.Client);

        var message = await service.SaveAsync("t1", new TransactionReview("reviewed", "food", "   ", true));

        Assert.Equal(TransactionReviewService.Saved, message);
        Assert.Equal(HttpMethod.Patch, api.Methods.Single());
        using var body = JsonDocument.Parse(api.Bodies.Single());
        Assert.Equal("reviewed", body.RootElement.GetProperty("review").GetString());
        Assert.Equal("food", body.RootElement.GetProperty("category").GetString());
        Assert.Equal(JsonValueKind.Null, body.RootElement.GetProperty("personalDescription").ValueKind);
        Assert.True(body.RootElement.GetProperty("needsReconciliation").GetBoolean());
    }

    [Fact]
    public async Task APersonalDescriptionIsTrimmedAndNoCategoryIsSentAsNull()
    {
        var api = new RoutedApi().Answer("t1/review", new { });

        await new TransactionReviewService(api.Client).SaveAsync("t1", new TransactionReview("pending", null, "  Mercado  ", false));

        using var body = JsonDocument.Parse(api.Bodies.Single());
        Assert.Equal("Mercado", body.RootElement.GetProperty("personalDescription").GetString());
        Assert.Equal(JsonValueKind.Null, body.RootElement.GetProperty("category").ValueKind);
    }

    [Fact]
    public async Task UndoingAnInternalMovementDeletesTheMark()
    {
        var api = new RoutedApi().Answer("t1/internal-movement", new { pairs = 0, undone = 1 });

        var message = await new TransactionReviewService(api.Client).UndoInternalMovementAsync("t1");

        Assert.Equal(TransactionReviewService.BackInTotals, message);
        Assert.Equal(HttpMethod.Delete, api.Methods.Single());
    }

    [Theory]
    [InlineData(HistoryItem.BetweenAccounts, "Não é entre minhas contas")]
    [InlineData(HistoryItem.Investment, "Não é investimento")]
    public void InternalMovementsExplainThemselves(string type, string undoLabel)
    {
        Assert.Equal(undoLabel, TransactionReviewService.InternalMovement(type)!.Value.UndoLabel);
        Assert.Null(TransactionReviewService.InternalMovement(null));
    }
}
