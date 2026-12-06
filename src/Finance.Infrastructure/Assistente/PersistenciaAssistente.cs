using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Finance.Infrastructure.Assistente;

public enum ProvedorBancoAssistente
{
    SqlServer,
    PostgreSql
}

public sealed record PersistenciaAssistente(
    ProvedorBancoAssistente Provedor,
    string ConnectionString,
    string NomeBanco)
{
    public void Configurar(DbContextOptionsBuilder options)
    {
        if (Provedor == ProvedorBancoAssistente.PostgreSql)
            options.UseNpgsql(ConnectionString);
        else
            options.UseSqlServer(ConnectionString);
    }
}

public static class ConfiguracaoPersistenciaAssistente
{
    public static PersistenciaAssistente Criar(IConfiguration configuration) =>
        Criar(configuration.GetConnectionString("Assistente"), configuration["Assistente:Banco:Provedor"]);

    public static PersistenciaAssistente Criar(string? connectionString, string? nomeProvedor)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configure ConnectionStrings:Assistente para usar o modo pessoal.");

        // PostgreSQL é o padrão: é o banco do assistente desde 23/10/2026, local e na Oracle.
        // SQL Server continua possível, mas só declarado.
        var provedor = nomeProvedor?.Trim() switch
        {
            null or "" or "PostgreSql" => ProvedorBancoAssistente.PostgreSql,
            "SqlServer" => ProvedorBancoAssistente.SqlServer,
            _ => throw new InvalidOperationException("Assistente:Banco:Provedor deve ser SqlServer ou PostgreSql.")
        };

        try
        {
            var nomeBanco = provedor == ProvedorBancoAssistente.PostgreSql
                ? new NpgsqlConnectionStringBuilder(connectionString).Database
                : new SqlConnectionStringBuilder(connectionString).InitialCatalog;

            if (string.IsNullOrWhiteSpace(nomeBanco)
                || new[] { "FinanceEstudos", "master", "tempdb", "model", "msdb", "postgres", "template0", "template1" }
                    .Contains(nomeBanco, StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Informe um catalogo pessoal separado.");
            }

            return new(provedor, connectionString, nomeBanco);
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
