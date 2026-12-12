using System.Text.Json.Serialization;
using System.Globalization;
using Finance.Api.Serialization;
using Finance.Infrastructure.Contracts;
using Microsoft.AspNetCore.WebUtilities;

namespace Finance.Api.Contracts;

internal sealed record AccountVerificationResponse(string Id, [property: JsonPropertyName("correspondeBusca")] bool MatchesSearch);
internal sealed record AccountListResponse([property: JsonPropertyName("busca")] string Search, [property: JsonPropertyName("pagina")] int Page, [property: JsonPropertyName("contas")] IReadOnlyList<AccountResponse> Accounts,
    [property: JsonPropertyName("proximaPagina")] string? NextPage, [property: JsonPropertyName("verificacao")] AccountVerificationResponse? Verification)
{
    public static AccountListResponse From(StoredAccountPage page)
    {
        string? next = null;
        if (page.HasNext)
        {
            if (page.Page >= AccountQuery.MaxPage) throw AccountListQueryReader.Invalid();
            var query = new Dictionary<string,string?> {
                ["busca"] = page.Search,
                ["pagina"] = (page.Page + 1).ToString(CultureInfo.InvariantCulture)
            };
            if (page.Verification is not null) query["verificarId"] = page.Verification.Id.ToString("D");
            next = QueryHelpers.AddQueryString("/api/contas", query);
        }
        return new(page.Search, page.Page,
            page.Accounts.Select(x => AccountResponse.From(x.Id, x.Account)).ToArray(), next,
            page.Verification is { } v ? new(v.Id.ToString("D"), v.MatchesSearch) : null);
    }
}
