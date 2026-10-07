using System.Net;
using Microsoft.Extensions.DependencyInjection;
namespace Finance.Api.Tests;
public class ExtratoPaginacaoTests
{
    [Fact]
    public async Task PosicaoFicaEstavelMesmoComNovoMovimentoERelogioRetrocedendo()
    {
        var clock = new RelogioExtrato();
        using var api = new ApiCenario(services:s=>s.AddSingleton<TimeProvider>(clock));
        var id = await api.Criar();
        for (var i=0;i<25;i++) Assert.True((await api.Mover(id,"depositos","1")).IsSuccessStatusCode);
        var url=$"/api/contas/{id}/extrato";
        var primeira=await ExtratoHttpTests.Ler(api,url);
        var itens=primeira.GetProperty("movimentos").EnumerateArray().ToArray();
        Assert.Equal(20,itens.Length);
        Assert.Equal("25.00",primeira.GetProperty("saldoPosicao").GetString());
        Assert.Equal("6.00",itens.Last().GetProperty("saldoResultante").GetString());
        clock.Agora=clock.Agora.AddDays(-1);
        await api.Mover(id,"depositos","1");
        var next=primeira.GetProperty("proximaPagina").GetString()!;
        var segunda=await ExtratoHttpTests.Ler(api,next);
        var finais=segunda.GetProperty("movimentos").EnumerateArray().ToArray();
        Assert.Equal(5,finais.Length);
        Assert.Equal("25.00",segunda.GetProperty("saldoPosicao").GetString());
        Assert.Equal(primeira.GetProperty("posicaoId").GetString(),segunda.GetProperty("posicaoId").GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null,segunda.GetProperty("proximaPagina").ValueKind);
        Assert.Equal(25,itens.Concat(finais).Select(x=>x.GetProperty("id").GetString()).Distinct().Count());
        Assert.Equal(segunda.ToString(),(await ExtratoHttpTests.Ler(api,next)).ToString());
        var nova=await ExtratoHttpTests.Ler(api,url);
        Assert.Equal("26.00",nova.GetProperty("saldoPosicao").GetString());
        var first=nova.GetProperty("movimentos")[0];
        Assert.True(DateTimeOffset.Parse(first.GetProperty("ocorridaEm").GetString()!) < DateTimeOffset.Parse(itens[0].GetProperty("ocorridaEm").GetString()!));
        var outro=await api.Criar();
        await api.Mover(outro,"depositos","1");
        var outra=await ExtratoHttpTests.Ler(api,$"/api/contas/{outro}/extrato");
        var other=outra.GetProperty("posicaoId").GetString();
        foreach(var pair in new[] {
            (other,other), (Guid.NewGuid().ToString(),itens[0].GetProperty("id").GetString()),
            (finais.Last().GetProperty("id").GetString(),itens[0].GetProperty("id").GetString())
        })
            await ApiCenario.Erro(await api.Client.GetAsync(url+$"?posicao={pair.Item1}&antes={pair.Item2}"),HttpStatusCode.BadRequest,"continuacao_extrato_invalida");
    }
}
