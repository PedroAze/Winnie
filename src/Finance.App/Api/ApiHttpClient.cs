namespace Finance.App.Api;

/// <summary>
/// The HTTP client the app uses to reach the assistant API (FR-007).
/// </summary>
/// <remarks>
/// Same address and timeout as the old app (<c>Finance.Android/AppServices.cs</c>): the API runs on the
/// PC and the phone reaches it through <c>adb reverse tcp:5081 tcp:5081</c>. The Android handler is the
/// one that honors <c>network_security_config.xml</c>, where the local HTTPS certificate is trusted.
/// </remarks>
public static class ApiHttpClient
{
    public static readonly Uri BaseAddress = new("https://localhost:5081/api/assistant/");

    public static HttpClient Create() =>
        new(new NetworkFailureHandler(new Xamarin.Android.Net.AndroidMessageHandler()))
        {
            BaseAddress = BaseAddress,
            Timeout = TimeSpan.FromSeconds(30)
        };
}
