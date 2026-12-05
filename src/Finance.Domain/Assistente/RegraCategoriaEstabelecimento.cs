namespace Finance.Domain.Assistente;

public sealed class RegraCategoriaEstabelecimento
{
    public Guid Id { get; private set; }
    public Guid PessoaId { get; private set; }
    public string ChaveEstabelecimento { get; private set; } = "";
    public string Categoria { get; private set; } = "";
    private RegraCategoriaEstabelecimento() { }
    public RegraCategoriaEstabelecimento(Guid id, Guid pessoaId, string chave, string categoria)
    { Id = id; PessoaId = pessoaId; ChaveEstabelecimento = chave.Trim(); Categoria = categoria.Trim(); }
    public void AtualizarCategoria(string categoria) => Categoria = categoria.Trim();
}
