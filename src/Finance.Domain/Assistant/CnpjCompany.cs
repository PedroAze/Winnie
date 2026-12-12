namespace Finance.Domain.Assistant;

/// <summary>Public company data looked up by CNPJ, used to name and categorize merchants.</summary>
public sealed class CnpjCompany
{
    public string Cnpj { get; private set; } = "";
    public string? TradeName { get; private set; }
    public string? LegalName { get; private set; }
    /// <summary>CNAE: the official economic activity code.</summary>
    public int? Cnae { get; private set; }
    public string? Activity { get; private set; }
    public DateTimeOffset QueriedAt { get; private set; }

    private CnpjCompany() { }

    public CnpjCompany(string cnpj, string? tradeName, string? legalName, int? cnae, string? activity, DateTimeOffset queriedAt)
    {
        Cnpj = Assistant.Cnpj.ExtractValid(cnpj) ?? throw new ArgumentException("Invalid CNPJ.", nameof(cnpj));
        TradeName = tradeName;
        LegalName = legalName;
        Cnae = cnae;
        Activity = activity;
        QueriedAt = queriedAt;
    }
}
