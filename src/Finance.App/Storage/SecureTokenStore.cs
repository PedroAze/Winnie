using System.Text.Json;
using Finance.Mobile.Core.Api;

namespace Finance.App.Storage;

/// <summary>
/// Keeps the session tokens in the platform secure storage (on Android, the Keystore), as FR-006 asks.
/// </summary>
/// <remarks>
/// <see cref="ITokenStore"/> is synchronous because <see cref="Session"/> reads the tokens before every
/// request, while <see cref="ISecureStorage"/> is asynchronous. The tokens are read once and then kept
/// in memory; only that first read and each save or sign-out wait for the storage.
/// </remarks>
public sealed class SecureTokenStore(ISecureStorage storage) : ITokenStore
{
    private const string Key = "session.tokens";

    private readonly Lock gate = new();
    private Tokens? cached;
    private bool loaded;

    public Tokens? Read()
    {
        lock (gate)
        {
            if (!loaded)
            {
                cached = Load();
                loaded = true;
            }
            return cached;
        }
    }

    public void Save(Tokens tokens)
    {
        lock (gate)
        {
            storage.SetAsync(Key, JsonSerializer.Serialize(tokens)).GetAwaiter().GetResult();
            cached = tokens;
            loaded = true;
        }
    }

    public void Clear()
    {
        lock (gate)
        {
            storage.Remove(Key);
            cached = null;
            loaded = true;
        }
    }

    // A session that cannot be read (Keystore reset, data from an older format) is not an error
    // for the person: it only means signing in again. It is removed so the next read is clean.
    private Tokens? Load()
    {
        try
        {
            var json = storage.GetAsync(Key).GetAwaiter().GetResult();
            return json is null ? null : JsonSerializer.Deserialize<Tokens>(json);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or Java.Security.GeneralSecurityException)
        {
            storage.Remove(Key);
            return null;
        }
    }
}
