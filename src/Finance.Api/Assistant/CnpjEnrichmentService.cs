using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

/// <summary>Public data of the CNPJ found in a description, cached in the database.</summary>
public sealed class CnpjEnrichmentService(AssistantDbContext db, ICnpjLookup lookup, TimeProvider clock)
{
    public async Task<CnpjCompany?> EnrichAsync(string description, CancellationToken ct)
    {
        var cnpj = Cnpj.ExtractValid(description);
        if (cnpj is null) return null;
        var cached = await db.CnpjCompanies.FindAsync([cnpj], ct);
        if (cached is not null) return cached;

        var found = await lookup.FindAsync(cnpj, ct);
        if (found is null) return null;
        var company = new CnpjCompany(cnpj, found.TradeName, found.LegalName, found.Cnae, found.Activity, clock.GetUtcNow());
        db.CnpjCompanies.Add(company);
        await db.SaveChangesAsync(ct);
        return company;
    }
}
