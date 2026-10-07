using System.Net;
using System.Text.Json;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Finance.Api.Tests;
internal static class ListagemTestSupport
{
    public static async Task<JsonElement> Ler(ApiCenario api, string query = "")
    {
        var r=await api.Client.GetAsync("/api/contas"+query);
        Assert.Equal(HttpStatusCode.OK,r.StatusCode);
        Assert.True(r.Headers.CacheControl?.NoStore);
        using var doc=JsonDocument.Parse(await r.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }
    public static async Task Preparar(SqlServerFixture banco, int count)
    {
        using var db=banco.Context();
        for(int i=0;i<count;i++) db.Contas.Add(new ContaRegistro {
            Id=Guid.NewGuid(), Titular=$"Conta {i:D3}", InicioAcompanhamento=DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync();
    }
    public static async Task<string> Foto(SqlServerFixture banco)
    {
        using var db=banco.Context();
        return JsonSerializer.Serialize(new {
            Contas=await db.Contas.AsNoTracking().OrderBy(x=>x.Id).ToListAsync(),
            Movimentos=await db.Movimentacoes.AsNoTracking().OrderBy(x=>x.Id).ToListAsync()
        });
    }
}
