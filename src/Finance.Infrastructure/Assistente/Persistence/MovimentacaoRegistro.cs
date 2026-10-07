using Finance.Domain.Assistente;
using Finance.Infrastructure.Persistence;

namespace Finance.Infrastructure.Assistente.Persistence;

public sealed class MovimentacaoRegistro
{
    public Guid Id { get; set; }
    public Guid PessoaId { get; set; }
    public Guid ObservacaoId { get; set; }
    public string Banco { get; set; } = "";
    public decimal ValorInteiro { get; set; }
    public byte ValorCentavos { get; set; }
    public string Tipo { get; set; } = "";
    public string Moeda { get; set; } = "BRL";
    public DateOnly Data { get; set; }
    public string ProcedenciaData { get; set; } = "";
    public string Confirmacao { get; set; } = "";
    public string Categoria { get; set; } = "nao_identificada";
    public string? Fonte { get; set; }
    public string? Descricao { get; set; }
    public byte[] Versao { get; set; } = [];
    public MovimentacaoPessoal Dominio() => new(Id, PessoaId, ObservacaoId, Banco,
        new(ValorMonetarioPersistido.Restaurar(ValorInteiro, ValorCentavos), Moeda, Tipo, Data, Categoria, Fonte, Descricao), Confirmacao, ProcedenciaData);
    public static MovimentacaoRegistro De(MovimentacaoPessoal movimento)
    {
        var registro = new MovimentacaoRegistro { Id = movimento.Id, PessoaId = movimento.PessoaId, ObservacaoId = movimento.ObservacaoId, Banco = movimento.Banco };
        registro.Aplicar(movimento); return registro;
    }
    public void Aplicar(MovimentacaoPessoal movimento)
    {
        if (movimento.Id != Id || movimento.PessoaId != PessoaId || movimento.ObservacaoId != ObservacaoId || movimento.Banco != Banco)
            throw new InvalidOperationException("Origem imutavel.");
        (ValorInteiro, ValorCentavos) = ValorMonetarioPersistido.Separar(movimento.Valor);
        Tipo = movimento.Tipo; Moeda = movimento.Moeda; Data = movimento.Data;
        ProcedenciaData = movimento.ProcedenciaData; Confirmacao = movimento.Confirmacao;
        Categoria = movimento.Categoria; Fonte = movimento.Fonte; Descricao = movimento.Descricao;
    }
}
