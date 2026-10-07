namespace Finance.Domain.Assistente;

public sealed class Pessoa
{
    public Guid Id { get; private set; }
    public string NomeExibicao { get; private set; } = "";
    private Pessoa() { }
    public Pessoa(Guid id, string nomeExibicao)
    {
        if (id == Guid.Empty) throw new ArgumentException("Identidade obrigatoria.", nameof(id));
        AlterarNome(nomeExibicao);
        Id = id;
    }
    public void AlterarNome(string nome)
    {
        ArgumentNullException.ThrowIfNull(nome);
        var normalizado = nome.Trim();
        if (normalizado.Length is < 1 or > 100) throw new ArgumentException("Nome deve ter entre1 e100 caracteres.", nameof(nome));
        NomeExibicao = normalizado;
    }
}
