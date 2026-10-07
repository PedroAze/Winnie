using Finance.Domain.Assistente;
namespace Finance.Domain.Tests.Assistente;

public class EntidadesPessoaisTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void NomeInvalidoPreservaPerfil(string nome)
    {
        var pessoa = new Pessoa(Guid.NewGuid(), " Ana ");
        Assert.Throws<ArgumentException>(() => pessoa.AlterarNome(nome));
        Assert.Equal("Ana", pessoa.NomeExibicao);
    }
    [Fact]
    public void IdentidadesObrigatoriasEInstalacaoComecaInativa()
    {
        Assert.Throws<ArgumentException>(() => new Pessoa(Guid.Empty, "Ana"));
        Assert.Throws<ArgumentException>(() => new Pessoa(Guid.NewGuid(), new string('a', 101)));
        var pessoa = new Pessoa(Guid.NewGuid(), new string('a', 100));
        var instalacao = new Instalacao(Guid.NewGuid(), pessoa.Id);
        Assert.False(instalacao.Ativa);
        Assert.Equal(pessoa.Id, instalacao.PessoaId);
        Assert.Throws<ArgumentException>(() => new Instalacao(Guid.NewGuid(), Guid.Empty));
    }
    private static Observacao Criar(DateTimeOffset agora) => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "nubank", "fixture.sintetica", agora, agora, "hmac");
    [Fact]
    public void ConfirmacaoInvalidaPreservaPendenciaEPrimeiroRecebimento()
    {
        var agora = new DateTimeOffset(2026, 10, 3, 23, 30, 0, TimeSpan.FromHours(-3));
        var obs = Criar(agora); obs.AguardarRevisao("dados_incompletos");
        Assert.ThrowsAny<ArgumentException>(() => obs.Confirmar(new(0, "BRL", "saida", new DateOnly(2026, 10, 3)), agora));
        Assert.Equal("pendente", obs.Estado);
        Assert.Equal("dados_incompletos", obs.Motivo);
        Assert.Equal(new DateOnly(2026, 10, 3), obs.DataLocalRecebimento);
        Assert.Equal(agora, obs.PrimeiroRecebimento);
        var m = obs.Confirmar(new(10, "BRL", "saida", new DateOnly(2026, 10, 2)), agora);
        Assert.Equal("confirmada", obs.Estado); Assert.Equal("pessoa", m.ProcedenciaData);
        Assert.Throws<InvalidOperationException>(() => obs.AguardarRevisao("reprocessar"));
        Assert.Throws<InvalidOperationException>(() => obs.Confirmar(new(10, "BRL", "saida", m.Data), agora));
        obs.ExcluirMovimentacao(); Assert.Equal("excluida", obs.Estado);
    }
    [Fact]
    public void ExpiracaoExataEm30DiasImpedeConfirmacaoEDescarteNaoReabre()
    {
        var agora = DateTimeOffset.UtcNow; var obs = Criar(agora); obs.AguardarRevisao("dados_incompletos");
        Assert.False(obs.Expirar(agora.AddDays(30).AddTicks(-1)));
        Assert.True(obs.Expirar(agora.AddDays(30)));
        Assert.Equal("expirada", obs.Estado);
        Assert.Throws<InvalidOperationException>(() => obs.Confirmar(new(10, "BRL", "entrada", new DateOnly(2026, 10, 3)), agora.AddDays(30)));
        var outra = Criar(agora); outra.AguardarRevisao("incompleta"); outra.Descartar();
        Assert.False(outra.Expirar(agora.AddDays(31)));
        Assert.Throws<InvalidOperationException>(() => outra.AguardarRevisao("reprocessar"));
        Assert.Equal("descartada", outra.Estado);
    }
    [Fact]
    public void ObservacaoIgnoradaNaoPodeSerReabertaOuConfirmada()
    {
        var agora = DateTimeOffset.UtcNow;
        var obs = Criar(agora); obs.Ignorar();
        Assert.Equal("ignorada", obs.Estado);
        Assert.Throws<InvalidOperationException>(() => obs.AguardarRevisao("reprocessar"));
        Assert.Throws<InvalidOperationException>(() => obs.Confirmar(new(10, "BRL", "entrada", new DateOnly(2026, 10, 3)), agora));
    }
}
