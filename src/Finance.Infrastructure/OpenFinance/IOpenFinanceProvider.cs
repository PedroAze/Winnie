using System.Net;

namespace Finance.Infrastructure.OpenFinance;

/// <summary>
/// The Open Finance aggregator Winnie reads from (spec 022). The API and the services talk to
/// this port with Winnie's own types; each aggregator is one implementation (today, Pluggy).
/// </summary>
/// <remarks>
/// Every method throws <see cref="OpenFinanceProviderException"/> when the aggregator fails or
/// answers something unusable; network errors may also come as <see cref="HttpRequestException"/>.
/// </remarks>
public interface IOpenFinanceProvider
{
    /// <summary>How the connection listing labels connections made at this aggregator.</summary>
    string ConnectionOrigin { get; }

    /// <summary>A short-lived token for the aggregator's connection widget, bound to the person.</summary>
    Task<string> CreateConnectTokenAsync(Guid personId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProviderConnection>> ListConnectionsAsync(CancellationToken cancellationToken);

    Task<ProviderConnection> GetConnectionAsync(string connectionId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProviderAccount>> ListAccountsAsync(string connectionId, CancellationToken cancellationToken);

    /// <summary>One page of the account's transactions; a null cursor starts from the beginning.</summary>
    Task<ProviderTransactionPage> ListTransactionsAsync(string accountId, string? cursor, CancellationToken cancellationToken);
}

/// <summary>A connection (consent) at the aggregator.</summary>
/// <param name="OwnerId">
/// The person the aggregator says the connection belongs to, as text; null when it does not know.
/// <see cref="Assistant.OpenFinanceOwnership"/> decides whether that is the current person.
/// </param>
public sealed record ProviderConnection(
    string Id,
    string? Institution,
    string? Status,
    DateTimeOffset? UpdatedAt,
    string? OwnerId);

public sealed record ProviderAccount(
    string Id,
    string ConnectionId,
    string? Type,
    string? Subtype,
    string? Number,
    string? Name,
    string? MarketingName,
    decimal? Balance,
    string? Currency);

/// <param name="Amount">With the sign the aggregator sent; see the DEBIT/CREDIT rule of spec 019.</param>
public sealed record ProviderTransaction(
    string Id,
    string AccountId,
    DateTimeOffset Date,
    string? Description,
    decimal Amount,
    string? Currency,
    string? Status,
    string? Type);

/// <param name="NextCursor">Where the next page starts; null or blank on the last page.</param>
public sealed record ProviderTransactionPage(IReadOnlyList<ProviderTransaction> Items, string? NextCursor);

/// <summary>The aggregator failed or sent something Winnie cannot trust.</summary>
/// <param name="ProviderStatusCode">The aggregator's HTTP status, when there was one (for the logs).</param>
/// <param name="Operation">What was being done at the aggregator (for the logs).</param>
public sealed class OpenFinanceProviderException(
    string message,
    HttpStatusCode? providerStatusCode = null,
    string? operation = null,
    Exception? innerException = null)
    : Exception(message, innerException)
{
    public HttpStatusCode? ProviderStatusCode { get; } = providerStatusCode;
    public string? Operation { get; } = operation;
}
