using Microsoft.AspNetCore.DataProtection;

namespace Finance.Infrastructure.Assistant;

public sealed class NotificationTextProtector(IDataProtectionProvider provider)
{
    // The purpose string is part of the key derivation: changing it makes every text
    // already stored unreadable. It keeps the original Portuguese name on purpose.
    private const string Purpose = "Finance.Observacao.v1";

    public string Protect(Guid personId, Guid notificationId, string text)
        => ProtectorFor(personId, notificationId).Protect(text);

    public string Unprotect(Guid personId, Guid notificationId, string protectedText)
        => ProtectorFor(personId, notificationId).Unprotect(protectedText);

    private IDataProtector ProtectorFor(Guid personId, Guid notificationId)
        => provider.CreateProtector(Purpose, personId.ToString("N"), notificationId.ToString("N"));
}
