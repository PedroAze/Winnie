using Finance.Domain.Assistente;

namespace Finance.Domain.Tests.Assistente;

public class MovimentacaoPessoalTests
{
    private static DadosMovimentacao Dados(decimal valor = 12.34m) => new(valor, "BRL", "saida", new DateOnly(2026, 10, 3));
    private static MovimentacaoPessoal Criar(DadosMovimentacao dados, string confirmacao = "automatica", string procedencia = "estimada_recebimento") =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "nubank", dados, confirmacao, procedencia);

    [Fact]
    public void DespesaNaoExigeSaldoECategoriaDesconhecidaNaoImpedeConfirmacao()
    {
        var movimento = Criar(Dados());
        Assert.Equal(12.34m, movimento.Valor);
        Assert.Equal("saida", movimento.Tipo);
        Assert.Equal("nao_identificada", movimento.Categoria);
        Assert.Equal("automatica", movimento.Confirmacao);
        Assert.Equal("estimada_recebimento", movimento.ProcedenciaData);
    }

    [Theory]
    [InlineData("0.01")]
    [InlineData("10000000000000000000000000.01")]
    [InlineData("79228162514264337593543950335")]
    public void PreservaValorExatoAteCapacidadeDecimal(string texto)
    {
        var valor = decimal.Parse(texto, System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal(valor, Criar(Dados(valor)).Valor);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("0.001")]
    [InlineData("1.999")]
    public void ValorInvalidoNaoAlteraEstado(string texto)
    {
        var movimento = Criar(Dados());
        var invalido = Dados(decimal.Parse(texto, System.Globalization.CultureInfo.InvariantCulture));
        Assert.ThrowsAny<ArgumentException>(() => movimento.Corrigir(invalido));
        Assert.Equal(12.34m, movimento.Valor);
        Assert.Equal("estimada_recebimento", movimento.ProcedenciaData);
    }

    [Theory]
    [InlineData("moeda")]
    [InlineData("tipo")]
    [InlineData("categoria")]
    [InlineData("fonte")]
    [InlineData("descricao")]
    public void RejeitaCamposInvalidosAntesDeMutar(string campo)
    {
        var movimento = Criar(Dados());
        var dados = campo switch
        {
            "moeda" => Dados(20) with { Moeda = "USD" },
            "tipo" => Dados(20) with { Tipo = "saque" },
            "categoria" => Dados(20) with { Categoria = "desconhecida" },
            "fonte" => Dados(20) with { Fonte = new string('a', 201) },
            _ => Dados(20) with { Descricao = new string('a', 501) }
        };
        Assert.ThrowsAny<ArgumentException>(() => movimento.Corrigir(dados));
        Assert.Equal(12.34m, movimento.Valor);
        Assert.Equal("estimada_recebimento", movimento.ProcedenciaData);
    }

    [Fact]
    public void CorrecaoMudaDataEProcedenciaMasPreservaOrigemEIdentidade()
    {
        var movimento = Criar(Dados());
        var identidade = (movimento.Id, movimento.PessoaId, movimento.ObservacaoId, movimento.Banco);
        movimento.Corrigir(Dados() with { Data = new DateOnly(2026, 9, 30), Fonte = "  Empresa A  ", Categoria = "remuneracao", Tipo = "entrada" });
        Assert.Equal(identidade, (movimento.Id, movimento.PessoaId, movimento.ObservacaoId, movimento.Banco));
        Assert.Equal(new DateOnly(2026, 9, 30), movimento.Data);
        Assert.Equal("pessoa", movimento.ProcedenciaData);
        Assert.Equal("Empresa A", movimento.Fonte);
        Assert.Equal("automatica", movimento.Confirmacao);
    }

    [Theory]
    [InlineData("notificacao")]
    [InlineData("estimada_recebimento")]
    [InlineData("pessoa")]
    public void CorrecaoMesmoDiaRegistraProcedenciaPessoa(string procedencia)
    {
        var movimento = Criar(Dados(), "pessoa", procedencia);
        movimento.Corrigir(Dados());
        Assert.Equal("pessoa", movimento.ProcedenciaData);
    }
}
