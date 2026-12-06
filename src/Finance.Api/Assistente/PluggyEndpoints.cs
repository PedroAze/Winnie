using Finance.Infrastructure.Assistente;
using Finance.Infrastructure.Pluggy;

namespace Finance.Api.Assistente;

/// <summary>
/// Rotas de Open Finance (Pluggy). Divididas por assunto em arquivos parciais:
/// Conexoes, Sincronizacao, Historico, Categorias e Conciliacao.
/// </summary>
/// <remarks>
/// O isolamento entre pessoas vem do filtro global do <see cref="AssistenteDbContext"/>;
/// a posse da conexão no provedor é revalidada pelo <see cref="PropriedadeOpenFinanceFilter"/>.
/// </remarks>
public static partial class PluggyEndpoints
{
    public static void MapearPluggy(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/assistente/open-finance")
            .RequireAuthorization()
            .AddEndpointFilter<PropriedadeOpenFinanceFilter>();

        MapearConexoes(grupo);
        MapearSincronizacao(grupo);
        MapearHistorico(grupo);
        MapearCategorias(grupo);
        MapearConciliacao(grupo);
    }

    private static IResult NaoAutenticado(HttpContext context)
        => ProblemasAssistente.Erro(context, 401, "nao_autenticado", "Entre novamente para continuar.");

    private static IResult DadosInvalidos(HttpContext context, string mensagem)
        => ProblemasAssistente.Erro(context, 422, "dados_invalidos", mensagem);

    private static IResult NaoEncontrado(HttpContext context, string mensagem)
        => ProblemasAssistente.Erro(context, 404, "nao_encontrado", mensagem);

    /// <summary>
    /// Registra a falha do provedor sem dados pessoais e devolve 503 para o app.
    /// </summary>
    private static IResult PluggyIndisponivel(
        HttpContext context, PluggyDependencyException exception,
        string acao, object? recurso, string mensagemParaPessoa)
    {
        RegistrarFalhaPluggy(context, exception, acao, recurso);
        return ProblemasAssistente.Erro(context, 503, "pluggy_indisponivel", mensagemParaPessoa);
    }

    private static void RegistrarFalhaPluggy(
        HttpContext context, PluggyDependencyException exception, string acao, object? recurso)
    {
        context.RequestServices.GetRequiredService<ILoggerFactory>()
            .CreateLogger("Finance.Pluggy")
            .LogWarning(
                "Falha no Pluggy ao {Acao}. Recurso: {Recurso}; Operacao: {Operacao}; Status do provedor: {Status}; Correlacao: {Correlacao}",
                acao,
                recurso ?? "-",
                exception.Operation ?? acao,
                exception.ProviderStatusCode?.ToString() ?? "desconhecido",
                context.TraceIdentifier);
    }

    /// <summary>
    /// O Pluggy às vezes devolve o próprio nome (ou um genérico) como instituição;
    /// nesses casos vale trocar pelo nome da conta, que costuma identificar o banco.
    /// </summary>
    private static bool EhNomeDoProvedor(string? nome) =>
        string.IsNullOrWhiteSpace(nome)
        || nome.Contains("pluggy", StringComparison.OrdinalIgnoreCase)
        || nome.Equals("Instituição bancária", StringComparison.OrdinalIgnoreCase);

    private static string? MascararNumero(string? numero)
    {
        if (string.IsNullOrWhiteSpace(numero)) return null;
        var normalizado = numero.Trim();
        return normalizado.Length <= 4 ? "••••" : "•••• " + normalizado[^4..];
    }
}

public sealed record RegistrarConexaoRequest(string ItemId, string? Instituicao = null, string? Estado = null);

public sealed record RevisarTransacaoRequest(
    string Revisao,
    string? Categoria = null,
    string? DescricaoPessoal = null,
    bool? RequerConciliacao = null);

public sealed record HistoricoTransacoesQuery(
    int Pagina = 1,
    DateOnly? DataInicial = null,
    DateOnly? DataFinal = null,
    Guid? InstituicaoId = null,
    Guid? ContaId = null,
    string? Sentido = null,
    string? Revisao = null,
    string? Categoria = null,
    string? Busca = null)
{
    public static bool SentidoValido(string? sentido) => string.IsNullOrWhiteSpace(sentido)
        || sentido is "entrada" or "saida";

    public static bool RevisaoValida(string? revisao) => string.IsNullOrWhiteSpace(revisao)
        || revisao is "pendente" or "confirmada" or "descartada" or "requer_conciliacao";
}
