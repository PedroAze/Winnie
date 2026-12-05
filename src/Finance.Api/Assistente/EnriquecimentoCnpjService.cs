using Finance.Domain.Assistente;
using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

public sealed class EnriquecimentoCnpjService(AssistenteDbContext db, IConsultaCnpj consulta, TimeProvider relogio)
{
    public async Task<Finance.Domain.Assistente.EstabelecimentoCnpj?> ConsultarAsync(string descricao, CancellationToken ct)
    {
        var cnpj = Cnpj.ExtrairValido(descricao);
        if (cnpj is null) return null;
        var cache = await db.EstabelecimentosCnpj.FindAsync([cnpj], ct);
        if (cache is not null) return cache;
        var resposta = await consulta.ConsultarAsync(cnpj, ct);
        if (resposta is null) return null;
        cache = new Finance.Domain.Assistente.EstabelecimentoCnpj(cnpj, resposta.NomeFantasia, resposta.RazaoSocial, resposta.Cnae, resposta.Atividade, relogio.GetUtcNow());
        db.EstabelecimentosCnpj.Add(cache);
        await db.SaveChangesAsync(ct);
        return cache;
    }
}
