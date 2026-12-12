using System.Globalization;
using Finance.Api.Serialization;
using Finance.Infrastructure.Contracts;
using Microsoft.AspNetCore.WebUtilities;

namespace Finance.Api.Contracts;

internal sealed record AccountVerificationResponse(string Id, bool MatchesSearch);
internal sealed record AccountListResponse(string Search, int Page, IReadOnlyList<AccountResponse> Accounts,
    string? NextPage, AccountVerificationResponse? Verification)
{
    public static AccountListResponse From(StoredAccountPage page)
    {
        string? next = null;
        if (page.HasNext)
        {
            if (page.Page >= AccountQuery.MaxPage) throw AccountListQueryReader.Invalid();
            var query = new Dictionary<string,string?> {
                ["search"] = page.Search,
                ["page"] = (page.Page + 1).ToString(CultureInfo.InvariantCulture)
            };
            if (page.Verification is not null) query["verifyId"] = page.Verification.Id.ToString("D");
            next = QueryHelpers.AddQueryString("/api/accounts", query);
        }
        return new(page.Search, page.Page,
            page.Accounts.Select(x => AccountResponse.From(x.Id, x.Account)).ToArray(), next,
            page.Verification is { } v ? new(v.Id.ToString("D"), v.MatchesSearch) : null);
    }
}
