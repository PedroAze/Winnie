using Finance.Mobile.Core.Api;
using Finance.Android.Seguranca;
namespace Finance.Android;
public static class AppServices
{
    public static Sessao Sessao { get; } = new(new CredenciaisProtegidas(Application.Context));
    public static ClienteAssistente Api { get; } = new(new HttpClient(new Xamarin.Android.Net.AndroidMessageHandler())
    { BaseAddress = new Uri("https://localhost:5081/api/assistente/"), Timeout = TimeSpan.FromSeconds(30) }, Sessao);
}
