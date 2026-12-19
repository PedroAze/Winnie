using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>How the person wants to be called. The API checks the name (1 to 100 characters).</summary>
/// <remarks>Failures are thrown: the screen says what could not be done.</remarks>
public sealed class ProfileService(AssistantClient api)
{
    public const string Loaded = "Perfil carregado.";
    public const string LoadFailed = "Não foi possível carregar o perfil. Tente novamente.";
    public const string Saved = "Perfil salvo.";
    public const string InvalidName = "Informe um nome de 1 a 100 caracteres.";
    private const int MaxNameLength = 100;

    /// <summary>
    /// The API's rule for the name, checked before sending: the API answers a bad name with a
    /// generic "confira os campos", which does not say what is wrong.
    /// </summary>
    /// <returns>The message to show, or null when the name is fine.</returns>
    public static string? Check(string? name) =>
        name?.Trim().Length is >= 1 and <= MaxNameLength ? null : InvalidName;

    public async Task<string?> LoadNameAsync() =>
        (await api.Send(HttpMethod.Get, "profile")).Data.GetProperty("displayName").GetString();

    public Task SaveNameAsync(string? name) =>
        api.Send(HttpMethod.Put, "profile", new { displayName = name });
}
