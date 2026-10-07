using Microsoft.Data.SqlClient;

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

    public static string ValidarConexao(IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("Assistente");
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Configure ConnectionStrings:Assistente para usar o modo pessoal.");
        try
        {
            var pessoal = new SqlConnectionStringBuilder(connection);
            if (string.IsNullOrWhiteSpace(pessoal.DataSource) || string.IsNullOrWhiteSpace(pessoal.InitialCatalog))
                throw new ArgumentException("Informe servidor e banco.", nameof(configuration));
            var antiga = configuration.GetConnectionString("Finance");
            var catalogoAntigo = string.IsNullOrWhiteSpace(antiga)
                ? "FinanceEstudos" : new SqlConnectionStringBuilder(antiga).InitialCatalog;
            if (string.Equals(pessoal.InitialCatalog, catalogoAntigo, StringComparison.OrdinalIgnoreCase)
                || string.Equals(pessoal.InitialCatalog, "FinanceEstudos", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("O assistente exige catalogo separado do laboratorio.");
            }
            return connection;
        }
        catch (ArgumentException)
        {
            // Nao propagar a excecao do parser, que pode incluir valores de configuracao.
            throw new InvalidOperationException("A configuracao de persistencia pessoal e invalida. Informe servidor e banco.");
        }
    }
}
