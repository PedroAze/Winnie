using Finance.Api.Serialization;
using Finance.Api.Contracts;
using Finance.Api.Errors;
using Finance.Infrastructure.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
namespace Finance.Api.Tests.Lab;
public class AccountListQueryReaderTests
{
    private static AccountQuery Read(params (string Key,string Value)[] pairs) =>
        AccountListQueryReader.Read(new QueryCollection(pairs.ToDictionary(p=>p.Key,p=>new StringValues(p.Value))));
    [Fact]
    public void DefaultsLeadingZerosAndLimits()
    {
        Assert.Equal(new AccountQuery(),Read());
        Assert.Equal(1,Read(("pagina","0001")).Page);
        Assert.Equal(AccountQuery.MaxPage,Read(("pagina","107374183")).Page);
        Assert.Equal(new string('a',4000),Read(("busca"," "+new string('a',4000)+" ")).Search);
        Assert.Throws<InvalidRequestException>(()=>Read(("busca",new string('a',4001))));
        Assert.Throws<InvalidRequestException>(()=>Read(("busca",new string('a',3999)+"😀")));
        Assert.Throws<InvalidRequestException>(()=>Read(("busca","a\0b")));
        Assert.Throws<InvalidRequestException>(()=>Read(("verificarId",Guid.NewGuid().ToString("N"))));
        Assert.Throws<InvalidRequestException>(()=>AccountListQueryReader.Read(new QueryCollection(
            new Dictionary<string,StringValues>{{"verificarId",new StringValues([Guid.NewGuid().ToString(),Guid.NewGuid().ToString()])}})));
    }
    [Fact]
    public void DoesNotProduceAContinuationOutOfRange()
    {
        var page=new StoredAccountPage("",AccountQuery.MaxPage,[],false,null);
        Assert.Null(AccountListResponse.From(page).NextPage);
        Assert.Throws<InvalidRequestException>(()=>AccountListResponse.From(page with {HasNext=true}));
    }
}
