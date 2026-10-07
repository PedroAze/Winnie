using Finance.Api.Serialization;
using Finance.Api.Contracts;
using Finance.Api.Errors;
using Finance.Infrastructure.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
namespace Finance.Api.Tests;
public class LeitorListagemContasTests
{
    private static ConsultaContas Ler(params (string Key,string Value)[] pairs) =>
        LeitorListagemContas.Ler(new QueryCollection(pairs.ToDictionary(p=>p.Key,p=>new StringValues(p.Value))));
    [Fact]
    public void DefaultsZerosIniciaisELimites()
    {
        Assert.Equal(new ConsultaContas(),Ler());
        Assert.Equal(1,Ler(("pagina","0001")).Pagina);
        Assert.Equal(ConsultaContas.PaginaMaxima,Ler(("pagina","107374183")).Pagina);
        Assert.Equal(new string('a',4000),Ler(("busca"," "+new string('a',4000)+" ")).Busca);
        Assert.Throws<RequisicaoInvalidaException>(()=>Ler(("busca",new string('a',4001))));
        Assert.Throws<RequisicaoInvalidaException>(()=>Ler(("busca",new string('a',3999)+"😀")));
        Assert.Throws<RequisicaoInvalidaException>(()=>Ler(("busca","a\0b")));
        Assert.Throws<RequisicaoInvalidaException>(()=>Ler(("verificarId",Guid.NewGuid().ToString("N"))));
        Assert.Throws<RequisicaoInvalidaException>(()=>LeitorListagemContas.Ler(new QueryCollection(
            new Dictionary<string,StringValues>{{"verificarId",new StringValues([Guid.NewGuid().ToString(),Guid.NewGuid().ToString()])}})));
    }
    [Fact]
    public void NaoProduzContinuacaoForaDaFaixa()
    {
        var pagina=new PaginaContasArmazenada("",ConsultaContas.PaginaMaxima,[],false,null);
        Assert.Null(ListagemContasResponse.De(pagina).ProximaPagina);
        Assert.Throws<RequisicaoInvalidaException>(()=>ListagemContasResponse.De(pagina with {TemProxima=true}));
    }
}
