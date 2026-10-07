namespace Finance.Domain.Assistente;

public sealed class ConexaoOpenFinance
{
    public Guid Id { get; private set; }
    public Guid PessoaId { get; private set; }
    public string Provedor { get; private set; } = "pluggy";
    public string ItemId { get; private set; } = "";
    public string? Instituicao { get; private set; }
    public string Estado { get; private set; } = "";
    public DateTimeOffset? UltimaAtualizacaoExterna { get; private set; }
    public DateTimeOffset CriadaEm { get; private set; }

    private ConexaoOpenFinance() { }

    public ConexaoOpenFinance(
        Guid id,
        Guid pessoaId,
        string itemId,
        string? instituicao,
        string estado,
        DateTimeOffset agora)
    {
        if (id == Guid.Empty || pessoaId == Guid.Empty)
            throw new ArgumentException("Identidades obrigatorias.");
        ValidarItemId(itemId);

        Id = id;
        PessoaId = pessoaId;
        ItemId = itemId.Trim();
        Instituicao = Normalizar(instituicao, 200);
        Estado = Normalizar(estado, 50) ?? "desconhecido";
        CriadaEm = agora;
    }

    public void Atualizar(
        string? instituicao,
        string estado,
        DateTimeOffset? ultimaAtualizacaoExterna)
    {
        Instituicao = Normalizar(instituicao, 200);
        Estado = Normalizar(estado, 50) ?? "desconhecido";
        UltimaAtualizacaoExterna = ultimaAtualizacaoExterna;
    }

    private static void ValidarItemId(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId) || itemId.Trim().Length > 200)
            throw new ArgumentException("ItemId invalido.", nameof(itemId));
    }

    private static string? Normalizar(string? valor, int tamanho)
    {
        if (valor is null) return null;
        var normalizado = valor.Trim();
        if (normalizado.Length == 0) return null;
        if (normalizado.Length > tamanho)
            throw new ArgumentException($"Valor deve ter no maximo {tamanho} caracteres.");
        return normalizado;
    }
}
