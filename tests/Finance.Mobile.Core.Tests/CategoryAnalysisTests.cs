using System.Net;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class CategoryAnalysisTests
{
    private static readonly DateOnly Today = new(2026, 12, 13);

    [Fact]
    public void WithoutDatesOnlyTheSourceIsSent()
    {
        var filter = new CategoryAnalysisFilter(SpendingSource.Cards);

        Assert.Equal("open-finance/history/category-summary?source=cards", filter.Route);
        Assert.Equal("últimos 30 dias", filter.PeriodText);
    }

    [Fact]
    public void PeriodAndAccountGoToTheQuery()
    {
        var filter = new CategoryAnalysisFilter(SpendingSource.Accounts, new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30), "a1");

        Assert.Equal("open-finance/history/category-summary?source=accounts&startDate=2026-11-01&endDate=2026-11-30&accountId=a1", filter.Route);
        Assert.Equal("01/11/2026 a 30/11/2026", filter.PeriodText);
    }

    [Fact]
    public void Last30DaysIncludesToday()
    {
        var filter = CategoryAnalysisFilter.Last30Days(SpendingSource.Accounts, Today);

        Assert.Equal(new DateOnly(2026, 11, 14), filter.StartDate);
        Assert.Equal(Today, filter.EndDate);
    }

    [Fact]
    public void ThisMonthStartsOnTheFirst()
    {
        var filter = CategoryAnalysisFilter.ThisMonth(SpendingSource.Cards, Today);

        Assert.Equal(new DateOnly(2026, 12, 1), filter.StartDate);
        Assert.Equal(SpendingSource.Cards, filter.Source);
    }

    [Fact]
    public void OnlyOneDateIsDescribedWithTheOpenEnd()
    {
        Assert.Equal("início a 30/11/2026", new CategoryAnalysisFilter(EndDate: new DateOnly(2026, 11, 30)).PeriodText);
        Assert.Equal("01/11/2026 a hoje", new CategoryAnalysisFilter(StartDate: new DateOnly(2026, 11, 1)).PeriodText);
    }

    [Theory]
    [InlineData(2, 1, false)]
    [InlineData(1, 1, true)]
    [InlineData(1, 2, true)]
    public void TheStartMayNotComeAfterTheEnd(int startDay, int endDay, bool valid)
    {
        var filter = new CategoryAnalysisFilter(StartDate: new DateOnly(2026, 12, startDay), EndDate: new DateOnly(2026, 12, endDay));

        Assert.Equal(valid, filter.HasValidPeriod);
    }

    [Fact]
    public async Task AnInvalidPeriodIsRefusedWithoutAskingTheApi()
    {
        var api = new RoutedApi();
        var filter = new CategoryAnalysisFilter(StartDate: new DateOnly(2026, 12, 2), EndDate: new DateOnly(2026, 12, 1));

        var error = await Assert.ThrowsAsync<ArgumentException>(() => new CategoryAnalysisService(api.Client).LoadAsync(filter));

        Assert.StartsWith(CategoryAnalysisFilter.InvalidPeriod, error.Message);
        Assert.Empty(api.Calls);
    }

    [Fact]
    public async Task SpendingComesWithLabelsAndTheSummaryCurrency()
    {
        var api = new RoutedApi().Answer("category-summary", new
        {
            currency = "BRL",
            categories = new object[]
            {
                new { category = "food", amount = 300m, percentage = 75m },
                new { category = (string?)null, amount = 100m, percentage = 25m },
            },
        });

        var spending = await new CategoryAnalysisService(api.Client).LoadAsync(new CategoryAnalysisFilter());

        Assert.Equal(new CategorySpending("Alimentação", 300m, 75m, "BRL"), spending[0]);
        Assert.Equal(AssistantLabels.Uncategorized, spending[1].Label);
        Assert.Equal("25,00%", spending[1].PercentageText);
    }

    [Fact]
    public async Task AccountsKeepTheirTypeToBeSplitBySource()
    {
        var api = new RoutedApi().Answer("filter-options", new
        {
            institutions = Array.Empty<object>(),
            accounts = new object[]
            {
                new { id = "a1", name = "Conta corrente", type = "BANK" },
                new { id = "c1", name = (string?)null, type = "CREDIT" },
            },
            categories = Array.Empty<string>(),
        });

        var accounts = await new CategoryAnalysisService(api.Client).LoadAccountsAsync();

        Assert.Equal(["a1"], accounts.Where(x => x.BelongsTo(SpendingSource.Accounts)).Select(x => x.Id));
        Assert.Equal(new AnalysisAccount("c1", "Conta", "CREDIT"), Assert.Single(accounts, x => x.BelongsTo(SpendingSource.Cards)));
    }

    [Fact]
    public async Task ApiFailuresAreLeftToTheScreen()
    {
        var api = new RoutedApi().Fail("category-summary", HttpStatusCode.BadRequest);

        await Assert.ThrowsAsync<ApiFailure>(() => new CategoryAnalysisService(api.Client).LoadAsync(new CategoryAnalysisFilter()));
    }
}
