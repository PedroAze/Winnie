namespace Finance.Mobile.Core.Api;
public sealed record Tokens(string AccessToken, string RefreshToken);
public interface ICredenciais { Tokens? Ler(); void Salvar(Tokens tokens); void Limpar(); }
public sealed class Sessao(ICredenciais credenciais)
{
    public Tokens? Atual => credenciais.Ler();
    public long Geracao { get; private set; }
    public bool Renovar(Tokens anterior, Tokens novo) { if (Atual != anterior) return false; credenciais.Salvar(novo); return true; }
    public bool RevogacaoPendente { get; private set; }
    public void Entrar(Tokens tokens)
    {
        if (string.IsNullOrWhiteSpace(tokens.AccessToken) || string.IsNullOrWhiteSpace(tokens.RefreshToken))
            throw new ArgumentException("Credenciais incompletas.", nameof(tokens));
        credenciais.Salvar(tokens); Geracao++; RevogacaoPendente = false;
    }
    public async Task Sair(Func<Tokens, Task> revogar)
    {
        var tokens = Atual;
        credenciais.Limpar(); Geracao++; RevogacaoPendente = tokens is not null;
        if (tokens is null) return;
        try { await revogar(tokens); RevogacaoPendente = false; }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { }
    }
}
