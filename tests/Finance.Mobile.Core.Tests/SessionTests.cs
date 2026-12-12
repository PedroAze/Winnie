using Finance.Mobile.Core.Api;
namespace Finance.Mobile.Core.Tests;
public class SessionTests
{
    private sealed class InMemoryStore : ITokenStore
    {
        public Tokens? Amount;
        public Tokens? Read() => Amount;
        public void Save(Tokens tokens) => Amount = tokens;
        public void Clear() => Amount = null;
    }
    [Fact] public async Task LogoutClearsBeforeTheNetworkAndReportsOfflineFailure()
    {
        var store = new InMemoryStore(); var session = new Session(store);
        session.SignIn(new("acesso", "refresh"));
        await session.SignOut(tokens => { Assert.Null(session.Current); throw new HttpRequestException(); });
        Assert.Null(store.Amount); Assert.True(session.RevocationPending);
    }
    [Fact] public async Task OnlineLogoutSendsThePreviousTokenAndClearsTheSession()
    {
        var session = new Session(new InMemoryStore()); session.SignIn(new("anterior", "refresh"));
        await session.SignOut(tokens => { Assert.Equal("anterior", tokens.AccessToken); return Task.CompletedTask; });
        Assert.Null(session.Current); Assert.False(session.RevocationPending);
    }
    [Fact] public void NewPersonDoesNotReusePreviousCredentials()
    {
        var session = new Session(new InMemoryStore()); session.SignIn(new("A", "RA")); session.SignIn(new("B", "RB"));
        Assert.Equal("B", session.Current!.AccessToken); Assert.Equal("RB", session.Current.RefreshToken);
    }
    [Fact] public void EmptyTokenDoesNotChangeAValidSession()
    {
        var session = new Session(new InMemoryStore()); session.SignIn(new("A", "RA"));
        Assert.Throws<ArgumentException>(() => session.SignIn(new("", "RB")));
        Assert.Equal("A", session.Current!.AccessToken);
    }
}
