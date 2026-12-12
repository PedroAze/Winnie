using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

public sealed class EnriquecimentoCnpjService(AssistenteDbContext db, IConsultaCnpj consulta, TimeProvider relogio)
{
    public async Task<CnpjCompany?> ConsultarAsync(string descricao, CancellationToken ct)
    {
        var cnpj = Cnpj.ExtractValid(descricao);
        if (cnpj is null) return null;
        var cache = await db.CnpjCompanies.FindAsync([cnpj], ct);
        if (cache is not null) return cache;
        var resposta = await consulta.ConsultarAsync(cnpj, ct);
        if (resposta is null) return null;
        cache = new CnpjCompany(cnpj, resposta.NomeFantasia, resposta.RazaoSocial, resposta.Cnae, resposta.Atividade, relogio.GetUtcNow());
        db.CnpjCompanies.Add(cache);
        await db.SaveChangesAsync(ct);
        return cache;
    }
}
