namespace Finance.Api.Errors;

internal static class LabProblems
{
    public static IResult Create(int status, string code, string title, string detail) =>
        Results.Problem(statusCode: status, type: "about:blank", title: title, detail: detail,
            extensions: new Dictionary<string, object?> { ["code"] = code });

    public static IResult PersistenceUnavailable() => Create(503, "persistence_unavailable", "Persistência indisponível",
        "Não foi possível confirmar a operação. Consulte a conta antes de tentar novamente.");

    public static IResult PersistentConcurrency() => Create(503, "persistent_concurrency", "Alterações concorrentes",
        "Não foi possível confirmar a operação. Consulte a conta antes de tentar novamente.");

    public static IResult Internal() => Create(500, "internal_error", "Erro interno",
        "Não foi possível concluir a solicitação. Consulte a conta antes de tentar novamente.");

    public static IResult NotFound() => Create(404, "account_not_found", "Conta não encontrada",
        "Não existe uma conta com esse identificador.");

    public static IResult InvalidHolder() => Create(400, "invalid_holder", "Titular inválido",
        "Informe um nome de titular que não seja vazio ou composto somente por espaços.");

    public static InvalidRequestException InvalidInput(string code, string detail, int status = 400) =>
        new(status, code, detail);
}

// Only contract failures found by the readers use this type.
// Unexpected exceptions go to the global handler.
internal sealed class InvalidRequestException(int status, string code, string detail) : Exception(detail)
{
    public IResult ToResult() => LabProblems.Create(status, code,
        status == 415 ? "Tipo de conteúdo inválido" : "Entrada inválida", Message);
}
