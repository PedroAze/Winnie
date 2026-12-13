namespace Finance.Mobile.Core.Api;
public sealed record Tokens(string AccessToken, string RefreshToken);
public interface ITokenStore { Tokens? Read(); void Save(Tokens tokens); void Clear(); }
public sealed class Session(ITokenStore tokenStore)
{
    public Tokens? Current => tokenStore.Read();
    public long Generation { get; private set; }
    public bool Renew(Tokens previous, Tokens replacement) { if (Current != previous) return false; tokenStore.Save(replacement); return true; }
    public bool RevocationPending { get; private set; }
    public void SignIn(Tokens tokens)
    {
        if (string.IsNullOrWhiteSpace(tokens.AccessToken) || string.IsNullOrWhiteSpace(tokens.RefreshToken))
            throw new ArgumentException("Both the access and the refresh token are required.", nameof(tokens));
        tokenStore.Save(tokens); Generation++; RevocationPending = false;
    }
    public async Task SignOut(Func<Tokens, Task> revoke)
    {
        var tokens = Current;
        tokenStore.Clear(); Generation++; RevocationPending = tokens is not null;
        if (tokens is null) return;
        try { await revoke(tokens); RevocationPending = false; }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { }
    }
}
