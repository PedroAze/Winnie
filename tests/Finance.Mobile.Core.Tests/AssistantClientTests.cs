using System.Net;
using System.Net.Http.Json;
using Finance.Mobile.Core.Api;
namespace Finance.Mobile.Core.Tests;
public class AssistantClientTests
{
    private sealed class Store : ITokenStore { public Tokens? Value; public Tokens? Read()=>Value; public void Save(Tokens value)=>Value=value; public void Clear()=>Value=null; }
    private sealed class Handler(Func<HttpRequestMessage,Task<HttpResponseMessage>> action) : HttpMessageHandler
    { protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)=>action(request); }
    private static HttpResponseMessage Ok(object value)=>new(HttpStatusCode.OK){Content=JsonContent.Create(value)};
    [Fact] public async Task RenewsOnceAndRetriesWithTheNewBearer()
    {
        var session=new Session(new Store()); session.SignIn(new("velho","refresh")); int refresh=0;
        using var http=new HttpClient(new Handler(request=>
        {
            if(request.RequestUri!.AbsolutePath.EndsWith("refresh")){refresh++;return Task.FromResult(Ok(new{accessToken="novo",refreshToken="novo-refresh"}));}
            return Task.FromResult(request.Headers.Authorization?.Parameter=="novo"?Ok(new{name="A"}):new HttpResponseMessage(HttpStatusCode.Unauthorized));
        })){BaseAddress=new Uri("https://localhost/")};
        var api=new AssistantClient(http,session); var result=await api.Send(HttpMethod.Get,"profile");
        Assert.Equal("A",result.Data.GetProperty("name").GetString()); Assert.Equal(1,refresh); Assert.Equal("novo",session.Current!.AccessToken);
    }
    [Fact] public async Task InFlightResponseExposesNoDataAfterLogout()
    {
        var session=new Session(new Store());session.SignIn(new("A","RA"));
        var pending=new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var http=new HttpClient(new Handler(_=>pending.Task)){BaseAddress=new Uri("https://localhost/")};
        var api=new AssistantClient(http,session);var call=api.Send(HttpMethod.Get,"profile");
        await session.SignOut(_=>Task.CompletedTask);session.SignIn(new("B","RB"));
        pending.SetResult(Ok(new{name="A"}));
        var error=await Assert.ThrowsAsync<ApiFailure>(()=>call);Assert.Equal(HttpStatusCode.Unauthorized,error.Status);Assert.Equal("B",session.Current!.AccessToken);
    }
    [Fact] public async Task DeniedRefreshDoesNotRetryForever()
    {
        var session=new Session(new Store());session.SignIn(new("A","RA"));int count=0;
        using var http=new HttpClient(new Handler(_=>{count++;return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized));})){BaseAddress=new Uri("https://localhost/")};
        await Assert.ThrowsAsync<ApiFailure>(()=>new AssistantClient(http,session).Send(HttpMethod.Get,"profile"));Assert.Equal(2,count);
    }
}
