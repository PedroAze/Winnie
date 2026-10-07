using Android.Content;

namespace Finance.Android.Preferencias;

public sealed class DisplayPreferencesStore
{
    private const string NomeArquivo = "winnie_display_preferences";
    private const string ChaveOcultarValores = "ocultarValores";
    private const string ChaveTema = "tema";
    private const string ChaveUltimaSecao = "ultimaSecao";

    private readonly ISharedPreferences _preferences;

    public DisplayPreferencesStore(Context context)
    {
        _preferences = context.GetSharedPreferences(NomeArquivo, FileCreationMode.Private)
            ?? throw new InvalidOperationException("Não foi possível abrir as preferências visuais.");
    }

    public bool OcultarValores => _preferences.GetBoolean(ChaveOcultarValores, false);
    public string Tema => _preferences.GetString(ChaveTema, "escuro") ?? "escuro";
    public string UltimaSecao => _preferences.GetString(ChaveUltimaSecao, "overview") ?? "overview";

    public void SalvarOcultarValores(bool valor) =>
        _preferences.Edit()?.PutBoolean(ChaveOcultarValores, valor)?.Apply();

    public void SalvarTema(string tema)
    {
        if (string.IsNullOrWhiteSpace(tema))
            throw new ArgumentException("O tema deve ser informado.", nameof(tema));
        _preferences.Edit()?.PutString(ChaveTema, tema)?.Apply();
    }

    public void SalvarUltimaSecao(string secao)
    {
        if (string.IsNullOrWhiteSpace(secao))
            throw new ArgumentException("A seção deve ser informada.", nameof(secao));
        _preferences.Edit()?.PutString(ChaveUltimaSecao, secao)?.Apply();
    }

    public void Limpar()
    {
        _preferences.Edit()?.Clear()?.Apply();
    }
}
