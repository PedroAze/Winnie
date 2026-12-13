using System.Text.Json;
using Finance.Mobile.Core.Api;

namespace Finance.Mobile.Core.Presentation;

/// <summary>
/// The page that runs the Pluggy Connect widget inside a WebView, and how its OAuth callback is
/// recognized. Both apps load this same page: it talks back through <c>window.Winnie</c>
/// (connectionCreated, closed, failed), which each app provides as a JavaScript interface.
/// </summary>
public static class PluggyConnectPage
{
    /// <summary>
    /// The page is loaded as if it came from Pluggy's CDN, so the widget's own requests and
    /// cookies work as on Pluggy's site.
    /// </summary>
    public const string BaseUrl = "https://cdn.pluggy.ai/";

    /// <summary>The address the bank's OAuth flow returns to, carrying the new item's id.</summary>
    public const string CallbackPath = "/oauthCallback.html";

    /// <summary>
    /// The widget page for one Connect Token. The token goes in as a JSON string, so a quote or
    /// a script tag in it cannot break out of the script.
    /// </summary>
    public static string Create(string connectToken)
    {
        var token = JsonSerializer.Serialize(connectToken);
        return $$"""
            <!doctype html>
            <html lang="pt-BR">
            <head>
              <meta name="viewport" content="width=device-width, initial-scale=1">
              <style>
                body { margin: 0; font-family: sans-serif; color: #172b3a; }
                #erro { padding: 24px; color: #9d242f; }
              </style>
            </head>
            <body>
              <div id="erro"></div>
              <script>
                const script = document.createElement("script");
                script.src = "https://cdn.pluggy.ai/pluggy-connect/v2.8.2/pluggy-connect.js";
                script.onload = () => {
                  try {
                    if (typeof window.PluggyConnect !== "function") {
                      window.Winnie.failed("A biblioteca do Pluggy não ficou disponível.");
                      return;
                    }
                    const pluggyConnect = new window.PluggyConnect({
                      connectToken: {{token}},
                      includeSandbox: false,
                      onSuccess: (itemData) => {
                        const itemId = itemData?.item?.id;
                        if (itemId) {
                          window.Winnie.connectionCreated(itemId);
                        } else {
                          window.Winnie.failed("A Pluggy não devolveu o identificador da conexão.");
                        }
                      },
                      onError: (error) => {
                        window.Winnie.failed("A conexão bancária foi cancelada ou falhou.");
                      },
                      onClose: () => {
                        window.Winnie.closed();
                      }
                    });
                    pluggyConnect.init();
                  } catch (error) {
                    window.Winnie.failed("Não foi possível inicializar o Pluggy Connect.");
                  }
                };
                script.onerror = () => window.Winnie.failed("Não foi possível carregar a biblioteca do Pluggy.");
                document.head.appendChild(script);
              </script>
            </body>
            </html>
            """;
    }

    /// <summary>The item id of an OAuth callback address, or null for any other address.</summary>
    public static string? CallbackItemId(string? url)
    {
        if (url is null || !Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || !uri.AbsolutePath.Equals(CallbackPath, StringComparison.OrdinalIgnoreCase))
            return null;
        var itemId = ReadParameter(uri, "itemId");
        return string.IsNullOrWhiteSpace(itemId) ? null : itemId;
    }

    private static string? ReadParameter(Uri uri, string name)
    {
        foreach (var excerpt in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = excerpt.Split('=', 2);
            if (parts.Length == 2 && string.Equals(parts[0], name, StringComparison.Ordinal))
                return Uri.UnescapeDataString(parts[1].Replace('+', ' '));
        }
        return null;
    }
}

/// <summary>
/// Connecting a bank: a Connect Token to open the widget, and saving the item the widget created.
/// </summary>
/// <remarks>Failures are thrown: the screen says what could not be done.</remarks>
public sealed class BankConnectionService(AssistantClient api)
{
    public const string StartFailed = "Não foi possível iniciar a conexão bancária. Volte e tente novamente.";
    public const string Saved = "Banco conectado e salvo no Winnie.";
    public const string SaveFailed = "O banco foi autorizado, mas não foi possível salvar a conexão no Winnie.";
    public const string PageFailed = "Falha de rede ao carregar o Pluggy Connect.";

    /// <exception cref="InvalidOperationException">The API answered without a token.</exception>
    public async Task<string> CreateConnectTokenAsync()
    {
        var data = (await api.Send(HttpMethod.Post, "open-finance/connect-token", new { })).Data;
        var token = data.GetProperty("accessToken").GetString();
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("The API did not return a Connect Token.");
        return token;
    }

    /// <summary>
    /// Saves the connection in Winnie. Saving the same item again only refreshes it (the API
    /// looks it up by item id), so the widget's callback and the OAuth return may both call this.
    /// </summary>
    public Task SaveAsync(string itemId) =>
        api.Send(HttpMethod.Post, "open-finance/connections", new { itemId });
}
