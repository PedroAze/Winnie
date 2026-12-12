namespace Finance.Api.Assistant;

// Problem details the app understands: "code" is the stable error code it switches on, and
// title/detail are shown to the person, so they stay in Portuguese.
public static class AssistantProblems
{
    public static IResult Error(HttpContext context, int status, string code, string detail) => Results.Problem(
        statusCode: status, title: "Solicitacao nao concluida", detail: detail,
        extensions: new Dictionary<string, object?> { ["code"] = code, ["correlationId"] = context.TraceIdentifier });

    public static IResult Internal(HttpContext context) => Results.Problem(
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Falha ao processar a solicitacao",
        detail: "Nao foi possivel concluir a operacao. Tente novamente.",
        extensions: new Dictionary<string, object?>
        {
            ["code"] = "internal_error",
            ["correlationId"] = context.TraceIdentifier,
        });
}
