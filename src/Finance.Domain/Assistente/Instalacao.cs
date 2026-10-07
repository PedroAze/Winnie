namespace Finance.Domain.Assistente;

public sealed class Instalacao
{
    public Guid Id { get; private set; }
    public Guid PessoaId { get; private set; }
    public bool Ativa { get; private set; }
    public string Origens { get; private set; } = "";
    public DateTimeOffset? ConsentimentoEm { get; private set; }
    public void Configurar(string[] origens, bool ativa, DateTimeOffset agora)
    {
        if (origens is null || origens.Any(x => x is not ("nubank" or "itau" or "bradesco")) || origens.Distinct().Count() != origens.Length)
            throw new ArgumentException("Origens invalidas.", nameof(origens));
        if (ativa && origens.Length == 0) throw new ArgumentException("Selecione ao menos uma origem.", nameof(origens));
        Origens = string.Join(",", origens.OrderBy(x => x, StringComparer.Ordinal));
        Ativa = ativa; ConsentimentoEm = agora;
    }
    public bool Autoriza(string banco) => Ativa && Origens.Split(',').Contains(banco, StringComparer.Ordinal);
    private Instalacao() { }
    public Instalacao(Guid id, Guid pessoaId)
    {
        if (id == Guid.Empty || pessoaId == Guid.Empty) throw new ArgumentException("Identidades obrigatorias.");
        Id = id; PessoaId = pessoaId; Ativa = false;
    }
}
