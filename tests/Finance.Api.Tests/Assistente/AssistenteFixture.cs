using Finance.Infrastructure.Assistente;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace Finance.Api.Tests.Assistente;

// Banco vazio proprio: migrations pessoais serao aplicadas em T019, nunca as do laboratorio.
internal sealed class AssistenteFixture : IDisposable
{
    private readonly string _admin;
    private bool _created;
    public string DatabaseName { get; } = "FinanceTests_" + Guid.NewGuid().ToString("N");
    public string ConnectionString { get; }
    public RelogioTeste Relogio { get; } = new();
    public CaixaEmailTeste Emails { get; } = new();
    public PessoaTeste PessoaA { get; } = PessoaTeste.Nova();
    public PessoaTeste PessoaB { get; } = PessoaTeste.Nova();

    public AssistenteFixture(bool migrar = true)
    {
        _admin = SqlServerFixture.ValidarConexaoAdministrativa(Environment.GetEnvironmentVariable("FINANCE_TEST_SQLSERVER"));
        ConnectionString = new SqlConnectionStringBuilder(_admin) { InitialCatalog = DatabaseName, Pooling = false }.ConnectionString;
        using var connection = new SqlConnection(_admin);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE [{DatabaseName}]";
        command.ExecuteNonQuery();
        _created = true;
        if (migrar)
        {
            try { using var db = Context(); db.Database.Migrate(); }
            catch { Dispose(); throw; }
        }
    }

    public AssistenteDbContext Context() => new(new DbContextOptionsBuilder<AssistenteDbContext>().UseSqlServer(ConnectionString).Options);

    public void ValidarPropriedade(string database)
    {
        if (!_created || !string.Equals(database, DatabaseName, StringComparison.Ordinal)
            || !database.StartsWith("FinanceTests_", StringComparison.Ordinal))
            throw new InvalidOperationException("A fixture so pode limpar o banco que criou.");
    }

    public void Dispose()
    {
        if (!_created) return;
        ValidarPropriedade(DatabaseName);
        using var connection = new SqlConnection(_admin);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{DatabaseName}]";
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
