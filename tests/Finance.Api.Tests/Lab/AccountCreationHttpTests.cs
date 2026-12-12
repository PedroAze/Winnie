using System.Net;

namespace Finance.Api.Tests.Lab;

public class AccountCreationHttpTests
{
    [Fact]
    [Trait("Cenario", "US1-AC01")]
    public async Task CreateTrimsTheHolderAndReturnsTheLocation()
    {
        using var api = new LabApiScenario();
        var id = await api.Create("  Ana  Cláudia  ");
        await api.Find(id, "0.00", "Ana  Cláudia");
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"holder\":null}")]
    [InlineData("{\"holder\":42}")]
    [InlineData("{\"holder\":\"\"}")]
    [InlineData("{\"holder\":\"   \"}")]
    [InlineData("{\"holder\":\"\\t\\r\\n\"}")]
    [Trait("Cenario", "US1-AC02")]
    public async Task CreateRejectsAnInvalidHolder(string json)
    {
        using var api = new LabApiScenario();
        var response = await api.Post("/api/accounts", json);
        await LabApiScenario.Error(response, HttpStatusCode.BadRequest, "invalid_holder");
        Assert.Null(response.Headers.Location);
    }

    [Fact]
    [Trait("Cenario", "US1-AC04")]
    public async Task CreatingNamesakesGivesDistinctIds()
    {
        using var api = new LabApiScenario();
        var first = await api.Create();
        var second = await api.Create();
        Assert.NotEqual(first, second);
        await api.Find(first, "0.00");
        await api.Find(second, "0.00");
    }
}
