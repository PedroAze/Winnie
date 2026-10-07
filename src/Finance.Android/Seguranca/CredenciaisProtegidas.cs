using Android.Content;
using Android.Security.Keystore;
using Java.Security;
using Javax.Crypto;
using Javax.Crypto.Spec;
using System.Text;
using System.Text.Json;
using Finance.Mobile.Core.Api;
namespace Finance.Android.Seguranca;
public sealed class CredenciaisProtegidas(Context context) : ICredenciais
{
    private readonly string arquivo = Path.Combine(context.FilesDir!.AbsolutePath, "sessao.cifrada");
    public Tokens? Ler()
    {
        if (!File.Exists(arquivo)) return null;
        try { return JsonSerializer.Deserialize<Tokens>(Encoding.UTF8.GetString(Cofre.Abrir(File.ReadAllBytes(arquivo), "finance.tokens"))); }
        catch (Exception ex) when (ex is Java.Security.GeneralSecurityException or JsonException or ArgumentException)
        { throw new InvalidOperationException("Credenciais locais indisponiveis. Encerre a sessao local e entre novamente."); }
    }
    public void Salvar(Tokens tokens)
    {
        var encrypted = Cofre.Cifrar(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(tokens)), "finance.tokens");
        File.WriteAllBytes(arquivo + ".tmp", encrypted); File.Move(arquivo + ".tmp", arquivo, true);
    }
    public void Limpar() { if (File.Exists(arquivo)) File.Delete(arquivo); }
}
public static class Cofre
{
    private static readonly object gate = new();
    private static IKey Chave(string alias, bool criar)
    {
        var store = KeyStore.GetInstance("AndroidKeyStore")!; store.Load(null);
        if (!store.ContainsAlias(alias))
        {
            if (!criar) throw new InvalidOperationException("Chave local perdida. Nao e possivel abrir os dados.");
            var generator = KeyGenerator.GetInstance(KeyProperties.KeyAlgorithmAes, "AndroidKeyStore")!;
            generator.Init(new KeyGenParameterSpec.Builder(alias, KeyStorePurpose.Encrypt | KeyStorePurpose.Decrypt)
                .SetBlockModes(KeyProperties.BlockModeGcm).SetEncryptionPaddings(KeyProperties.EncryptionPaddingNone).Build());
            generator.GenerateKey();
        }
        return store.GetKey(alias, null)!;
    }
    public static byte[] Cifrar(byte[] texto, string alias)
    {
        lock (gate)
        {
            using var cipher = Cipher.GetInstance("AES/GCM/NoPadding")!;
            cipher.Init(CipherMode.EncryptMode, Chave(alias, true));
            return cipher.GetIV()!.Concat(cipher.DoFinal(texto)!).ToArray();
        }
    }
    public static byte[] Abrir(byte[] dados, string alias)
    {
        if (dados.Length < 28) throw new ArgumentException("Conteudo cifrado invalido.");
        lock (gate)
        {
            using var cipher = Cipher.GetInstance("AES/GCM/NoPadding")!;
            cipher.Init(CipherMode.DecryptMode, Chave(alias, false), new GCMParameterSpec(128, dados[..12]));
            return cipher.DoFinal(dados[12..])!;
        }
    }
}
