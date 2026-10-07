using Finance.Domain.Assistente;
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
        await using var db = new AssistenteDbContext(new DbContextOptionsBuilder<AssistenteDbContext>().UseSqlServer(banco.ConnectionString).Options);
        await db.Database.MigrateAsync();
        var a = new UsuarioIdentity { UserName = "a", NormalizedUserName = "A" };
        var b = new UsuarioIdentity { UserName = "b", NormalizedUserName = "B" };
        db.Users.AddRange(a, b);
        db.Pessoas.AddRange(new Pessoa(a.Id, "Ana"), new Pessoa(b.Id, "Bia"));
        var instalacao = new Instalacao(Guid.NewGuid(), a.Id);
        db.Instalacoes.Add(instalacao);
        var obs = new Observacao(Guid.NewGuid(), a.Id, instalacao.Id, Guid.NewGuid(), "itau", "fixture.sintetica", banco.Relogio.GetUtcNow(), banco.Relogio.GetUtcNow(), "hmac-fixture");
        obs.AguardarRevisao("formato_nao_validado");
        db.Observacoes.Add(obs);
        var movimento = obs.Confirmar(new(decimal.Parse(texto, System.Globalization.CultureInfo.InvariantCulture), "BRL", "saida", new DateOnly(2026, 10, 3)), banco.Relogio.GetUtcNow());
        db.Movimentacoes.Add(MovimentacaoRegistro.De(movimento));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var salvo = await db.Movimentacoes.IgnoreQueryFilters().SingleAsync();
        Assert.Equal(texto, salvo.Dominio().Valor.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Assert.NotEmpty(salvo.Versao);
        salvo.PessoaId = b.Id;
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        db.ChangeTracker.Clear();
        Assert.Equal(a.Id, (await db.Movimentacoes.IgnoreQueryFilters().SingleAsync()).PessoaId);
        Assert.Empty(await db.Movimentacoes.ToListAsync()); // Sem pessoa autenticada: nenhum registro.
    }
}
