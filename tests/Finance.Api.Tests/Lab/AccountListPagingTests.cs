using System.Data.Common;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Finance.Api.Tests.Lab;
public class AccountListPagingTests
{
    [Fact]
    public async Task PagesAreStablyOrderedLosslessAndWithAnEncodedFilter()
    {
        using var fixture = new SqlServerFixture();
        using (var db=fixture.Context())
        {
            for (var i=0;i<25;i++) db.Accounts.Add(new AccountRecord {
                Id=Guid.NewGuid(), Holder=(i%3==0?"Ána":i%3==1?"ana":"ANA")+" %", TrackingStartedAt=DateTimeOffset.UtcNow });
            await db.SaveChangesAsync();
        }
        using var api = new LabApiScenario(fixture);
        var first=await AccountListTestSupport.Read(api,"?busca="+Uri.EscapeDataString("ana %")+"&verificarId="+Guid.NewGuid());
        Assert.Equal(20,first.GetProperty("contas").GetArrayLength());
        var link=first.GetProperty("proximaPagina").GetString()!;
        Assert.StartsWith("/api/contas?",link);
        Assert.Contains("verificarId=",link);
        var second=await AccountListTestSupport.Read(api,link["/api/contas".Length..]);
        Assert.Equal("ana %",second.GetProperty("busca").GetString());
        Assert.Equal(5,second.GetProperty("contas").GetArrayLength());
        var ids=first.GetProperty("contas").EnumerateArray().Concat(second.GetProperty("contas").EnumerateArray())
            .Select(c=>Guid.Parse(c.GetProperty("id").GetString()!)).ToArray();
        using var context=fixture.Context();
        // SqlGuid reproduces SQL Server's tie-break, which differs from Guid.CompareTo.
        var expectedValues=(await context.Accounts.Select(c=>c.Id).ToListAsync())
            .OrderBy(id=>new System.Data.SqlTypes.SqlGuid(id)).ToArray();
        Assert.Equal(expectedValues,ids);
        Assert.Equal(25,ids.Distinct().Count());
        var repeated=await AccountListTestSupport.Read(api,"?busca=ana%20%25");
        Assert.Equal(first.GetProperty("contas").ToString(),repeated.GetProperty("contas").ToString());
        Assert.Empty((await AccountListTestSupport.Read(api,"?pagina=3")).GetProperty("contas").EnumerateArray());
    }
    [Fact]
    public async Task QueryMaterializesOnly21RowsWithoutCount()
    {
        using var fixture=new SqlServerFixture();
        await AccountListTestSupport.Prepare(fixture,40);
        var tracker=new Tracker();
        using var api=new LabApiScenario(fixture,s=>LabApiScenario.Intercept(s,fixture,tracker));
        Assert.Equal(20,(await AccountListTestSupport.Read(api)).GetProperty("contas").GetArrayLength());
        Assert.Equal(21,tracker.Materialized);
        Assert.Single(tracker.Commands);
        Assert.DoesNotContain("COUNT(",tracker.Commands[0],StringComparison.OrdinalIgnoreCase);
    }
    private sealed class Tracker : DbCommandInterceptor, IMaterializationInterceptor
    {
        public int Materialized;
        public List<string> Commands { get; }=[];
        public object InitializedInstance(MaterializationInterceptionData data,object entity)
        { if(entity is AccountRecord) Materialized++; return entity; }
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData,InterceptionResult<DbDataReader> result,CancellationToken ct=default)
        { Commands.Add(command.CommandText); return ValueTask.FromResult(result); }
    }
}
