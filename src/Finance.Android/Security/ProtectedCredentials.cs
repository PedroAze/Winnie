using Android.Content;
using Android.Security.Keystore;
using Java.Security;
using Javax.Crypto;
using Javax.Crypto.Spec;
using System.Text;
using System.Text.Json;
using Finance.Mobile.Core.Api;
namespace Finance.Android.Security;
public sealed class ProtectedCredentials(Context context) : ITokenStore
{
    private readonly string filePath = Path.Combine(context.FilesDir!.AbsolutePath, "sessao.cifrada");
    public Tokens? Read()
    {
        if (!File.Exists(filePath)) return null;
        try { return JsonSerializer.Deserialize<Tokens>(Encoding.UTF8.GetString(Vault.Open(File.ReadAllBytes(filePath), "finance.tokens"))); }
        catch (Exception ex) when (ex is Java.Security.GeneralSecurityException or JsonException or ArgumentException)
        { throw new InvalidOperationException("Credenciais locais indisponiveis. Encerre a sessao local e entre novamente."); }
    }
    public void Save(Tokens tokens)
    {
        var encrypted = Vault.Encrypt(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(tokens)), "finance.tokens");
        File.WriteAllBytes(filePath + ".tmp", encrypted); File.Move(filePath + ".tmp", filePath, true);
    }
    public void Clear() { if (File.Exists(filePath)) File.Delete(filePath); }
}
public static class Vault
{
    private static readonly object gate = new();
    private static IKey Key(string alias, bool create)
    {
        var store = KeyStore.GetInstance("AndroidKeyStore")!; store.Load(null);
        if (!store.ContainsAlias(alias))
        {
            if (!create) throw new InvalidOperationException("Chave local perdida. Nao e possivel abrir os dados.");
            var generator = KeyGenerator.GetInstance(KeyProperties.KeyAlgorithmAes, "AndroidKeyStore")!;
            generator.Init(new KeyGenParameterSpec.Builder(alias, KeyStorePurpose.Encrypt | KeyStorePurpose.Decrypt)
                .SetBlockModes(KeyProperties.BlockModeGcm).SetEncryptionPaddings(KeyProperties.EncryptionPaddingNone).Build());
            generator.GenerateKey();
        }
        return store.GetKey(alias, null)!;
    }
    public static byte[] Encrypt(byte[] text, string alias)
    {
        lock (gate)
        {
            using var cipher = Cipher.GetInstance("AES/GCM/NoPadding")!;
            cipher.Init(CipherMode.EncryptMode, Key(alias, true));
            return cipher.GetIV()!.Concat(cipher.DoFinal(text)!).ToArray();
        }
    }
    public static byte[] Open(byte[] data, string alias)
    {
        if (data.Length < 28) throw new ArgumentException("Conteudo cifrado invalido.");
        lock (gate)
        {
            using var cipher = Cipher.GetInstance("AES/GCM/NoPadding")!;
            cipher.Init(CipherMode.DecryptMode, Key(alias, false), new GCMParameterSpec(128, data[..12]));
            return cipher.DoFinal(data[12..])!;
        }
    }
}
