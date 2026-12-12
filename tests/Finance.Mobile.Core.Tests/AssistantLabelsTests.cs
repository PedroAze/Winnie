using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public class AssistantLabelsTests
{
    // The codes must match the ones the API accepts (PersonalCategories and PersonalTransaction);
    // if one side changes, this test and the API contract tests point out the difference.
    [Fact]
    public void OpenFinanceCategoriesUseTheApiCodes()
        => Assert.Equal(
            ["food", "housing", "transport", "health", "education", "leisure", "subscriptions", "salary", "transfer", "investments", "other"],
            AssistantLabels.OpenFinanceCategories.Select(x => x.Code));

    [Fact]
    public void PersonalCategoriesUseTheApiCodes()
        => Assert.Equal(
            ["unidentified", "food", "housing", "transport", "health", "leisure", "education", "shopping", "services", "income", "other"],
            AssistantLabels.PersonalCategories.Select(x => x.Code));

    [Theory]
    [InlineData("health", "Saúde")]
    [InlineData("income", "Remuneração")]
    [InlineData(null, "Sem categoria")]
    [InlineData("", "Sem categoria")]
    [InlineData("Pets", "Pets")] // a category the app does not know yet is shown as received
    public void CategoryShowsThePortugueseLabel(string? code, string expected)
        => Assert.Equal(expected, AssistantLabels.Category(code));

    [Fact]
    public void LabelsInAListAreUnique()
    {
        foreach (var list in new[] { AssistantLabels.OpenFinanceCategories, AssistantLabels.PersonalCategories, AssistantLabels.Reviews })
        {
            Assert.Equal(list.Count, list.Select(x => x.Label).Distinct().Count());
            Assert.Equal(list.Count, list.Select(x => x.Code).Distinct().Count());
        }
    }

    [Theory]
    [InlineData("needs_reconciliation", 3)]
    [InlineData("pending", 0)]
    [InlineData("requer_conciliacao", 0)] // an old code is not recognized: falls back to the first option
    [InlineData(null, 0)]
    public void IndexPreselectsByCode(string? code, int expected)
        => Assert.Equal(expected, AssistantLabels.IndexOf(AssistantLabels.Reviews, code));
}
