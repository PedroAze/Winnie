using System.Net;
namespace Finance.Api.Tests.Lab;
public class AccountListParameterHttpTests
{
    [Theory]
    [InlineData("pagina=")] [InlineData("pagina=0")] [InlineData("pagina=-1")]
    [InlineData("pagina=1.5")] [InlineData("pagina=%2B1")] [InlineData("pagina=107374184")]
    [InlineData("pagina=9999999999999")] [InlineData("pagina=1&pagina=2")]
    [InlineData("busca=A&busca=B")] [InlineData("extra=1")] [InlineData("Pagina=1")]
    [InlineData("verificarId=")] [InlineData("verificarId=00000000-0000-0000-0000-000000000000")]
    [InlineData("busca=%00")] [InlineData("pagina=%D9%A1")]
    public async Task InvalidQueryReturns400BeforeConnecting(string query)
    {
        using var api=new LabApiScenario(connection:"Server=127.0.0.1,1;Database=Indisponivel;User Id=invalid;Password=secret;Connect Timeout=1;Encrypt=False");
        await LabApiScenario.Error(await api.Client.GetAsync("/api/contas?"+query),HttpStatusCode.BadRequest,"parametro_listagem_invalido");
    }
}
