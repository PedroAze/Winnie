namespace Finance.Api.Errors;

internal static class LabProblems
{
    public static IResult Create(int status, string code, string title, string detail) =>
        Results.Problem(statusCode: status, type: "about:blank", title: title, detail: detail,
            extensions: new Dictionary<string, object?> { ["codigo"] = code });

    public static IResult PersistenceUnavailable() => Create(503, "persistencia_indisponivel", "Persistência indisponível",
        "Não foi possível confirmar a operação. Consulte a conta antes de tentar novamente.");

    public static IResult PersistentConcurrency() => Create(503, "concorrencia_persistente", "Alterações concorrentes",
        "Não foi possível confirmar a operação. Consulte a conta antes de tentar novamente.");

    public static IResult Internal() => Create(500, "erro_interno", "Erro interno",
        "Não foi possível concluir a solicitação. Consulte a conta antes de tentar novamente.");

    public static IResult NotFound() => Create(404, "conta_nao_encontrada", "Conta não encontrada",
        "Não existe uma conta com esse identificador.");

    public static IResult InvalidHolder() => Create(400, "titular_invalido", "Titular inválido",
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
