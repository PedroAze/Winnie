using Finance.Mobile.Core.Api;
using Finance.Android.Security;
namespace Finance.Android;
public static class AppServices
{
    public static Session Session { get; } = new(new ProtectedCredentials(Application.Context));
    public static AssistantClient Api { get; } = new(new HttpClient(new Finance.App.Api.NetworkFailureHandler(new Xamarin.Android.Net.AndroidMessageHandler()))
    { BaseAddress = new Uri("https://localhost:5081/api/assistant/"), Timeout = TimeSpan.FromSeconds(30) }, Session);
}
