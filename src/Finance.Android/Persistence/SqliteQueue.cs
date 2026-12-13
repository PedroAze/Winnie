using Android.Content;
using Android.Database.Sqlite;
using Finance.Mobile.Core.Capture;
using Finance.Android.Capture;
using Finance.Android.Security;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
namespace Finance.Android.Persistence;
public sealed class SqliteQueue : SQLiteOpenHelper
{
    public SqliteQueue() : base(Application.Context, "fila.db", null, 1) { }
    public override void OnCreate(SQLiteDatabase? db) => db!.ExecSQL("CREATE TABLE fila(evento TEXT PRIMARY KEY,pessoa TEXT NOT NULL,chave TEXT NOT NULL,post INTEGER NOT NULL,hash TEXT NOT NULL,primeiro TEXT NOT NULL,removida INTEGER NOT NULL DEFAULT 0,relacionado TEXT,payload TEXT,status TEXT NOT NULL DEFAULT 'pendente',erro TEXT NOT NULL DEFAULT '')");
    public override void OnUpgrade(SQLiteDatabase? db, int oldVersion, int newVersion) => throw new InvalidOperationException("No local schema migration is defined.");
    public void Receive(string bank, string package, string key, long post, string title, string text)
    {
        if (!CaptureState.CanCapture()) return;
        var person = CaptureState.Person;
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(title + "\n" + text)));
        var db = WritableDatabase!; db.BeginTransaction();
        try
        {
            using var c = db.RawQuery("SELECT evento,post,hash,primeiro,removida,relacionado FROM fila WHERE pessoa=? AND chave=? ORDER BY rowid DESC LIMIT 1", new[] { person, key });
            Occurrence? previous = c.MoveToFirst() ? new(Guid.Parse(c.GetString(0)!), c.GetLong(1), c.GetString(2)!, DateTimeOffset.Parse(c.GetString(3)!), c.GetInt(4) != 0, c.IsNull(5) ? null : Guid.Parse(c.GetString(5)!)) : null;
            var item = NotificationIdentity.Receive(previous, post, hash, DateTimeOffset.Now);
            if (item == previous) { db.SetTransactionSuccessful(); return; }
            if (CountPending(person) >= 10000) { CaptureState.Error = "Fila cheia. Envie ou descarte pendencias para retomar."; return; }
            var envelope = new { eventId = item.EventId, installationId = Guid.Parse(CaptureState.Installation), bank = bank, package = package, notificationKey = key,
                postTime = post, firstReceivedAt = item.FirstReceivedAt, localReceivedDate = item.FirstReceivedAt.ToString("yyyy-MM-dd"), title = title, text = text, relatedEventId = item.Related };
            var encryptedPayload = Convert.ToBase64String(Vault.Encrypt(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(envelope)), "finance.fila." + person));
            using var values = new ContentValues(); values.Put("evento", item.EventId.ToString()); values.Put("pessoa", person); values.Put("chave", key);
            values.Put("post", post); values.Put("hash", hash); values.Put("primeiro", item.FirstReceivedAt.ToString("O")); values.Put("removida", 0);
            if (item.Related is Guid related) values.Put("relacionado", related.ToString()); values.Put("payload", encryptedPayload);
            db.InsertOrThrow("fila", null, values); db.SetTransactionSuccessful();
        }
        finally { db.EndTransaction(); }
    }
    public int CountPending(string person)
    {
        using var c = ReadableDatabase!.RawQuery("SELECT count(*) FROM fila WHERE pessoa=? AND payload IS NOT NULL", new[] { person }); c.MoveToFirst(); return c.GetInt(0);
    }
    public void RemoveOccurrence(string key)
    { using var v = new ContentValues(); v.Put("removida", 1); WritableDatabase!.Update("fila", v, "pessoa=? AND chave=?", new[] { CaptureState.Person, key }); }
    public (string Id, JsonElement Payload)? Next(string person)
    {
        using var c = ReadableDatabase!.RawQuery("SELECT evento,payload FROM fila WHERE pessoa=? AND status='pendente' AND payload IS NOT NULL ORDER BY rowid LIMIT 1", new[] { person });
        if (!c.MoveToFirst()) return null;
        var text = Encoding.UTF8.GetString(Vault.Open(Convert.FromBase64String(c.GetString(1)!), "finance.fila." + person));
        // Items saved before refactor 4b have their fields in Portuguese.
        return (c.GetString(0)!, NotificationEnvelope.WithCurrentNames(JsonSerializer.Deserialize<JsonElement>(text)));
    }
    public void Acknowledge(string person, string id)
    {
        using var v = new ContentValues(); v.PutNull("payload"); v.Put("status", "reconhecida");
        WritableDatabase!.Update("fila", v, "pessoa=? AND evento=?", new[] { person, id });
    }
    public void Discard(string person)
    {
        using var v = new ContentValues(); v.PutNull("payload"); v.Put("status", "descartada");
        WritableDatabase!.Update("fila", v, "pessoa=?", new[] { person });
    }
}
