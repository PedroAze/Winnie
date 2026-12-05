using Finance.Infrastructure.Assistente;

namespace Finance.Api.Assistente;

public static class ConfiguracaoAssistente
{
    public static bool SelecionarModo(IConfiguration configuration)
    {
        var modo = configuration["ModoAplicacao"]?.Trim();
        return modo switch
        {
            null or "" or "Laboratorio" => false,
            "Assistente" => true,
            _ => throw new InvalidOperationException("ModoAplicacao deve ser Laboratorio ou Assistente, exclusivamente.")
        };
    }

    public static PersistenciaAssistente ValidarConexao(IConfiguration configuration)
    {
        var persistencia = ConfiguracaoPersistenciaAssistente.Criar(configuration);
        if (string.Equals(persistencia.NomeBanco, "FinanceEstudos", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("O assistente exige catalogo separado do laboratorio.");
        return persistencia;
    }
}
