using Finance.Infrastructure.Assistant;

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

    public static AssistantDatabase ValidarConexao(IConfiguration configuration)
    {
        var persistencia = AssistantDatabaseConfiguration.Create(configuration);
        if (string.Equals(persistencia.DatabaseName, "FinanceEstudos", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("O assistente exige catalogo separado do laboratorio.");
        return persistencia;
    }
}
