using Finance.Infrastructure.Assistente;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Collections.Concurrent;

namespace Finance.Api.Tests.Assistente;

internal interface IAssistenteFixture
{
    string ConnectionString { get; }
    string Provedor { get; }
    RelogioTeste Relogio { get; }
    CaixaEmailTeste Emails { get; }
}

// Cada cenário recebe um banco PostgreSQL exclusivo e descartável; nunca usa o banco pessoal.
internal class AssistenteFixture : IDisposable, IAssistenteFixture
{
    private readonly NpgsqlConnectionStringBuilder _admin;
    private bool _created;
    public string DatabaseName { get; } = "finance_tests_" + Guid.NewGuid().ToString("N");
    public string ConnectionString { get; }
    public string Provedor => "PostgreSql";
    public RelogioTeste Relogio { get; } = new();
    public CaixaEmailTeste Emails { get; } = new();
    public PessoaTeste PessoaA { get; } = PessoaTeste.Nova();
    public PessoaTeste PessoaB { get; } = PessoaTeste.Nova();

    public AssistenteFixture(bool migrar = true)
    {
        var origem = Environment.GetEnvironmentVariable("FINANCE_TEST_POSTGRES")
            ?? throw new InvalidOperationException("Defina FINANCE_TEST_POSTGRES para executar os testes do assistente com PostgreSQL local.");
        _admin = new NpgsqlConnectionStringBuilder(origem) { Database = "postgres", Pooling = false };
        ConnectionString = new NpgsqlConnectionStringBuilder(origem) { Database = DatabaseName, Pooling = false }.ConnectionString;

        using var connection = new NpgsqlConnection(_admin.ConnectionString);
        connection.Open();
        using var command = new NpgsqlCommand($"CREATE DATABASE \"{DatabaseName}\"", connection);
        command.ExecuteNonQuery();
        _created = true;
        if (migrar)
        {
            try
            {
                using var db = MigrationContext();
                db.Database.Migrate();
            }
            catch
            {
                Dispose();
                throw;
            }
        }
    }

    private AssistentePostgreSqlDbContext MigrationContext() => new(
        new DbContextOptionsBuilder<AssistentePostgreSqlDbContext>().UseNpgsql(ConnectionString).Options);

    public AssistenteDbContext Context() => new(
        new DbContextOptionsBuilder<AssistenteDbContext>().UseNpgsql(ConnectionString).Options);

    public void ValidarPropriedade(string database)
    {
        if (!_created || !string.Equals(database, DatabaseName, StringComparison.Ordinal)
            || !database.StartsWith("finance_tests_", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A fixture só pode limpar o banco PostgreSQL que criou.");
        }
    }

    public void Dispose()
    {
        if (!_created) return;
        ValidarPropriedade(DatabaseName);
        using var connection = new NpgsqlConnection(_admin.ConnectionString);
        connection.Open();
        using var command = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{DatabaseName}\" WITH (FORCE)", connection);
        command.ExecuteNonQuery();
        _created = false;
    }
}

internal sealed record PessoaTeste(string Email, string Senha)
{
    public static PessoaTeste Nova() => new($"pessoa-{Guid.NewGuid():N}@example.test", "Teste!" + Guid.NewGuid().ToString("N") + "Aa1");
}

internal sealed class RelogioTeste : TimeProvider
{
    private DateTimeOffset _utcNow = new(2026, 10, 3, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => _utcNow;
    public void Avancar(TimeSpan tempo)
    {
        if (tempo < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(tempo));
        _utcNow += tempo;
    }
}

internal sealed class CaixaEmailTeste
{
    private readonly ConcurrentQueue<(string Email, string Finalidade, string Conteudo)> _mensagens = new();
    public void Receber(string email, string finalidade, string conteudo) => _mensagens.Enqueue((email, finalidade, conteudo));
    public string[] Ler(string email, string finalidade) => _mensagens
        .Where(m => m.Email == email && m.Finalidade == finalidade).Select(m => m.Conteudo).ToArray();
}

internal sealed class EmailSenderTeste<TUser>(CaixaEmailTeste caixa) : IEmailSender<TUser> where TUser : class
{
    public Task SendConfirmationLinkAsync(TUser user, string email, string confirmationLink)
    { caixa.Receber(email, "confirmacao", confirmationLink); return Task.CompletedTask; }
    public Task SendPasswordResetLinkAsync(TUser user, string email, string resetLink)
    { caixa.Receber(email, "recuperacao-link", resetLink); return Task.CompletedTask; }
    public Task SendPasswordResetCodeAsync(TUser user, string email, string resetCode)
    { caixa.Receber(email, "recuperacao-codigo", resetCode); return Task.CompletedTask; }
}
