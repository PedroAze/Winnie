namespace Finance.Domain.Assistente;

public sealed class Observacao
{
    public Guid Id { get; private set; }
    public Guid PessoaId { get; private set; }
    public Guid InstalacaoId { get; private set; }
    public Guid EventoId { get; private set; }
    public string Banco { get; private set; } = "";
    public string Pacote { get; private set; } = "";
    public DateTimeOffset PrimeiroRecebimento { get; private set; }
    public DateOnly DataLocalRecebimento { get; private set; }
    public DateTimeOffset CriadaEm { get; private set; }
    public string Hmac { get; private set; } = "";
    public string? Parser { get; private set; }
    public string? VersaoParser { get; private set; }
    public string Estado { get; private set; } = "recebida";
    public string? Motivo { get; private set; }
    private Observacao() { }
    public Observacao(Guid id, Guid pessoaId, Guid instalacaoId, Guid eventoId, string banco,
        string pacote, DateTimeOffset primeiroRecebimento, DateTimeOffset criadaEm, string hmac)
    {
        if (id == Guid.Empty || pessoaId == Guid.Empty || instalacaoId == Guid.Empty || eventoId == Guid.Empty)
            throw new ArgumentException("Identidades obrigatorias.");
        if (banco is not ("nubank" or "itau" or "bradesco")) throw new ArgumentException("Banco invalido.");
        if (string.IsNullOrWhiteSpace(pacote) || pacote.Length > 256) throw new ArgumentException("Pacote invalido.");
        if (string.IsNullOrWhiteSpace(hmac) || hmac.Length > 128) throw new ArgumentException("HMAC invalido.");
        Id = id; PessoaId = pessoaId; InstalacaoId = instalacaoId; EventoId = eventoId;
        Banco = banco; Pacote = pacote; PrimeiroRecebimento = primeiroRecebimento;
        DataLocalRecebimento = DateOnly.FromDateTime(primeiroRecebimento.DateTime);
        CriadaEm = criadaEm; Hmac = hmac;
    }
    public void Ignorar()
    {
        if (Estado != "recebida") throw new InvalidOperationException("Observacao ja processada.");
        Estado = "ignorada"; Motivo = null;
    }
    public void AguardarRevisao(string motivo)
    {
        if (Estado != "recebida") throw new InvalidOperationException("Observacao ja processada.");
        if (string.IsNullOrWhiteSpace(motivo) || motivo.Length > 500) throw new ArgumentException("Motivo invalido.");
        Estado = "pendente"; Motivo = motivo;
    }
    public MovimentacaoPessoal Confirmar(DadosMovimentacao dados, DateTimeOffset agora)
    {
        if (Estado != "pendente" || agora >= CriadaEm.AddDays(30)) throw new InvalidOperationException("Pendencia indisponivel.");
        var movimento = new MovimentacaoPessoal(Guid.NewGuid(), PessoaId, Id, Banco, dados);
        Estado = "confirmada"; Motivo = null;
        return movimento;
    }
    public void Descartar()
    {
        if (Estado != "pendente") throw new InvalidOperationException("Pendencia indisponivel.");
        Estado = "descartada"; Motivo = null;
    }
    public bool Expirar(DateTimeOffset agora)
    {
        if (Estado != "pendente" || agora < CriadaEm.AddDays(30)) return false;
        Estado = "expirada"; Motivo = "prazo_expirado"; return true;
    }
    public void ExcluirMovimentacao()
    {
        if (Estado != "confirmada") throw new InvalidOperationException("Observacao sem registro confirmado.");
        Estado = "excluida"; Motivo = null;
    }
}
