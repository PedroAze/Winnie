namespace Finance.Api.Errors;

internal static class ProblemasHttp
{
    public static IResult Criar(int status, string codigo, string titulo, string detalhe) =>
        Results.Problem(statusCode: status, type: "about:blank", title: titulo, detail: detalhe,
            extensions: new Dictionary<string, object?> { ["codigo"] = codigo });

    public static IResult PersistenciaIndisponivel() => Criar(503, "persistencia_indisponivel", "Persistência indisponível",
        "Não foi possível confirmar a operação. Consulte a conta antes de tentar novamente.");

    public static IResult ConcorrenciaPersistente() => Criar(503, "concorrencia_persistente", "Alterações concorrentes",
        "Não foi possível confirmar a operação. Consulte a conta antes de tentar novamente.");

    public static IResult Interno() => Criar(500, "erro_interno", "Erro interno",
        "Não foi possível concluir a solicitação. Consulte a conta antes de tentar novamente.");

    public static IResult NaoEncontrada() => Criar(404, "conta_nao_encontrada", "Conta não encontrada",
        "Não existe uma conta com esse identificador.");

    public static IResult TitularInvalido() => Criar(400, "titular_invalido", "Titular inválido",
        "Informe um nome de titular que não seja vazio ou composto somente por espaços.");

    public static RequisicaoInvalidaException Entrada(string codigo, string detalhe, int status = 400) =>
        new(status, codigo, detalhe);
}

// Apenas falhas contratuais identificadas pelo leitor usam este tipo.
// Exceções inesperadas seguem para o tratador global.
internal sealed class RequisicaoInvalidaException(int status, string codigo, string detalhe) : Exception(detalhe)
{
    public IResult Resultado() => ProblemasHttp.Criar(status, codigo,
        status == 415 ? "Tipo de conteúdo inválido" : "Entrada inválida", Message);
}
