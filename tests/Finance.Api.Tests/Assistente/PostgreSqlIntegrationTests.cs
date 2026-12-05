using Finance.Domain.Assistente;
using Finance.Infrastructure.Assistente;
using Finance.Infrastructure.Assistente.Persistence;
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
            var options = new DbContextOptionsBuilder<AssistentePostgreSqlDbContext>()
                .UseNpgsql(destino.ConnectionString).Options;
            await using var db = new AssistentePostgreSqlDbContext(options);
            await db.Database.MigrateAsync();

            var pessoa = new UsuarioIdentity { UserName = "teste@example.test", NormalizedUserName = "TESTE@EXAMPLE.TEST" };
            var perfil = new Pessoa(pessoa.Id, "Pessoa de teste");
            var instalacao = new Instalacao(Guid.NewGuid(), pessoa.Id);
            var agora = DateTimeOffset.UtcNow;
            var observacao = new Observacao(Guid.NewGuid(), pessoa.Id, instalacao.Id, Guid.NewGuid(), "itau", "fixture.postgres", agora, agora, "hmac-fixture");
            observacao.AguardarRevisao("formato_nao_validado");
            var movimento = observacao.Confirmar(new(123.45m, "BRL", "saida", new DateOnly(2026, 10, 23)), agora);

            db.Users.Add(pessoa);
            db.Pessoas.Add(perfil);
            db.Instalacoes.Add(instalacao);
            db.Observacoes.Add(observacao);
            db.Movimentacoes.Add(MovimentacaoRegistro.De(movimento));
            await db.SaveChangesAsync();

            var salvo = await db.Movimentacoes.IgnoreQueryFilters().SingleAsync();
            Assert.Equal(123.45m, salvo.Dominio().Valor);
            Assert.Equal(8, salvo.Versao.Length);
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

        var perfilAna = await ana.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/assistente/perfil");
        var perfilBia = await bia.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/assistente/perfil");
        Assert.Equal("Ana", perfilAna.GetProperty("nomeExibicao").GetString());
        Assert.Equal("Bia", perfilBia.GetProperty("nomeExibicao").GetString());

        var pendenciaId = await SemearPendencia(api, banco);
        Assert.Equal(HttpStatusCode.NotFound, (await bia.GetAsync($"/api/assistente/pendencias/{pendenciaId}")).StatusCode);

        var detalhe = await ana.GetAsync($"/api/assistente/pendencias/{pendenciaId}");
        var etag = detalhe.Headers.ETag!.ToString();
        var entrada = new { valor = "12.34", moeda = "BRL", tipo = "saida", data = "2026-10-03", categoria = "alimentacao", fonte = "Teste", descricao = "Teste" };
        var respostas = await Task.WhenAll(
            Confirmar(ana, pendenciaId, entrada, etag),
            Confirmar(ana, pendenciaId, entrada, etag));

        Assert.Single(respostas, x => x.StatusCode == HttpStatusCode.OK);
        Assert.All(respostas.Where(x => x.StatusCode != HttpStatusCode.OK), x => Assert.Contains(x.StatusCode, new[] { HttpStatusCode.PreconditionFailed, HttpStatusCode.NotFound }));
        await using var db = banco.Context();
        Assert.Single(await db.Movimentacoes.IgnoreQueryFilters().ToListAsync());
    }

    private static async Task<Guid> SemearPendencia(ApiAssistenteCenario api, PostgreSqlAssistenteFixture banco)
    {
        await using var db = banco.Context();
        var pessoa = await db.Users.SingleAsync(x => x.Email == banco.PessoaA.Email);
        var instalacao = new Instalacao(Guid.NewGuid(), pessoa.Id);
        var agora = banco.Relogio.GetUtcNow();
        var observacao = new Observacao(Guid.NewGuid(), pessoa.Id, instalacao.Id, Guid.NewGuid(), "nubank", "fixture.postgres", agora, agora, "hmac-fixture");
        observacao.AguardarRevisao("formato_nao_validado");
        db.Instalacoes.Add(instalacao);
        db.Observacoes.Add(observacao);
        using var escopo = api.Factory.Services.CreateScope();
        var protecao = escopo.ServiceProvider.GetRequiredService<ProtecaoObservacoes>();
        db.Entry(observacao).Property<string?>("TextoProtegido").CurrentValue = protecao.Proteger(pessoa.Id, observacao.Id, "evidencia sintetica");
        await db.SaveChangesAsync();
        return observacao.Id;
    }

    private static Task<HttpResponseMessage> Confirmar(HttpClient client, Guid id, object entrada, string etag)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"/api/assistente/pendencias/{id}/confirmacao") { Content = JsonContent.Create(entrada) };
        request.Headers.TryAddWithoutValidation("If-Match", etag);
        return client.SendAsync(request);
    }
}
