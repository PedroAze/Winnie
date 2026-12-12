namespace Finance.Domain.Assistant;

/// <summary>Trims free text coming from outside and enforces the column's maximum length.</summary>
internal static class DomainText
{
    /// <summary>Trimmed text, or null when it is missing or blank.</summary>
    public static string? Optional(string? text, int maxLength)
    {
        var trimmed = text?.Trim();
        if (string.IsNullOrEmpty(trimmed)) return null;
        if (trimmed.Length > maxLength)
            throw new ArgumentException($"The value must have at most {maxLength} characters.");
        return trimmed;
    }

    public static string Required(string? text, int maxLength, string parameterName)
        => Optional(text, maxLength) ?? throw new ArgumentException("A value is required.", parameterName);
}
