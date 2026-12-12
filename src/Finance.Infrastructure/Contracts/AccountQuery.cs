namespace Finance.Infrastructure.Contracts;
public sealed record AccountQuery(string Search = "", int Page = 1, Guid? VerifyId = null)
{
    public const int PageSize = 20;
    public const int MaxPage = 107374183;
}
