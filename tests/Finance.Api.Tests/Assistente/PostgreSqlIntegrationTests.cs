using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Assistant.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System.Net;
using System.Net.Http.Json;

namespace Finance.Api.Tests.Assistente;

public sealed class PostgreSqlFactAttribute : FactAttribute
{
    public PostgreSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("FINANCE_TEST_POSTGRES")))
            Skip = "Defina FINANCE_TEST_POSTGRES para executar a integração PostgreSQL.";
    }
}

public class PostgreSqlIntegrationTests
{
    [PostgreSqlFact]
    [Trait("Banco", "PostgreSql")]
    public async Task Migration_pessoal_persiste_valor_e_versao_em_banco_temporario()
    {
        var origem = Environment.GetEnvironmentVariable("FINANCE_TEST_POSTGRES")!;
        var nomeBanco = "finance_tests_" + Guid.NewGuid().ToString("N");
        var admin = new NpgsqlConnectionStringBuilder(origem) { Database = "postgres", Pooling = false };
        var destino = new NpgsqlConnectionStringBuilder(origem) { Database = nomeBanco, Pooling = false };

        await using var conexao = new NpgsqlConnection(admin.ConnectionString);
        await conexao.OpenAsync();
        await using (var criar = new NpgsqlCommand($"CREATE DATABASE \"{nomeBanco}\"", conexao))
            await criar.ExecuteNonQueryAsync();

        try
        {
            var options = new DbContextOptionsBuilder<AssistantDbContext>()
                .UseNpgsql(destino.ConnectionString).Options;
            await using var db = new AssistantDbContext(options);
            await db.Database.MigrateAsync();

            var pessoa = new ApplicationUser { UserName = "teste@example.test", NormalizedUserName = "TESTE@EXAMPLE.TEST" };
            var perfil = new Person(pessoa.Id, "Pessoa de teste");
            var instalacao = new Installation(Guid.NewGuid(), pessoa.Id);
            var agora = DateTimeOffset.UtcNow;
            var observacao = new CapturedNotification(Guid.NewGuid(), pessoa.Id, instalacao.Id, Guid.NewGuid(), "itau", "fixture.postgres", agora, agora, "hmac-fixture");
            observacao.AwaitReview("formato_nao_validado");
            var movimento = observacao.Confirm(new(123.45m, "BRL", "outflow", new DateOnly(2026, 10, 23)), agora);

            db.Users.Add(pessoa);
            db.People.Add(perfil);
            db.Installations.Add(instalacao);
            db.CapturedNotifications.Add(observacao);
            db.PersonalTransactions.Add(PersonalTransactionRecord.From(movimento));
            await db.SaveChangesAsync();

            var salvo = await db.PersonalTransactions.IgnoreQueryFilters().SingleAsync();
            Assert.Equal(123.45m, salvo.ToDomain().Amount);
            Assert.Equal(8, salvo.Version.Length);
        }
        finally
        {
            await using var remover = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{nomeBanco}\" WITH (FORCE)", conexao);
            await remover.ExecuteNonQueryAsync();
        }
    }

    [PostgreSqlFact]
    [Trait("Banco", "PostgreSql")]
    public async Task Api_autentica_isola_pessoas_e_rejeita_confirmacoes_concorrentes()
    {
        using var banco = new PostgreSqlAssistenteFixture();
        using var api = new ApiAssistenteCenario(banco);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        using var bia = await api.PrepararPessoa(banco.PessoaB, banco, "Bia");

        var perfilAna = await ana.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/assistant/profile");
        var perfilBia = await bia.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/assistant/profile");
        Assert.Equal("Ana", perfilAna.GetProperty("displayName").GetString());
        Assert.Equal("Bia", perfilBia.GetProperty("displayName").GetString());

        var pendenciaId = await SemearPendencia(api, banco);
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistant/pending-reviews/{pendenciaId}")).StatusCode);

        var detalhe = await ana.GetAsync($"/api/assistant/pending-reviews/{pendenciaId}");
        var etag = detalhe.Headers.ETag!.ToString();
        var entrada = new { amount = "12.34", currency = "BRL", type = "outflow", date = "2026-10-03", category = "food", source = "Teste", description = "Teste" };
        var respostas = await Task.WhenAll(
            Confirmar(ana, pendenciaId, entrada, etag),
            Confirmar(ana, pendenciaId, entrada, etag));

        Assert.Single(respostas, x => x.StatusCode == HttpStatusCode.OK);
        Assert.All(respostas.Where(x => x.StatusCode != HttpStatusCode.OK), x => Assert.Contains(x.StatusCode, new[] { HttpStatusCode.PreconditionFailed, HttpStatusCode.NotFound }));
        await using var db = banco.Context();
        Assert.Single(await db.PersonalTransactions.IgnoreQueryFilters().ToListAsync());
    }

    // O domínio aponta a propriedade em inglês; a resposta tem de apontar o campo do JSON enviado.
    [PostgreSqlFact]
    [Trait("Banco", "PostgreSql")]
    public async Task Confirmacao_invalida_aponta_o_campo_da_requisicao()
    {
        using var banco = new PostgreSqlAssistenteFixture();
        using var api = new ApiAssistenteCenario(banco);
        using var ana = await api.PrepararPessoa(banco.PessoaA, banco, "Ana");
        var pendenciaId = await SemearPendencia(api, banco);
        var etag = (await ana.GetAsync($"/api/assistant/pending-reviews/{pendenciaId}")).Headers.ETag!.ToString();

        var casos = new (object Entrada, string Codigo, string Campo)[]
        {
            (new { amount = (string?)null, currency = "BRL", type = "outflow", date = "2026-10-03" }, "invalid_amount", "amount"),
            (new { amount = "12.34", currency = "BRL", type = "outflow", date = "03/10/2026" }, "invalid_input", "date"),
            (new { amount = "12.34", currency = "BRL", type = "outflow", date = "2026-10-03", category = "inexistente" }, "invalid_input", "category"),
            (new { amount = "12.34", currency = "USD", type = "outflow", date = "2026-10-03" }, "invalid_input", "currency"),
        };
        foreach (var (entrada, codigo, campo) in casos)
        {
            var resposta = await Confirmar(ana, pendenciaId, entrada, etag);
            var problema = await resposta.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
            Assert.Equal(codigo, problema.GetProperty("code").GetString());
            Assert.Equal($"Campo invalido: {campo}.", problema.GetProperty("detail").GetString());
        }
    }

    private static async Task<Guid> SemearPendencia(ApiAssistenteCenario api, PostgreSqlAssistenteFixture banco)
    {
        await using var db = banco.Context();
        var pessoa = await db.Users.SingleAsync(x => x.Email == banco.PessoaA.Email);
        var instalacao = new Installation(Guid.NewGuid(), pessoa.Id);
        var agora = banco.Relogio.GetUtcNow();
        var observacao = new CapturedNotification(Guid.NewGuid(), pessoa.Id, instalacao.Id, Guid.NewGuid(), "nubank", "fixture.postgres", agora, agora, "hmac-fixture");
        observacao.AwaitReview("formato_nao_validado");
        db.Installations.Add(instalacao);
        db.CapturedNotifications.Add(observacao);
        using var escopo = api.Factory.Services.CreateScope();
        var protecao = escopo.ServiceProvider.GetRequiredService<NotificationTextProtector>();
        db.Entry(observacao).Property<string?>("ProtectedText").CurrentValue = protecao.Protect(pessoa.Id, observacao.Id, "evidencia sintetica");
        await db.SaveChangesAsync();
        return observacao.Id;
    }

    private static Task<HttpResponseMessage> Confirmar(HttpClient client, Guid id, object entrada, string etag)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"/api/assistant/pending-reviews/{id}/confirmation") { Content = JsonContent.Create(entrada) };
        request.Headers.TryAddWithoutValidation("If-Match", etag);
        return client.SendAsync(request);
    }
}
