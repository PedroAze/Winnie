using Finance.Mobile.Core.Presentation;

namespace Finance.Mobile.Core.Tests;

public class AssistantLabelsTests
{
    // Os códigos precisam bater com os que a API aceita (PersonalCategories e PersonalTransaction);
    // se um lado mudar, este teste e os testes de contrato da API apontam a diferença.
    [Fact]
    public void Categorias_do_open_finance_usam_os_codigos_da_api()
        => Assert.Equal(
            ["food", "housing", "transport", "health", "education", "leisure", "subscriptions", "salary", "transfer", "investments", "other"],
            AssistantLabels.OpenFinanceCategories.Select(x => x.Code));

    [Fact]
    public void Categorias_pessoais_usam_os_codigos_da_api()
        => Assert.Equal(
            ["unidentified", "food", "housing", "transport", "health", "leisure", "education", "shopping", "services", "income", "other"],
            AssistantLabels.PersonalCategories.Select(x => x.Code));

    [Theory]
    [InlineData("health", "Saúde")]
    [InlineData("income", "Remuneração")]
    [InlineData(null, "Sem categoria")]
    [InlineData("", "Sem categoria")]
    [InlineData("Pets", "Pets")] // categoria que o app ainda não conhece aparece como veio
    public void Categoria_mostra_o_rotulo_em_portugues(string? code, string expected)
        => Assert.Equal(expected, AssistantLabels.Category(code));

    [Fact]
    public void Rotulos_de_uma_lista_nao_se_repetem()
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
    [InlineData("requer_conciliacao", 0)] // código antigo não é reconhecido: cai na primeira opção
    [InlineData(null, 0)]
    public void Indice_pre_seleciona_pelo_codigo(string? code, int expected)
        => Assert.Equal(expected, AssistantLabels.IndexOf(AssistantLabels.Reviews, code));
}
