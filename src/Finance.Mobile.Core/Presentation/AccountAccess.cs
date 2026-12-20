using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>The field a message is about, so the screen can point at it.</summary>
public enum AccessField { Email, Password, Code }

/// <summary>A field that must be fixed before sending, and what to tell the person.</summary>
public sealed record AccessProblem(AccessField Field, string Message);

/// <summary>
/// Creating an account and recovering a forgotten password, before any session exists.
/// Used by the old SignUpActivity and PasswordRecoveryActivity and by the new pages.
/// </summary>
/// <remarks>
/// The email and the code are sent without surrounding spaces; passwords go as typed, because a
/// space can be part of a password. Failures are thrown: the screen says what could not be done.
/// The API answers the same way whether the email exists or not, and so do the messages here.
/// </remarks>
public sealed class AccountAccessService(AssistantClient api)
{
    public const string EmailRequired = "Informe seu email.";
    public const string PasswordRequired = "Informe uma senha.";
    public const string CodeRequired = "Informe o código recebido.";
    public const string NewPasswordRequired = "Informe a nova senha.";
    public const string PasswordRule = "Senha do assistente: pelo menos 6 caracteres, com maiúscula, minúscula, número e símbolo.";
    public const string NewPasswordRule = "Nova senha: pelo menos 6 caracteres, com maiúscula, minúscula, número e símbolo.";
    public const string WeakPassword = "A senha precisa de pelo menos 6 caracteres, com maiúscula, minúscula, número e símbolo.";
    public const string Registered = "Cadastro enviado. Confirme o email na caixa local do PC (Mailpit) e volte para entrar.";
    public const string ConfirmationResent = "Se houver confirmação pendente, confira a caixa de email no PC.";
    public const string CodeRequested = "Se o cadastro permitir, o código será enviado. Confira a caixa local do PC (Mailpit).";
    public const string PasswordChanged = "Senha alterada. Volte para entrar com a nova senha.";

    private const int MinimumPasswordLength = 6;

    public static AccessProblem? CheckSignUp(string? email, string? password) =>
        Missing(email, AccessField.Email, EmailRequired)
        ?? Missing(password, AccessField.Password, PasswordRequired);

    public static AccessProblem? CheckEmail(string? email) =>
        Missing(email, AccessField.Email, EmailRequired);

    public static AccessProblem? CheckReset(string? email, string? code, string? newPassword) =>
        Missing(email, AccessField.Email, EmailRequired)
        ?? Missing(code, AccessField.Code, CodeRequired)
        ?? Missing(newPassword, AccessField.Password, NewPasswordRequired);

    /// <summary>
    /// The API's default password rule (ASP.NET Core Identity), checked before sending: the API answers
    /// a weak password with a generic "confira os campos", which does not say what is wrong.
    /// </summary>
    /// <remarks>
    /// Identity counts only A–Z, a–z and 0–9 as letters and digits, so an accented letter counts as a
    /// symbol. The check copies that, or it would refuse passwords the API accepts.
    /// </remarks>
    /// <returns><see cref="WeakPassword"/>, or null when the password follows the rule.</returns>
    public static string? CheckPasswordRule(string? password)
    {
        if (password is null || password.Length < MinimumPasswordLength) return WeakPassword;
        var hasUpper = password.Any(c => c is >= 'A' and <= 'Z');
        var hasLower = password.Any(c => c is >= 'a' and <= 'z');
        var hasDigit = password.Any(c => c is >= '0' and <= '9');
        var hasSymbol = password.Any(c => c is not (>= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9'));
        return hasUpper && hasLower && hasDigit && hasSymbol ? null : WeakPassword;
    }

    public Task RegisterAsync(string email, string password) =>
        Post("auth/register", new { email = email.Trim(), password });

    public Task ResendConfirmationAsync(string email) =>
        Post("auth/resendConfirmationEmail", new { email = email.Trim() });

    public Task RequestResetCodeAsync(string email) =>
        Post("auth/forgotPassword", new { email = email.Trim() });

    public Task ResetPasswordAsync(string email, string code, string newPassword) =>
        Post("auth/resetPassword", new { email = email.Trim(), resetCode = code.Trim(), newPassword });

    private static AccessProblem? Missing(string? value, AccessField field, string message) =>
        string.IsNullOrWhiteSpace(value) ? new AccessProblem(field, message) : null;

    private Task Post(string route, object body) =>
        api.Send(HttpMethod.Post, route, body, authenticated: false);
}
