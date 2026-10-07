using Finance.Api.Contracts;
using Finance.Domain.Exceptions;
using Finance.Api.Errors;
using Finance.Api.Serialization;
using Finance.Api.Services;

namespace Finance.Api.Endpoints;

internal static class ContasEndpoints
{
    public static void MapearContas(this WebApplication app)
    {
        app.MapPost("/api/contas", (HttpRequest request, ContasService contas) => Executar(async () =>
        {
            var titular = await LeitorRequisicao.LerCampo(request, "titular");
            try
            {
                var conta = await contas.CriarAsync(titular, request.HttpContext.RequestAborted);
                return Results.Created("/api/contas/" + conta.Id, conta);
            }
            catch (ArgumentException erro) when (erro.ParamName == "titular")
            {
                return ProblemasHttp.TitularInvalido();
            }
        }));

        app.MapGet("/api/contas/{id}", (string id, HttpContext context, ContasService contas) => Executar(async () =>
        {
            var conta = await contas.ConsultarAsync(LeitorRequisicao.LerId(id), context.RequestAborted);
            return conta is null ? ProblemasHttp.NaoEncontrada() : Results.Ok(conta);
        }));

        app.MapPost("/api/contas/{id}/depositos", (string id, HttpRequest request, ContasService contas) =>
            Executar(async () =>
            {
                var texto = await LeitorRequisicao.LerCampo(request, "valor");
                ValorMonetarioTexto.ValidarFormato(texto);
                var guid = LeitorRequisicao.LerId(id);
                return await ExecutarMovimento(() => contas.MovimentarAsync(guid, texto, false, request.HttpContext.RequestAborted));
            }));
        app.MapPost("/api/contas/{id}/saques", (string id, HttpRequest request, ContasService contas) =>
            Executar(async () =>
            {
                var texto = await LeitorRequisicao.LerCampo(request, "valor");
                ValorMonetarioTexto.ValidarFormato(texto);
                var guid = LeitorRequisicao.LerId(id);
                return await ExecutarMovimento(() => contas.MovimentarAsync(guid, texto, true, request.HttpContext.RequestAborted));
            }));
    }

    private static async Task<IResult> ExecutarMovimento(Func<Task<ContaResponse?>> movimento)
    {
        try
        {
            var conta = await movimento();
            return conta is null ? ProblemasHttp.NaoEncontrada() : Results.Ok(conta);
        }
        catch (SaldoInsuficienteException)
        {
            return ProblemasHttp.Criar(409, "saldo_insuficiente", "Saldo insuficiente",
                "O saldo disponível é insuficiente para realizar o saque.");
        }
        catch (ArgumentOutOfRangeException)
        {
            return ProblemasHttp.Criar(400, "valor_invalido", "Valor inválido",
                "O valor deve ser positivo e equivalente a centavos inteiros.");
        }
        catch (PrecisaoMonetariaException)
        {
            return ProblemasHttp.Criar(422, "precisao_insuficiente", "Precisão insuficiente",
                "O resultado da operação não pode ser representado exatamente.");
        }
        catch (OverflowException)
        {
            return ProblemasHttp.Criar(422, "capacidade_excedida", "Capacidade excedida",
                "O resultado da operação excederia a capacidade numérica.");
        }
    }

    private static async Task<IResult> Executar(Func<Task<IResult>> operacao)
    {
        try { return await operacao(); }
        catch (RequisicaoInvalidaException erro) { return erro.Resultado(); }
    }
}
