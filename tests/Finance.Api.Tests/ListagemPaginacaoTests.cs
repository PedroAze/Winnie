using System.Data.Common;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Finance.Api.Tests;
public class ListagemPaginacaoTests
{
    [Fact]
    public async Task PaginasOrdenadasEstaveisSemPerdaEComFiltroCodificado()
    {
        using var banco = new SqlServerFixture();
        using (var db=banco.Context())
        {
            for (var i=0;i<25;i++) db.Contas.Add(new ContaRegistro {
                Id=Guid.NewGuid(), Titular=(i%3==0?"Ána":i%3==1?"ana":"ANA")+" %", InicioAcompanhamento=DateTimeOffset.UtcNow });
            await db.SaveChangesAsync();
        }
        using var api = new ApiCenario(banco);
        var primeira=await ListagemTestSupport.Ler(api,"?busca="+Uri.EscapeDataString("ana %")+"&verificarId="+Guid.NewGuid());
        Assert.Equal(20,primeira.GetProperty("contas").GetArrayLength());
        var link=primeira.GetProperty("proximaPagina").GetString()!;
        Assert.StartsWith("/api/contas?",link);
        Assert.Contains("verificarId=",link);
        var segunda=await ListagemTestSupport.Ler(api,link["/api/contas".Length..]);
        Assert.Equal("ana %",segunda.GetProperty("busca").GetString());
        Assert.Equal(5,segunda.GetProperty("contas").GetArrayLength());
        var ids=primeira.GetProperty("contas").EnumerateArray().Concat(segunda.GetProperty("contas").EnumerateArray())
            .Select(c=>Guid.Parse(c.GetProperty("id").GetString()!)).ToArray();
        using var contexto=banco.Context();
        // SqlGuid reproduz o desempate do SQL, que difere de Guid.CompareTo.
        var esperados=(await contexto.Contas.Select(c=>c.Id).ToListAsync())
            .OrderBy(id=>new System.Data.SqlTypes.SqlGuid(id)).ToArray();
        Assert.Equal(esperados,ids);
        Assert.Equal(25,ids.Distinct().Count());
        var repetida=await ListagemTestSupport.Ler(api,"?busca=ana%20%25");
        Assert.Equal(primeira.GetProperty("contas").ToString(),repetida.GetProperty("contas").ToString());
        Assert.Empty((await ListagemTestSupport.Ler(api,"?pagina=3")).GetProperty("contas").EnumerateArray());
    }
    [Fact]
    public async Task ConsultaMaterializaSomenteVinteEUmSemCount()
    {
        using var banco=new SqlServerFixture();
        await ListagemTestSupport.Preparar(banco,40);
        var rastreador=new Rastreador();
        using var api=new ApiCenario(banco,s=>ApiCenario.Interceptar(s,banco,rastreador));
        Assert.Equal(20,(await ListagemTestSupport.Ler(api)).GetProperty("contas").GetArrayLength());
        Assert.Equal(21,rastreador.Materializados);
        Assert.Single(rastreador.Comandos);
        Assert.DoesNotContain("COUNT(",rastreador.Comandos[0],StringComparison.OrdinalIgnoreCase);
    }
    private sealed class Rastreador : DbCommandInterceptor, IMaterializationInterceptor
    {
        public int Materializados;
        public List<string> Comandos { get; }=[];
        public object InitializedInstance(MaterializationInterceptionData data,object entity)
        { if(entity is ContaRegistro) Materializados++; return entity; }
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData,InterceptionResult<DbDataReader> result,CancellationToken ct=default)
        { Comandos.Add(command.CommandText); return ValueTask.FromResult(result); }
    }
}
