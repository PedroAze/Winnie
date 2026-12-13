namespace Finance.App.Api;

/// <summary>
/// Turns the network errors that <c>AndroidMessageHandler</c> lets through as other types into
/// <see cref="HttpRequestException"/>, the failure every screen already handles as "API out of reach".
/// </summary>
/// <remarks>
/// A refused connection already comes as <see cref="HttpRequestException"/>, but a connection that
/// fails while the app is open (seen when the adb bridge restarts) comes as
/// <see cref="System.Net.WebException"/> ("Failed to connect to localhost"): the handler maps Java's
/// <c>ConnectException</c> to that old type. No screen catches it, so the new app showed Blazor's
/// error banner and the old one would crash. Java I/O errors are mapped too, as the same family.
/// Found on the S24 during spec 020, T019.
/// The old app compiles this same file (linked in Finance.Android.csproj); it goes away with it.
/// </remarks>
public sealed class NetworkFailureHandler(HttpMessageHandler inner) : DelegatingHandler(inner)
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            return await base.SendAsync(request, cancellationToken);
        }
        catch (Exception failure) when (failure is System.Net.WebException or Java.IO.IOException)
        {
            throw new HttpRequestException(failure.Message, failure);
        }
    }
}
