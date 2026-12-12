using Microsoft.Extensions.Configuration;

namespace Finance.Infrastructure.Pluggy;

public sealed class PluggyOptions
{
    public const string SectionName = "Pluggy";
    public string ApiKey { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    public string BaseUrl { get; set; } = "https://api.pluggy.ai/";

    // Items created outside Winnie have no clientUserId; only the administrator can assign
    // their owner. The configuration key stays as documented in the user secrets.
    [ConfigurationKeyName("ProprietariosLegados")]
    public Dictionary<string, Guid> LegacyItemOwners { get; set; } = new(StringComparer.Ordinal);
}
