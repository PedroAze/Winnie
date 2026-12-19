using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.OpenFinance;

namespace Finance.Api.Assistant;

/// <summary>
/// Open Finance routes (the aggregator is behind IOpenFinanceProvider; today, Pluggy), split by subject into partial files: Connections, Sync,
/// History, Categories and Reconciliation.
/// </summary>
/// <remarks>
/// Isolation between people comes from the global filter of <see cref="AssistantDbContext"/>;
/// ownership of the connection at the provider is re-checked by <see cref="OpenFinanceOwnershipFilter"/>.
/// </remarks>
public static partial class OpenFinanceEndpoints
{
    // Pluggy account types.
    private const string BankAccountType = "BANK";
    private const string CreditCardAccountType = "CREDIT";

    public static void MapOpenFinance(this WebApplication app)
    {
        var group = app.MapGroup("/api/assistant/open-finance")
            .RequireAuthorization()
            .AddEndpointFilter<OpenFinanceOwnershipFilter>();

        MapConnections(group);
        MapSync(group);
        MapHistory(group);
        MapCategories(group);
        MapReconciliation(group);
    }

    private static IResult NotAuthenticated(HttpContext context)
        => AssistantProblems.Error(context, 401, "not_authenticated", "Entre novamente para continuar.");

    private static IResult InvalidData(HttpContext context, string message)
        => AssistantProblems.Error(context, 422, "invalid_data", message);

    private static IResult NotFound(HttpContext context, string message)
        => AssistantProblems.Error(context, 404, "not_found", message);

    /// <summary>
    /// The error code the app receives when the aggregator fails. It keeps the old name: it is part
    /// of the API contract, and the app's messages do not depend on which aggregator is behind it.
    /// </summary>
    internal const string ProviderUnavailableCode = "pluggy_unavailable";

    /// <summary>Logs the provider failure without personal data and returns 503 to the app.</summary>
    private static IResult ProviderUnavailable(
        HttpContext context, OpenFinanceProviderException exception,
        string action, object? resource, string messageForPerson)
    {
        LogProviderFailure(context, exception, action, resource);
        return AssistantProblems.Error(context, 503, ProviderUnavailableCode, messageForPerson);
    }

    private static void LogProviderFailure(
        HttpContext context, OpenFinanceProviderException exception, string action, object? resource)
    {
        context.RequestServices.GetRequiredService<ILoggerFactory>()
            .CreateLogger("Finance.OpenFinance")
            .LogWarning(
                "The Open Finance provider failed to {Action}. Resource: {Resource}; Operation: {Operation}; Provider status: {Status}; Correlation: {Correlation}",
                action,
                resource ?? "-",
                exception.Operation ?? action,
                exception.ProviderStatusCode?.ToString() ?? "unknown",
                context.TraceIdentifier);
    }

    /// <summary>
    /// Pluggy sometimes returns its own name (or a generic one) as the institution; in that
    /// case the account name, which usually identifies the bank, is better.
    /// </summary>
    private static bool IsProviderPlaceholderName(string? name) =>
        string.IsNullOrWhiteSpace(name)
        || name.Contains("pluggy", StringComparison.OrdinalIgnoreCase)
        || name.Equals("Instituição bancária", StringComparison.OrdinalIgnoreCase);

    private static string? MaskAccountNumber(string? number)
    {
        if (string.IsNullOrWhiteSpace(number)) return null;
        var trimmed = number.Trim();
        return trimmed.Length <= 4 ? "••••" : "•••• " + trimmed[^4..];
    }
}

// API contracts with the Android app. Property names are the JSON fields and query keys.
public sealed record ConnectionRegistrationRequest(string ItemId, string? Institution = null, string? Status = null);

public sealed record TransactionReviewRequest(
    string Review,
    string? Category = null,
    string? PersonalDescription = null,
    bool? NeedsReconciliation = null);

public sealed record TransactionHistoryQuery(
    int Page = 1,
    DateOnly? StartDate = null,
    DateOnly? EndDate = null,
    Guid? InstitutionId = null,
    Guid? AccountId = null,
    string? Direction = null,
    string? Review = null,
    string? Category = null,
    string? Search = null)
{
    public const string Inflow = "inflow";
    public const string Outflow = "outflow";
    public const string Neutral = "neutral";

    public static bool IsValidDirection(string? direction) => string.IsNullOrWhiteSpace(direction)
        || direction is Inflow or Outflow;

    public static bool IsValidReview(string? review) => string.IsNullOrWhiteSpace(review) || ReviewStates.IsValid(review);
}
