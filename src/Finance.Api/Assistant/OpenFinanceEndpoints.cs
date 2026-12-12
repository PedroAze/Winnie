using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Pluggy;

namespace Finance.Api.Assistant;

/// <summary>
/// Open Finance (Pluggy) routes, split by subject into partial files: Connections, Sync,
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
        var group = app.MapGroup("/api/assistente/open-finance")
            .RequireAuthorization()
            .AddEndpointFilter<OpenFinanceOwnershipFilter>();

        MapConnections(group);
        MapSync(group);
        MapHistory(group);
        MapCategories(group);
        MapReconciliation(group);
    }

    private static IResult NotAuthenticated(HttpContext context)
        => AssistantProblems.Error(context, 401, "nao_autenticado", "Entre novamente para continuar.");

    private static IResult InvalidData(HttpContext context, string message)
        => AssistantProblems.Error(context, 422, "dados_invalidos", message);

    private static IResult NotFound(HttpContext context, string message)
        => AssistantProblems.Error(context, 404, "nao_encontrado", message);

    /// <summary>Logs the provider failure without personal data and returns 503 to the app.</summary>
    private static IResult PluggyUnavailable(
        HttpContext context, PluggyDependencyException exception,
        string action, object? resource, string messageForPerson)
    {
        LogPluggyFailure(context, exception, action, resource);
        return AssistantProblems.Error(context, 503, "pluggy_indisponivel", messageForPerson);
    }

    private static void LogPluggyFailure(
        HttpContext context, PluggyDependencyException exception, string action, object? resource)
    {
        context.RequestServices.GetRequiredService<ILoggerFactory>()
            .CreateLogger("Finance.Pluggy")
            .LogWarning(
                "Pluggy failed to {Action}. Resource: {Resource}; Operation: {Operation}; Provider status: {Status}; Correlation: {Correlation}",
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

// API contracts with the Android app: request bodies and the history query string (refactor PR 4b).
public sealed record RegistrarConexaoRequest(string ItemId, string? Instituicao = null, string? Estado = null);

public sealed record RevisarTransacaoRequest(
    string Revisao,
    string? Categoria = null,
    string? DescricaoPessoal = null,
    bool? RequerConciliacao = null);

public sealed record HistoricoTransacoesQuery(
    int Pagina = 1,
    DateOnly? DataInicial = null,
    DateOnly? DataFinal = null,
    Guid? InstituicaoId = null,
    Guid? ContaId = null,
    string? Sentido = null,
    string? Revisao = null,
    string? Categoria = null,
    string? Busca = null)
{
    public static bool IsValidDirection(string? direction) => string.IsNullOrWhiteSpace(direction)
        || direction is "entrada" or "saida";

    public static bool IsValidReview(string? review) => string.IsNullOrWhiteSpace(review) || ReviewStates.IsValid(review);
}
