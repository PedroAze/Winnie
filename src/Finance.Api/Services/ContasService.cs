using Finance.Api.Contracts;
using Finance.Api.Serialization;
using Finance.Infrastructure.Services;
namespace Finance.Api.Services;

internal sealed class ContasService(ContasSqlServer contas)
{
    public async Task<ContaResponse> CriarAsync(string titular, CancellationToken cancellationToken)
    {
        var result = await contas.CriarAsync(titular, cancellationToken);
        return ContaResponse.De(result.Id, result.Conta);
    }
    public async Task<ContaResponse?> ConsultarAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await contas.ConsultarAsync(id, cancellationToken);
        return result is null ? null : ContaResponse.De(result.Id, result.Conta);
    }
    public async Task<ContaResponse?> MovimentarAsync(Guid id, string valor, bool saque,
        CancellationToken cancellationToken)
    {
        var result = await contas.MovimentarAsync(id,
            saque ? Finance.Domain.Entities.TipoMovimentacao.Saque : Finance.Domain.Entities.TipoMovimentacao.Deposito,
            () => ValorMonetarioTexto.ConverterExatamente(valor), cancellationToken);
        return result is null ? null : ContaResponse.De(result.Id, result.Conta);
    }
}
