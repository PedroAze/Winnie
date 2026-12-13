namespace Finance.Mobile.Core.Capture;

/// <summary>
/// Recognizes bank notifications that carry an access or verification code.
/// </summary>
/// <remarks>
/// Access codes are not financial records, and capturing one would send a secret to the API.
/// This is the only place that stops them, so a notification that matches is never stored.
/// </remarks>
public static class AccessCodeFilter
{
    public static bool IsAccessCode(string title, string text)
    {
        var normal = (title + " " + text).ToLowerInvariant();
        return normal.Contains("codigo de acesso") || normal.Contains("c?digo de acesso")
            || normal.Contains("codigo de verificacao") || normal.Contains("c?digo de verifica??o");
    }
}
