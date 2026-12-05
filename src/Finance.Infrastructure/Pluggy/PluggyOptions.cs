namespace Finance.Infrastructure.Pluggy;

public sealed class PluggyOptions
{
    public const string SectionName = "Pluggy";
    public string ApiKey { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    public string BaseUrl { get; set; } = "https://api.pluggy.ai/";
    // Somente o administrador pode vincular itens legados sem clientUserId.
    public Dictionary<string, Guid> ProprietariosLegados { get; set; } = new(StringComparer.Ordinal);
}
