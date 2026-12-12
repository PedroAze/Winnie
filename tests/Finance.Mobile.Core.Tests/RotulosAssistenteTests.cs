using Finance.Mobile.Core.Apresentacao;

namespace Finance.Mobile.Core.Tests;

public class RotulosAssistenteTests
{
    // Os códigos precisam bater com os que a API aceita (PersonalCategories e PersonalTransaction);
    // se um lado mudar, este teste e os testes de contrato da API apontam a diferença.
    [Fact]
    public void Categorias_do_open_finance_usam_os_codigos_da_api()
        => Assert.Equal(
            ["food", "housing", "transport", "health", "education", "leisure", "subscriptions", "salary", "transfer", "investments", "other"],
            RotulosAssistente.CategoriasOpenFinance.Select(x => x.Codigo));

    [Fact]
    public void Categorias_pessoais_usam_os_codigos_da_api()
        => Assert.Equal(
            ["unidentified", "food", "housing", "transport", "health", "leisure", "education", "shopping", "services", "income", "other"],
            RotulosAssistente.CategoriasPessoais.Select(x => x.Codigo));

    [Theory]
    [InlineData("health", "Saúde")]
    [InlineData("income", "Remuneração")]
    [InlineData(null, "Sem categoria")]
    [InlineData("", "Sem categoria")]
    [InlineData("Pets", "Pets")] // categoria que o app ainda não conhece aparece como veio
    public void Categoria_mostra_o_rotulo_em_portugues(string? codigo, string esperado)
        => Assert.Equal(esperado, RotulosAssistente.Categoria(codigo));

    [Fact]
    public void Rotulos_de_uma_lista_nao_se_repetem()
    {
        foreach (var lista in new[] { RotulosAssistente.CategoriasOpenFinance, RotulosAssistente.CategoriasPessoais, RotulosAssistente.Revisoes })
        {
            Assert.Equal(lista.Count, lista.Select(x => x.Rotulo).Distinct().Count());
            Assert.Equal(lista.Count, lista.Select(x => x.Codigo).Distinct().Count());
        }
    }

    [Theory]
    [InlineData("needs_reconciliation", 3)]
    [InlineData("pending", 0)]
    [InlineData("requer_conciliacao", 0)] // código antigo não é reconhecido: cai na primeira opção
    [InlineData(null, 0)]
    public void Indice_pre_seleciona_pelo_codigo(string? codigo, int esperado)
        => Assert.Equal(esperado, RotulosAssistente.Indice(RotulosAssistente.Revisoes, codigo));
}
