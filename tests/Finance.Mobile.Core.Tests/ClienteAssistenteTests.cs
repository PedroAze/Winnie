using System.Net;
using System.Net.Http.Json;
using Finance.Mobile.Core.Api;
namespace Finance.Mobile.Core.Tests;
public class ClienteAssistenteTests
{
    private sealed class Store : ICredenciais { public Tokens? Value; public Tokens? Ler()=>Value; public void Salvar(Tokens value)=>Value=value; public void Limpar()=>Value=null; }
    private sealed class Handler(Func<HttpRequestMessage,Task<HttpResponseMessage>> action) : HttpMessageHandler
    { protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)=>action(request); }
    private static HttpResponseMessage Ok(object value)=>new(HttpStatusCode.OK){Content=JsonContent.Create(value)};
    [Fact] public async Task RenovaUmaVezERetentaComNovoBearer()
    {
        var session=new Sessao(new Store()); session.Entrar(new("velho","refresh")); int refresh=0;
        using var http=new HttpClient(new Handler(request=>
        {
            if(request.RequestUri!.AbsolutePath.EndsWith("refresh")){refresh++;return Task.FromResult(Ok(new{accessToken="novo",refreshToken="novo-refresh"}));}
            return Task.FromResult(request.Headers.Authorization?.Parameter=="novo"?Ok(new{name="A"}):new HttpResponseMessage(HttpStatusCode.Unauthorized));
        })){BaseAddress=new Uri("https://localhost/")};
        var api=new ClienteAssistente(http,session); var result=await api.Enviar(HttpMethod.Get,"profile");
        Assert.Equal("A",result.Dados.GetProperty("name").GetString()); Assert.Equal(1,refresh); Assert.Equal("novo",session.Atual!.AccessToken);
    }
    [Fact] public async Task RespostaEmVooNaoExpoeDadosAposLogout()
    {
        var session=new Sessao(new Store());session.Entrar(new("A","RA"));
        var pending=new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var http=new HttpClient(new Handler(_=>pending.Task)){BaseAddress=new Uri("https://localhost/")};
        var api=new ClienteAssistente(http,session);var call=api.Enviar(HttpMethod.Get,"profile");
        await session.Sair(_=>Task.CompletedTask);session.Entrar(new("B","RB"));
        pending.SetResult(Ok(new{name="A"}));
        var error=await Assert.ThrowsAsync<FalhaApi>(()=>call);Assert.Equal(HttpStatusCode.Unauthorized,error.Status);Assert.Equal("B",session.Atual!.AccessToken);
    }
    [Fact] public async Task RefreshNegadoNaoRepeteIndefinidamente()
    {
        var session=new Sessao(new Store());session.Entrar(new("A","RA"));int count=0;
        using var http=new HttpClient(new Handler(_=>{count++;return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized));})){BaseAddress=new Uri("https://localhost/")};
        await Assert.ThrowsAsync<FalhaApi>(()=>new ClienteAssistente(http,session).Enviar(HttpMethod.Get,"profile"));Assert.Equal(2,count);
    }
}
