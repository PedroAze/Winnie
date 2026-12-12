using Finance.Api.Contracts;
using Finance.Domain.Exceptions;
using Finance.Api.Errors;
using Finance.Api.Serialization;
using Finance.Api.Services;

namespace Finance.Api.Endpoints;

internal static class AccountEndpoints
{
    public static void MapAccounts(this WebApplication app)
    {
        app.MapPost("/api/accounts", (HttpRequest request, AccountService accounts) => Execute(async () =>
        {
            var holder = await RequestReader.ReadField(request, "holder");
            try
            {
                var account = await accounts.CreateAsync(holder, request.HttpContext.RequestAborted);
                return Results.Created("/api/accounts/" + account.Id, account);
            }
            catch (ArgumentException error) when (error.ParamName == "holder")
            {
                return LabProblems.InvalidHolder();
            }
        }));

        app.MapGet("/api/accounts/{id}", (string id, HttpContext context, AccountService accounts) => Execute(async () =>
        {
            var account = await accounts.FindAsync(RequestReader.ReadId(id), context.RequestAborted);
            return account is null ? LabProblems.NotFound() : Results.Ok(account);
        }));

        app.MapPost("/api/accounts/{id}/deposits", (string id, HttpRequest request, AccountService accounts) =>
            Execute(async () =>
            {
                var text = await RequestReader.ReadField(request, "amount");
                MoneyText.ValidateFormat(text);
                var guid = RequestReader.ReadId(id);
                return await ExecuteMovement(() => accounts.ApplyMovementAsync(guid, text, false, request.HttpContext.RequestAborted));
            }));
        app.MapPost("/api/accounts/{id}/withdrawals", (string id, HttpRequest request, AccountService accounts) =>
            Execute(async () =>
            {
                var text = await RequestReader.ReadField(request, "amount");
                MoneyText.ValidateFormat(text);
                var guid = RequestReader.ReadId(id);
                return await ExecuteMovement(() => accounts.ApplyMovementAsync(guid, text, true, request.HttpContext.RequestAborted));
            }));
    }

    private static async Task<IResult> ExecuteMovement(Func<Task<AccountResponse?>> movement)
    {
        try
        {
            var account = await movement();
            return account is null ? LabProblems.NotFound() : Results.Ok(account);
        }
        catch (InsufficientBalanceException)
        {
            return LabProblems.Create(409, "insufficient_balance", "Saldo insuficiente",
                "O saldo disponível é insuficiente para realizar o saque.");
        }
        catch (ArgumentOutOfRangeException)
        {
            return LabProblems.Create(400, "invalid_amount", "Valor inválido",
                "O valor deve ser positivo e equivalente a centavos inteiros.");
        }
        catch (MonetaryPrecisionException)
        {
            return LabProblems.Create(422, "insufficient_precision", "Precisão insuficiente",
                "O resultado da operação não pode ser representado exatamente.");
        }
        catch (OverflowException)
        {
            return LabProblems.Create(422, "capacity_exceeded", "Capacidade excedida",
                "O resultado da operação excederia a capacidade numérica.");
        }
    }

    private static async Task<IResult> Execute(Func<Task<IResult>> operation)
    {
        try { return await operation(); }
        catch (InvalidRequestException error) { return error.ToResult(); }
    }
}
