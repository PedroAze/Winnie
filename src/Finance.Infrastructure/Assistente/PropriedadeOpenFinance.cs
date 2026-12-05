using Finance.Infrastructure.Pluggy;
using Microsoft.Extensions.Options;

namespace Finance.Infrastructure.Assistente;

public sealed class PropriedadeOpenFinance(IOptions<PluggyOptions> options, IPessoaAtual pessoa)
{
    public bool PertenceAPessoa(PluggyItem item)
    {
        if (pessoa.Id == Guid.Empty) return false;
        // Um vínculo explícito no provedor nunca pode ser substituído pelo fallback local.
        if (!string.IsNullOrWhiteSpace(item.ClientUserId))
            return Guid.TryParse(item.ClientUserId, out var owner) && owner == pessoa.Id;
        return options.Value.ProprietariosLegados.TryGetValue(item.Id, out var legado)
            && legado == pessoa.Id;
    }
}
