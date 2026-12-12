using Finance.Infrastructure.Assistant;

namespace Finance.Api.Assistant;

public static class AssistantConfiguration
{
    public static bool IsAssistantMode(IConfiguration configuration)
    {
        var mode = configuration["ModoAplicacao"]?.Trim();
        return mode switch
        {
            null or "" or "Laboratorio" => false,
            "Assistente" => true,
            _ => throw new InvalidOperationException("ModoAplicacao must be either Laboratorio or Assistente."),
        };
    }

    public static AssistantDatabase ValidateDatabase(IConfiguration configuration)
    {
        var database = AssistantDatabaseConfiguration.Create(configuration);
        if (string.Equals(database.DatabaseName, "FinanceEstudos", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The assistant needs a database separate from the study lab.");
        return database;
    }
}
