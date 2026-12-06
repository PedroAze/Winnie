using Finance.Domain.Assistente;

namespace Finance.Domain.Tests.Assistente;

public sealed class ConciliadorMovimentacoesInternasTests
{
    private static readonly DateTimeOffset Dia = new(2026, 11, 10, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid ContaA = Guid.NewGuid();
    private static readonly Guid ContaB = Guid.NewGuid();
    private static readonly Guid Cartao = Guid.NewGuid();
    private static readonly Guid OutroCartao = Guid.NewGuid();

    [Fact]
    public void TransferenciaEntreContasPropriasViraPar()
    {
        var saida = Candidato(ContaA, "BANK", -500m);
        var entrada = Candidato(ContaB, "BANK", 500m, horas: 2);

        var par = Assert.Single(ConciliadorMovimentacoesInternas.Encontrar([saida, entrada]));

        Assert.Equal((saida.Id, entrada.Id), (par.SaidaId, par.EntradaId));
    }

    [Fact]
    public void PagamentoDaFaturaViraPar()
    {
        var pagamentoNoBanco = Candidato(ContaA, "BANK", -1234.56m);
        var recebidoNoCartao = Candidato(Cartao, "CREDIT", 1234.56m, horas: 30);

        Assert.Single(ConciliadorMovimentacoesInternas.Encontrar([pagamentoNoBanco, recebidoNoCartao]));
    }

    [Theory]
    [InlineData(72, true)]    // 3 dias: compensação de TED ou fatura
    [InlineData(73, false)]
    public void DiferencaDeDataTemLimiteDeTresDias(int horas, bool pareia)
    {
        var pares = ConciliadorMovimentacoesInternas.Encontrar(
            [Candidato(ContaA, "BANK", -500m), Candidato(ContaB, "BANK", 500m, horas: horas)]);

        Assert.Equal(pareia, pares.Count == 1);
    }

    [Fact]
    public void EntradaAntesDaSaidaTambemPareia()
        => Assert.Single(ConciliadorMovimentacoesInternas.Encontrar(
            [Candidato(ContaA, "BANK", -500m), Candidato(ContaB, "BANK", 500m, horas: -20)]));

    public static TheoryData<string, CandidatoConciliacao, CandidatoConciliacao> NaoSaoMovimentacaoInterna => new()
    {
        { "mesma conta", Candidato(ContaA, "BANK", -500m), Candidato(ContaA, "BANK", 500m) },
        { "um centavo de diferença", Candidato(ContaA, "BANK", -500m), Candidato(ContaB, "BANK", 499.99m) },
        { "moeda diferente", Candidato(ContaA, "BANK", -500m), Candidato(ContaB, "BANK", 500m, moeda: "USD") },
        { "mesmo sentido", Candidato(ContaA, "BANK", -500m), Candidato(ContaB, "BANK", -500m) },
        { "cartão para banco (estorno)", Candidato(Cartao, "CREDIT", -500m), Candidato(ContaA, "BANK", 500m) },
        { "cartão para cartão", Candidato(Cartao, "CREDIT", -500m), Candidato(OutroCartao, "CREDIT", 500m) },
        { "tipo de conta desconhecido", Candidato(ContaA, null, -500m), Candidato(ContaB, "BANK", 500m) },
    };

    [Theory]
    [MemberData(nameof(NaoSaoMovimentacaoInterna))]
    public void NaoPareiaQuandoAlgumaRegraFalha(string caso, CandidatoConciliacao saida, CandidatoConciliacao entrada)
    {
        _ = caso;
        Assert.Empty(ConciliadorMovimentacoesInternas.Encontrar([saida, entrada]));
    }

    [Fact]
    public void CandidatoMaisProximoNaDataVence()
    {
        var saida = Candidato(ContaA, "BANK", -500m);
        var longe = Candidato(ContaB, "BANK", 500m, horas: 48);
        var perto = Candidato(Cartao, "CREDIT", 500m, horas: 5);

        var par = Assert.Single(ConciliadorMovimentacoesInternas.Encontrar([saida, longe, perto]));

        Assert.Equal(perto.Id, par.EntradaId);
    }

    // Duas entradas igualmente prováveis: escolher uma seria chute, então nenhuma é pareada.
    [Fact]
    public void EmpateNaDistanciaDeixaSemPar()
    {
        var saida = Candidato(ContaA, "BANK", -500m);

        var pares = ConciliadorMovimentacoesInternas.Encontrar(
            [saida, Candidato(ContaB, "BANK", 500m, horas: 6), Candidato(Cartao, "CREDIT", 500m, horas: 6)]);

        Assert.Empty(pares);
    }

    [Fact]
    public void EmpateNaoLiberaUmCandidatoMaisDistante()
    {
        var saida = Candidato(ContaA, "BANK", -500m);

        var pares = ConciliadorMovimentacoesInternas.Encontrar(
        [
            saida,
            Candidato(ContaB, "BANK", 500m, horas: 6), Candidato(Cartao, "CREDIT", 500m, horas: -6),
            Candidato(OutroCartao, "CREDIT", 500m, horas: 40),
        ]);

        Assert.Empty(pares);
    }

    [Fact]
    public void CadaTransacaoEntraEmUmParSo()
    {
        var saida1 = Candidato(ContaA, "BANK", -200m);
        var entrada1 = Candidato(ContaB, "BANK", 200m, horas: 1);
        var saida2 = Candidato(ContaA, "BANK", -200m, horas: 24);
        var entrada2 = Candidato(ContaB, "BANK", 200m, horas: 25);

        var pares = ConciliadorMovimentacoesInternas.Encontrar([saida1, entrada1, saida2, entrada2])
            .Select(x => (x.SaidaId, x.EntradaId)).ToHashSet();

        Assert.Equal(new HashSet<(Guid, Guid)> { (saida1.Id, entrada1.Id), (saida2.Id, entrada2.Id) }, pares);
    }

    [Fact]
    public void SemCandidatosNaoHaPares()
        => Assert.Empty(ConciliadorMovimentacoesInternas.Encontrar([Candidato(ContaA, "BANK", -10m)]));

    private static CandidatoConciliacao Candidato(Guid conta, string? tipoConta, decimal valorEfetivo,
        int horas = 0, string moeda = "BRL")
        => new(Guid.NewGuid(), conta, tipoConta, Dia.AddHours(horas), valorEfetivo, moeda);
}
