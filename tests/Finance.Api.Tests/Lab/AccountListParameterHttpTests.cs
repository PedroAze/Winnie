using System.Net;
namespace Finance.Api.Tests.Lab;
public class AccountListParameterHttpTests
{
    [Theory]
    [InlineData("page=")] [InlineData("page=0")] [InlineData("page=-1")]
    [InlineData("page=1.5")] [InlineData("page=%2B1")] [InlineData("page=107374184")]
    [InlineData("page=9999999999999")] [InlineData("page=1&page=2")]
    [InlineData("search=A&search=B")] [InlineData("extra=1")] [InlineData("Page=1")]
    [InlineData("verifyId=")] [InlineData("verifyId=00000000-0000-0000-0000-000000000000")]
    [InlineData("search=%00")] [InlineData("page=%D9%A1")]
    public async Task InvalidQueryReturns400BeforeConnecting(string query)
    {
        using var api=new LabApiScenario(connection:"Server=127.0.0.1,1;Database=Indisponivel;User Id=invalid;Password=secret;Connect Timeout=1;Encrypt=False");
        await LabApiScenario.Error(await api.Client.GetAsync("/api/accounts?"+query),HttpStatusCode.BadRequest,"invalid_listing_parameter");
    }
}
