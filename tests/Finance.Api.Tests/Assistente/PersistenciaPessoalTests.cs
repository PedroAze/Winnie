using Finance.Domain.Assistant;
using Finance.Infrastructure.Assistente;
using Finance.Infrastructure.Assistente.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Tests.Assistente;

public class PersistenciaPessoalTests
{
    [Theory]
    [InlineData("79228162514264337593543950335")]
    [InlineData("10000000000000000000000000.01")]
    [InlineData("0.01")]
    public async Task MigrationPessoalPreservaValorMaximoEFkRejeitaVinculoCruzado(string texto)
    {
        using var banco = new AssistenteFixture();
        await using var db = new AssistenteDbContext(new DbContextOptionsBuilder<AssistenteDbContext>().UseNpgsql(banco.ConnectionString).Options);
        var a = new UsuarioIdentity { UserName = "a", NormalizedUserName = "A" };
        var b = new UsuarioIdentity { UserName = "b", NormalizedUserName = "B" };
        db.Users.AddRange(a, b);
        db.People.AddRange(new Person(a.Id, "Ana"), new Person(b.Id, "Bia"));
        var instalacao = new Installation(Guid.NewGuid(), a.Id);
        db.Installations.Add(instalacao);
        var obs = new CapturedNotification(Guid.NewGuid(), a.Id, instalacao.Id, Guid.NewGuid(), "itau", "fixture.sintetica", banco.Relogio.GetUtcNow(), banco.Relogio.GetUtcNow(), "hmac-fixture");
        obs.AwaitReview("formato_nao_validado");
        db.CapturedNotifications.Add(obs);
        var movimento = obs.Confirm(new(decimal.Parse(texto, System.Globalization.CultureInfo.InvariantCulture), "BRL", "saida", new DateOnly(2026, 10, 3)), banco.Relogio.GetUtcNow());
        db.PersonalTransactions.Add(PersonalTransactionRecord.From(movimento));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var salvo = await db.PersonalTransactions.IgnoreQueryFilters().SingleAsync();
        Assert.Equal(texto, salvo.ToDomain().Amount.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Assert.NotEmpty(salvo.Version);
        salvo.PersonId = b.Id;
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        db.ChangeTracker.Clear();
        Assert.Equal(a.Id, (await db.PersonalTransactions.IgnoreQueryFilters().SingleAsync()).PersonId);
        Assert.Empty(await db.PersonalTransactions.ToListAsync()); // Sem pessoa autenticada: nenhum registro.
    }
}
