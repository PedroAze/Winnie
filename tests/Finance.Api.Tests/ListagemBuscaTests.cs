using System.Text.Json;
namespace Finance.Api.Tests;
public class ListagemBuscaTests
{
    [Fact]
    public async Task BuscaLiteralSemDiferenciarCaixaOuAcento()
    {
        using var api = new ApiCenario();
        string[] nomes = ["Ana", "Mariana", "João", "Ana  Maria", "Taxa %", "Nome_", "Nome[", @"Nome\", "x' OR 1=1--"];
        foreach (var nome in nomes) await api.Criar(nome);
        foreach (var (termo, esperados) in new (string,string[])[] {
            (" ana ", ["Ana","Ana  Maria","Mariana"]), ("JOAO",["João"]),
            ("Ana  M",["Ana  Maria"]), ("Ana M",[]), ("%",["Taxa %"]),
            ("_",["Nome_"]), ("[",["Nome["]), (@"\",[@"Nome\"]),
            ("' OR 1=1--",["x' OR 1=1--"]), ("inexistente",[]) })
        {
            var pagina = await ListagemTestSupport.Ler(api, "?busca=" + Uri.EscapeDataString(termo));
            Assert.Equal(termo.Trim(), pagina.GetProperty("busca").GetString());
            Assert.Equal(esperados.Order(), pagina.GetProperty("contas").EnumerateArray()
                .Select(c => c.GetProperty("titular").GetString()!).Order());
        }
        Assert.Equal(nomes.Length, (await ListagemTestSupport.Ler(api,"?busca=%20")).GetProperty("contas").GetArrayLength());
    }
    [Fact]
    public async Task TermoLongoEVerificacaoIndependenteDaPagina()
    {
        using var api = new ApiCenario();
        var nome = new string('ç', 5001);
        var id = await api.Criar(nome);
        var result = await ListagemTestSupport.Ler(api,"?busca="+Uri.EscapeDataString(nome[..4000]));
        Assert.Equal(nome, result.GetProperty("contas")[0].GetProperty("titular").GetString());
        for (var i=0;i<21;i++) await api.Criar("Ana");
        var ultima = await api.Criar("Zana");
        foreach (var (termo, verifica, esperado) in new[] {
            ("ana",ultima,true), ("Joao",ultima,false), ("ana",Guid.NewGuid().ToString(),false) })
        {
            var pagina=await ListagemTestSupport.Ler(api,"?busca="+termo+"&verificarId="+verifica);
            Assert.Equal(esperado,pagina.GetProperty("verificacao").GetProperty("correspondeBusca").GetBoolean());
            Assert.DoesNotContain(pagina.GetProperty("contas").EnumerateArray(),c=>c.GetProperty("id").GetString()==ultima);
        }
    }
}
