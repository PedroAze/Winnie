using Microsoft.AspNetCore.DataProtection;
namespace Finance.Infrastructure.Assistente;

public sealed class ProtecaoObservacoes(IDataProtectionProvider provider)
{
    private IDataProtector Protetor(Guid pessoa, Guid observacao) => provider.CreateProtector("Finance.Observacao.v1", pessoa.ToString("N"), observacao.ToString("N"));
    public string Proteger(Guid pessoa, Guid observacao, string texto) => Protetor(pessoa, observacao).Protect(texto);
    public string Abrir(Guid pessoa, Guid observacao, string textoProtegido) => Protetor(pessoa, observacao).Unprotect(textoProtegido);
}
