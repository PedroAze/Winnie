using System.Text.Json;
namespace Finance.Api.Tests.Lab;
public class AccountListSearchTests
{
    [Fact]
    public async Task SearchIsLiteralAndIgnoresCaseAndAccents()
    {
        using var api = new LabApiScenario();
        string[] names = ["Ana", "Mariana", "João", "Ana  Maria", "Taxa %", "Nome_", "Nome[", @"Nome\", "x' OR 1=1--"];
        foreach (var name in names) await api.Create(name);
        foreach (var (term, expectedValues) in new (string,string[])[] {
            (" ana ", ["Ana","Ana  Maria","Mariana"]), ("JOAO",["João"]),
            ("Ana  M",["Ana  Maria"]), ("Ana M",[]), ("%",["Taxa %"]),
            ("_",["Nome_"]), ("[",["Nome["]), (@"\",[@"Nome\"]),
            ("' OR 1=1--",["x' OR 1=1--"]), ("inexistente",[]) })
        {
            var page = await AccountListTestSupport.Read(api, "?busca=" + Uri.EscapeDataString(term));
            Assert.Equal(term.Trim(), page.GetProperty("busca").GetString());
            Assert.Equal(expectedValues.Order(), page.GetProperty("contas").EnumerateArray()
                .Select(c => c.GetProperty("titular").GetString()!).Order());
        }
        Assert.Equal(names.Length, (await AccountListTestSupport.Read(api,"?busca=%20")).GetProperty("contas").GetArrayLength());
    }
    [Fact]
    public async Task LongTermAndVerificationIndependentOfThePage()
    {
        using var api = new LabApiScenario();
        var name = new string('ç', 5001);
        var id = await api.Create(name);
        var result = await AccountListTestSupport.Read(api,"?busca="+Uri.EscapeDataString(name[..4000]));
        Assert.Equal(name, result.GetProperty("contas")[0].GetProperty("titular").GetString());
        for (var i=0;i<21;i++) await api.Create("Ana");
        var last = await api.Create("Zana");
        foreach (var (term, check, expected) in new[] {
            ("ana",last,true), ("Joao",last,false), ("ana",Guid.NewGuid().ToString(),false) })
        {
            var page=await AccountListTestSupport.Read(api,"?busca="+term+"&verificarId="+check);
            Assert.Equal(expected,page.GetProperty("verificacao").GetProperty("correspondeBusca").GetBoolean());
            Assert.DoesNotContain(page.GetProperty("contas").EnumerateArray(),c=>c.GetProperty("id").GetString()==last);
        }
    }
}
