namespace Finance.Domain.Assistente;

public sealed class EstabelecimentoCnpj
{
    public string Cnpj { get; private set; } = "";
    public string? NomeFantasia { get; private set; }
    public string? RazaoSocial { get; private set; }
    public int? Cnae { get; private set; }
    public string? Atividade { get; private set; }
    public DateTimeOffset ConsultadoEm { get; private set; }
    private EstabelecimentoCnpj() { }
    public EstabelecimentoCnpj(string cnpj, string? nomeFantasia, string? razaoSocial, int? cnae, string? atividade, DateTimeOffset consultadoEm)
    { Cnpj = Finance.Domain.Assistente.Cnpj.ExtrairValido(cnpj) ?? throw new ArgumentException("CNPJ inválido.", nameof(cnpj)); NomeFantasia = nomeFantasia; RazaoSocial = razaoSocial; Cnae = cnae; Atividade = atividade; ConsultadoEm = consultadoEm; }
}
