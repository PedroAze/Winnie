using System.Net;
using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public sealed class MonthlyFlowTests
{
    private static readonly FlowSource Checking = new(Guid.NewGuid(), "Banco A", "Conta corrente", "BANK");
    private static readonly FlowSource Savings = new(Guid.NewGuid(), "Banco A", "Agenda", "BANK");
    private static readonly FlowSource Card = new(Guid.NewGuid(), "Banco B", "Cartão", "CREDIT");
    private static readonly FlowSource[] Sources = [Card, Checking, Savings];

    private static RoutedApi SummaryApi() => new RoutedApi().Answer("monthly-summary", new
    {
        source = "accounts",
        currency = "BRL",
        summary = new[]
        {
            new { month = "2026-11", inflows = 100.5m, outflows = 40m },
            new { month = "2026-12", inflows = 0m, outflows = 10m },
        },
    });

    [Fact]
    public async Task LoadsEveryMonthWithTheSummaryCurrency()
    {
        var flow = await new MonthlyFlowService(SummaryApi().Client).LoadAsync(FlowSelection.AllBankAccounts);

        Assert.Equal(2, flow.Count);
        Assert.Equal(new MonthlyFlow("2026-11", 100.5m, 40m, "BRL"), flow[0]);
        Assert.Equal(60.5m, flow[0].Net);
        Assert.Equal(-10m, flow[1].Net);
    }

    [Fact]
    public async Task AllBankAccountsAndAllCardsAskForTheirSourceOnly()
    {
        var api = SummaryApi();
        var service = new MonthlyFlowService(api.Client);

        await service.LoadAsync(FlowSelection.AllBankAccounts);
        await service.LoadAsync(FlowSelection.AllCards);

        Assert.EndsWith("monthly-summary?source=accounts", api.Calls[0]);
        Assert.EndsWith("monthly-summary?source=cards", api.Calls[1]);
    }

    [Fact]
    public async Task OneSourceIsSentAsTheAccountId()
    {
        var api = SummaryApi();
        var service = new MonthlyFlowService(api.Client);

        await service.LoadAsync(FlowSelection.For(Checking));
        await service.LoadAsync(FlowSelection.For(Card));

        Assert.EndsWith($"?source=accounts&accountId={Checking.Id}", api.Calls[0]);
        Assert.EndsWith($"?source=cards&accountId={Card.Id}", api.Calls[1]);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task AFailureGivesAnEmptyFlowInsteadOfStoppingTheDashboard(HttpStatusCode status)
    {
        var api = new RoutedApi().Fail("monthly-summary", status);

        var flow = await new MonthlyFlowService(api.Client).LoadAsync(FlowSelection.AllCards);

        Assert.Empty(flow);
    }

    [Fact]
    public async Task ANetworkFailureAlsoGivesAnEmptyFlow()
    {
        var api = new RoutedApi().Respond("monthly-summary", () => throw new HttpRequestException("offline"));

        var flow = await new MonthlyFlowService(api.Client).LoadAsync(FlowSelection.AllBankAccounts);

        Assert.Empty(flow);
    }

    [Theory]
    [InlineData("2026-07", "jul.")]
    [InlineData("2026-12", "dez.")]
    [InlineData("julho", "julho")]
    [InlineData("", "")]
    public void MonthLabelIsTheShortPortugueseNameOrTheRawValue(string month, string expected) =>
        Assert.Equal(expected, new MonthlyFlow(month, 0, 0, "BRL").MonthLabel);

    [Fact]
    public void ASelectionWhoseSourceWasRemovedFallsBackToAllBankAccounts()
    {
        var goneCard = new FlowSelection(true, Guid.NewGuid());

        Assert.Equal(FlowSelection.AllBankAccounts, MonthlyFlowService.KeepIfAvailable(goneCard, Sources));
        Assert.Equal(FlowSelection.AllCards, MonthlyFlowService.KeepIfAvailable(FlowSelection.AllCards, Sources));
        Assert.Equal(FlowSelection.For(Card), MonthlyFlowService.KeepIfAvailable(FlowSelection.For(Card), Sources));
        Assert.Equal(FlowSelection.AllBankAccounts, MonthlyFlowService.KeepIfAvailable(FlowSelection.AllBankAccounts, []));
    }

    [Fact]
    public void CardTextsAreUsedForAllCardsAndForOneCard()
    {
        Assert.True(MonthlyFlowService.IsCardSummary(FlowSelection.AllCards, Sources));
        Assert.True(MonthlyFlowService.IsCardSummary(FlowSelection.For(Card), Sources));
        Assert.False(MonthlyFlowService.IsCardSummary(FlowSelection.AllBankAccounts, Sources));
        Assert.False(MonthlyFlowService.IsCardSummary(FlowSelection.For(Checking), Sources));
        Assert.Equal("Compras e cobranças", MonthlyFlowService.OutflowLabel(cardSummary: true));
        Assert.Equal("Entradas", MonthlyFlowService.InflowLabel(cardSummary: false));
    }

    [Fact]
    public void DescriptionNamesTheSourceOrExplainsTheTotal()
    {
        Assert.StartsWith("Ainda não há movimentações", MonthlyFlowService.Describe(FlowSelection.For(Card), Sources, 0));
        Assert.StartsWith("Fonte: Banco B · Cartão.", MonthlyFlowService.Describe(FlowSelection.For(Card), Sources, 2));
        Assert.StartsWith("Gastos no cartão.", MonthlyFlowService.Describe(FlowSelection.AllCards, Sources, 2));
        Assert.StartsWith("Fluxo de caixa das contas", MonthlyFlowService.Describe(FlowSelection.AllBankAccounts, Sources, 2));
    }

    [Fact]
    public void OptionsListTheTotalsThenBankAccountsThenCardsByName()
    {
        var labels = MonthlyFlowService.Options(Sources).Select(x => x.Label).ToArray();

        Assert.Equal(
        [
            "Fluxo de caixa (todas as contas bancárias)",
            "Gastos no cartão (todos os cartões)",
            "Banco A · Agenda",
            "Banco A · Conta corrente",
            "Banco B · Cartão",
        ], labels);
    }
}
