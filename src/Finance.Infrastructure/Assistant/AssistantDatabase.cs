using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Finance.Infrastructure.Assistente;

/// <summary>Conexão validada com o banco PostgreSQL do assistente.</summary>
public sealed record PersistenciaAssistente(string ConnectionString, string NomeBanco)
{
    public void Configurar(DbContextOptionsBuilder options) => options.UseNpgsql(ConnectionString);
}

public static class ConfiguracaoPersistenciaAssistente
{
    private static readonly string[] BancosReservados =
        ["FinanceEstudos", "postgres", "template0", "template1"];

    public static PersistenciaAssistente Criar(IConfiguration configuration) =>
        Criar(configuration.GetConnectionString("Assistente"), configuration["Assistente:Banco:Provedor"]);

    /// <param name="nomeProvedor">
    /// Opcional e só aceita "PostgreSql". Continua sendo lido para que uma configuração
    /// antiga com "SqlServer" falhe na subida, em vez de ser ignorada sem aviso.
    /// </param>
    public static PersistenciaAssistente Criar(string? connectionString, string? nomeProvedor)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configure ConnectionStrings:Assistente para usar o modo pessoal.");

        switch (nomeProvedor?.Trim())
        {
            case null or "" or "PostgreSql":
                break;
            case "SqlServer":
                throw new InvalidOperationException(
                    "O assistente usa só PostgreSQL desde 06/12/2026. Remova Assistente:Banco:Provedor=SqlServer e aponte ConnectionStrings:Assistente para o PostgreSQL.");
            default:
                throw new InvalidOperationException("Assistente:Banco:Provedor, se informado, deve ser PostgreSql.");
        }

        try
        {
            var nomeBanco = new NpgsqlConnectionStringBuilder(connectionString).Database;
            if (string.IsNullOrWhiteSpace(nomeBanco) || BancosReservados.Contains(nomeBanco, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("Informe um catalogo pessoal separado.");

            return new(connectionString, nomeBanco);
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException("A configuracao de persistencia pessoal e invalida. Informe servidor e banco.");
        }
    }

    public static PersistenciaAssistente CriarParaMigrations() => Criar(
        Environment.GetEnvironmentVariable("ConnectionStrings__Assistente"),
        Environment.GetEnvironmentVariable("Assistente__Banco__Provedor"));
}
