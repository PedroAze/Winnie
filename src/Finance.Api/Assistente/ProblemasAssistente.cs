namespace Finance.Api.Assistente;

public static class ProblemasAssistente
{
    public static IResult Erro(HttpContext context, int status, string codigo, string detail) => Results.Problem(
        statusCode: status, title: "Solicitacao nao concluida", detail: detail,
        extensions: new Dictionary<string, object?> { ["codigo"] = codigo, ["correlationId"] = context.TraceIdentifier });

    public static IResult Interno(HttpContext context) => Results.Problem(
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Falha ao processar a solicitacao",
        detail: "Nao foi possivel concluir a operacao. Tente novamente.",
        extensions: new Dictionary<string, object?>
        {
            ["codigo"] = "erro_interno",
            ["correlationId"] = context.TraceIdentifier
        });
}
