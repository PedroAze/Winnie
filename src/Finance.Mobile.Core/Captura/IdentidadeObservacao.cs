namespace Finance.Mobile.Core.Captura;
public sealed record Ocorrencia(Guid EventoId, long PostTime, string Hash, DateTimeOffset PrimeiroRecebimento, bool Removida, Guid? Relacionado);
public static class IdentidadeObservacao
{
    public static Ocorrencia Receber(Ocorrencia? anterior, long postTime, string hash, DateTimeOffset agora) 
    {
        if (anterior is { Removida: false } && anterior.PostTime == postTime && anterior.Hash == hash) return anterior;
        return new(Guid.NewGuid(), postTime, hash, agora, false, anterior is { Removida: false } ? anterior.EventoId : null);
    }
}
