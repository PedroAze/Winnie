using Android.Content;
using Android.Database.Sqlite;
using Finance.Mobile.Core.Captura;
using Finance.Android.Captura;
using Finance.Android.Seguranca;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
namespace Finance.Android.Persistencia;
public sealed class FilaSqlite : SQLiteOpenHelper
{
    public FilaSqlite() : base(Application.Context, "fila.db", null, 1) { }
    public override void OnCreate(SQLiteDatabase? db) => db!.ExecSQL("CREATE TABLE fila(evento TEXT PRIMARY KEY,pessoa TEXT NOT NULL,chave TEXT NOT NULL,post INTEGER NOT NULL,hash TEXT NOT NULL,primeiro TEXT NOT NULL,removida INTEGER NOT NULL DEFAULT 0,relacionado TEXT,payload TEXT,status TEXT NOT NULL DEFAULT 'pendente',erro TEXT NOT NULL DEFAULT '')");
    public override void OnUpgrade(SQLiteDatabase? db, int oldVersion, int newVersion) => throw new InvalidOperationException("Migracao local nao definida.");
    public void Receber(string banco, string pacote, string chave, long post, string titulo, string texto)
    {
        if (!EstadoCaptura.PodeCapturar()) return;
        var pessoa = EstadoCaptura.Pessoa;
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(titulo + "\n" + texto)));
        var db = WritableDatabase!; db.BeginTransaction();
        try
        {
            using var c = db.RawQuery("SELECT evento,post,hash,primeiro,removida,relacionado FROM fila WHERE pessoa=? AND chave=? ORDER BY rowid DESC LIMIT 1", new[] { pessoa, chave });
            Ocorrencia? anterior = c.MoveToFirst() ? new(Guid.Parse(c.GetString(0)!), c.GetLong(1), c.GetString(2)!, DateTimeOffset.Parse(c.GetString(3)!), c.GetInt(4) != 0, c.IsNull(5) ? null : Guid.Parse(c.GetString(5)!)) : null;
            var item = IdentidadeObservacao.Receber(anterior, post, hash, DateTimeOffset.Now);
            if (item == anterior) { db.SetTransactionSuccessful(); return; }
            if (Contar(pessoa) >= 10000) { EstadoCaptura.Erro = "Fila cheia. Envie ou descarte pendencias para retomar."; return; }
            var envelope = new { eventId = item.EventoId, installationId = Guid.Parse(EstadoCaptura.Instalacao), bank = banco, package = pacote, notificationKey = chave,
                postTime = post, firstReceivedAt = item.PrimeiroRecebimento, localReceivedDate = item.PrimeiroRecebimento.ToString("yyyy-MM-dd"), title = titulo, text = texto, relatedEventId = item.Relacionado };
            var cifrado = Convert.ToBase64String(Cofre.Cifrar(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(envelope)), "finance.fila." + pessoa));
            using var values = new ContentValues(); values.Put("evento", item.EventoId.ToString()); values.Put("pessoa", pessoa); values.Put("chave", chave);
            values.Put("post", post); values.Put("hash", hash); values.Put("primeiro", item.PrimeiroRecebimento.ToString("O")); values.Put("removida", 0);
            if (item.Relacionado is Guid related) values.Put("relacionado", related.ToString()); values.Put("payload", cifrado);
            db.InsertOrThrow("fila", null, values); db.SetTransactionSuccessful();
        }
        finally { db.EndTransaction(); }
    }
    public int Contar(string pessoa)
    {
        using var c = ReadableDatabase!.RawQuery("SELECT count(*) FROM fila WHERE pessoa=? AND payload IS NOT NULL", new[] { pessoa }); c.MoveToFirst(); return c.GetInt(0);
    }
    public void RemoverOcorrencia(string chave)
    { using var v = new ContentValues(); v.Put("removida", 1); WritableDatabase!.Update("fila", v, "pessoa=? AND chave=?", new[] { EstadoCaptura.Pessoa, chave }); }
    public (string Id, JsonElement Payload)? Proximo(string pessoa)
    {
        using var c = ReadableDatabase!.RawQuery("SELECT evento,payload FROM fila WHERE pessoa=? AND status='pendente' AND payload IS NOT NULL ORDER BY rowid LIMIT 1", new[] { pessoa });
        if (!c.MoveToFirst()) return null;
        var texto = Encoding.UTF8.GetString(Cofre.Abrir(Convert.FromBase64String(c.GetString(1)!), "finance.fila." + pessoa));
        // Itens gravados antes do refactor 4b têm os campos em português.
        return (c.GetString(0)!, EnvelopeNotificacao.ComNomesAtuais(JsonSerializer.Deserialize<JsonElement>(texto)));
    }
    public void Reconhecer(string pessoa, string id)
    {
        using var v = new ContentValues(); v.PutNull("payload"); v.Put("status", "reconhecida");
        WritableDatabase!.Update("fila", v, "pessoa=? AND evento=?", new[] { pessoa, id });
    }
    public void Descartar(string pessoa)
    {
        using var v = new ContentValues(); v.PutNull("payload"); v.Put("status", "descartada");
        WritableDatabase!.Update("fila", v, "pessoa=?", new[] { pessoa });
    }
}
