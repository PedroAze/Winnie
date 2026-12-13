using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>What happened when the person tried to sign in, and what to tell them if it failed.</summary>
public sealed record SignInResult(bool Succeeded, string? Message)
{
    public static SignInResult Success { get; } = new(true, null);
    public static SignInResult Failure(string message) => new(false, message);
}

/// <summary>
/// Signs the person in: checks the fields, calls the API and turns a failure into a message.
/// Used by the old login screen and by the new one, so both behave the same.
/// </summary>
public sealed class SignInService(AssistantClient api)
{
    public const string EmailRequired = "Informe seu email.";
    public const string PasswordRequired = "Informe sua senha.";

    public async Task<SignInResult> SignIn(string? email, string? password)
    {
        if (string.IsNullOrWhiteSpace(email)) return SignInResult.Failure(EmailRequired);
        if (string.IsNullOrWhiteSpace(password)) return SignInResult.Failure(PasswordRequired);

        try
        {
            await api.SignIn(email.Trim(), password);
            return SignInResult.Success;
        }
        catch (Exception exception) when (exception is ApiFailure or HttpRequestException or TaskCanceledException)
        {
            return SignInResult.Failure(FailureMessage.Of(exception));
        }
    }
}
