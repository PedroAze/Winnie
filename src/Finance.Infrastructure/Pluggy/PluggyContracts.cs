using System.Text.Json.Serialization;

namespace Finance.Infrastructure.Pluggy;

public sealed record PluggyAuthenticationResponse(
    [property: JsonPropertyName("apiKey")] string ApiKey);

public sealed record PluggyConnectTokenResponse(
    [property: JsonPropertyName("accessToken")] string AccessToken);

public sealed record PluggyItemsResponse(
    [property: JsonPropertyName("total")] int Total,
    [property: JsonPropertyName("results")] IReadOnlyList<PluggyItem> Results);

public sealed record PluggyItem(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("connector")] PluggyConnector? Connector,
    [property: JsonPropertyName("status")] string? Status,
    [property: JsonPropertyName("lastUpdatedAt")] DateTimeOffset? LastUpdatedAt,
    [property: JsonPropertyName("clientUserId")] string? ClientUserId = null);

public sealed record PluggyConnector(
    [property: JsonPropertyName("name")] string? Name);

public sealed record PluggyAccountsResponse(
    [property: JsonPropertyName("total")] int Total,
    [property: JsonPropertyName("results")] IReadOnlyList<PluggyAccount> Results);

public sealed record PluggyAccount(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("type")] string? Type,
    [property: JsonPropertyName("subtype")] string? Subtype,
    [property: JsonPropertyName("number")] string? Number,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("marketingName")] string? MarketingName,
    [property: JsonPropertyName("balance")] decimal? Balance,
    [property: JsonPropertyName("itemId")] string ItemId,
    [property: JsonPropertyName("currencyCode")] string? CurrencyCode);

public sealed record PluggyTransactionsResponse(
    [property: JsonPropertyName("total")] int Total,
    [property: JsonPropertyName("results")] IReadOnlyList<PluggyTransaction> Results,
    [property: JsonPropertyName("nextCursor")] string? NextCursor);

public sealed record PluggyTransaction(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("accountId")] string AccountId,
    [property: JsonPropertyName("date")] DateTimeOffset Date,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("currencyCode")] string? CurrencyCode,
    [property: JsonPropertyName("status")] string? Status,
    [property: JsonPropertyName("type")] string? Type);
