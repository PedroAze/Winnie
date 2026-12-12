using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Assistant.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;

namespace Finance.Api.Tests.Assistente;

// A migration TraduzirValoresGravadosParaIngles troca os códigos gravados (estados, tipos, motivos,
// categorias) de português para inglês. O teste desce até antes dela, confere que os dados voltam
// aos códigos antigos, simula valores antigos escritos de outro jeito e sobe de novo.
public class ValoresGravadosMigracaoTests
{
    private const string AntesDaTraducao = "20261212143243_TraduzirEsquemaParaIngles";

    [Fact]
    public async Task Migration_traduz_os_codigos_gravados_e_volta_sem_perder_nada()
    {
        using var banco = new AssistenteFixture();
        await SemearComCodigosNovosAsync(banco);

        await MigrarAsync(banco, AntesDaTraducao);
        Assert.Equal(
            ["-|confirmada,atualizacao_possivelmente_relacionada|pendente", "pessoa|pessoa|saida|alimentacao", "confirmada|Saúde", "Transporte", "autorizada", "desconhecido"],
            await LerValoresAsync(banco));

        // Categorias do Open Finance gravadas sem acento ou em maiúsculas por versões antigas do app.
        await ExecutarAsync(banco, """UPDATE "OpenFinanceTransactions" SET "PersonalCategory" = 'saude'""");
        await ExecutarAsync(banco, """UPDATE "MerchantCategoryRules" SET "Category" = 'TRANSPORTE'""");

        await MigrarAsync(banco, null);
        Assert.Equal(
            ["-|confirmed,possibly_related_update|pending", "person|person|outflow|food", "confirmed|health", "transport", "authorized", "unknown"],
            await LerValoresAsync(banco));
    }

    [Fact]
    public async Task Categoria_fora_da_lista_nao_e_alterada_pela_migration()
    {
        using var banco = new AssistenteFixture();
        await SemearComCodigosNovosAsync(banco);
        await MigrarAsync(banco, AntesDaTraducao);
        await ExecutarAsync(banco, """UPDATE "OpenFinanceTransactions" SET "PersonalCategory" = 'Pets'""");

        await MigrarAsync(banco, null);

        Assert.Equal("confirmed|Pets", (await LerValoresAsync(banco))[2]);
    }

    private static async Task SemearComCodigosNovosAsync(AssistenteFixture banco)
    {
        await using var db = banco.Context();
        var usuario = new ApplicationUser { UserName = "ana", NormalizedUserName = "ANA" };
        db.Users.Add(usuario);
        db.People.Add(new Person(usuario.Id, "Ana"));
        var instalacao = new Installation(Guid.NewGuid(), usuario.Id);
        db.Installations.Add(instalacao);

        var agora = banco.Relogio.GetUtcNow();
        var notificacao = new CapturedNotification(Guid.NewGuid(), usuario.Id, instalacao.Id, Guid.NewGuid(), "itau", "fixture.sintetica", agora, agora, "hmac-fixture");
        notificacao.AwaitReview("unsupported_format"); // some ao confirmar
        db.CapturedNotifications.Add(notificacao);
        var movimento = notificacao.Confirm(new(10m, "BRL", "outflow", new DateOnly(2026, 10, 3), "food"), agora);
        db.PersonalTransactions.Add(PersonalTransactionRecord.From(movimento));
        var pendente = new CapturedNotification(Guid.NewGuid(), usuario.Id, instalacao.Id, Guid.NewGuid(), "itau", "fixture.sintetica", agora, agora, "hmac-fixture");
        pendente.AwaitReview("possibly_related_update");
        db.CapturedNotifications.Add(pendente);

        var conexao = new OpenFinanceConnection(Guid.NewGuid(), usuario.Id, "item-1", "Banco", "authorized", agora);
        var conta = new OpenFinanceAccount(Guid.NewGuid(), usuario.Id, conexao.Id, "acc-1", "unknown", null, null, "Conta", null, 0m, "BRL", agora);
        var transacao = new OpenFinanceTransaction(Guid.NewGuid(), usuario.Id, conta.Id, "t-1", agora, "FARMACIA", -20m, "BRL", "POSTED", "DEBIT", agora);
        transacao.ApplyReview(ReviewStates.Confirmed, "health", null, null);
        db.OpenFinanceConnections.Add(conexao);
        db.OpenFinanceAccounts.Add(conta);
        db.OpenFinanceTransactions.Add(transacao);
        db.MerchantCategoryRules.Add(new MerchantCategoryRule(Guid.NewGuid(), usuario.Id, "UBER", "transport"));
        await db.SaveChangesAsync();
    }

    private static async Task MigrarAsync(AssistenteFixture banco, string? alvo)
    {
        await using var db = banco.Context();
        await db.GetService<IMigrator>().MigrateAsync(alvo);
    }

    private static async Task<List<string>> LerValoresAsync(AssistenteFixture banco)
    {
        string[] consultas =
        [
            """SELECT string_agg(coalesce("Reason", '-') || '|' || "Status", ',' ORDER BY "Status") FROM "CapturedNotifications" """,
            """SELECT "Confirmation" || '|' || "DateSource" || '|' || "Type" || '|' || "Category" FROM "PersonalTransactions" """,
            """SELECT "Review" || '|' || "PersonalCategory" FROM "OpenFinanceTransactions" """,
            """SELECT "Category" FROM "MerchantCategoryRules" """,
            """SELECT "Status" FROM "OpenFinanceConnections" """,
            """SELECT "Type" FROM "OpenFinanceAccounts" """,
        ];
        var valores = new List<string>();
        await using var connection = new NpgsqlConnection(banco.ConnectionString);
        await connection.OpenAsync();
        foreach (var consulta in consultas)
        {
            await using var command = new NpgsqlCommand(consulta, connection);
            valores.Add((string)(await command.ExecuteScalarAsync())!);
        }
        return valores;
    }

    private static async Task ExecutarAsync(AssistenteFixture banco, string sql)
    {
        await using var connection = new NpgsqlConnection(banco.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
