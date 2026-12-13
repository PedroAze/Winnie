using System.Text.Json;
using Android.Util;
using Android.Views;
using Android.Webkit;
using Android.Widget;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.ConnectOpenFinanceActivity", Label = "Conectar banco", Exported = false)]
public sealed class ConnectOpenFinanceActivity : Activity
{
    private WebView? _webView;
    private string? _itemIdInProgress;

    protected override async void OnCreate(global::Android.OS.Bundle? state)
    {
        base.OnCreate(state);
#if !DEBUG
        Window?.SetFlags(WindowManagerFlags.Secure, WindowManagerFlags.Secure);
#endif

        var loading = new ProgressBar(this);
        SetContentView(loading);

        try
        {
            var response = await Finance.Android.AppServices.Api.Send(
                HttpMethod.Post,
                "open-finance/connect-token",
                new { });
            var connectToken = response.Data.GetProperty("accessToken").GetString();
            if (string.IsNullOrWhiteSpace(connectToken))
                throw new InvalidOperationException("The API did not return a Connect Token.");

            _webView = new WebView(this);
            _webView.Settings.JavaScriptEnabled = true;
            _webView.Settings.DomStorageEnabled = true;
            _webView.Settings.UserAgentString += " WinnieAndroid";
            CookieManager.Instance?.SetAcceptCookie(true);
            CookieManager.Instance?.SetAcceptThirdPartyCookies(_webView, true);
            _webView.SetWebViewClient(new WidgetWebViewClient(this));
            _webView.SetWebChromeClient(new WidgetChromeClient());
            _webView.AddJavascriptInterface(new WidgetBridge(this), "Winnie");
            SetContentView(_webView);
            _webView.LoadDataWithBaseURL(
                "https://cdn.pluggy.ai/",
                CreatePage(connectToken),
                "text/html",
                "UTF-8",
                null);
        }
        catch (Exception exception) when (exception is Finance.Mobile.Core.Api.ApiFailure
            or HttpRequestException
            or TaskCanceledException
            or InvalidOperationException)
        {
            SetContentView(new TextView(this)
            {
                Text = "Não foi possível iniciar a conexão bancária. Volte e tente novamente.\n\n"
                    + "Confira o logcat com a tag Winnie.Pluggy."
            });
        }
    }

    protected override void OnDestroy()
    {
        _webView?.Destroy();
        _webView = null;
        base.OnDestroy();
    }

    private string CreatePage(string connectToken)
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

    private sealed class WidgetBridge(ConnectOpenFinanceActivity activity) : Java.Lang.Object
    {
        [JavascriptInterface]
        [Java.Interop.Export("connectionCreated")]
        public async void ConnectionCreated(string itemId)
            => await activity.SaveConnectionAsync(itemId);

        [JavascriptInterface]
        [Java.Interop.Export("closed")]
        public void Closed() =>
            activity.RunOnUiThread(activity.Finish);

        [JavascriptInterface]
        [Java.Interop.Export("failed")]
        public void Failed(string message) => activity.ReportFailure(message);
    }

    private async Task SaveConnectionAsync(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId))
        {
            Log.Error("Winnie.Pluggy", "Callback recebido sem itemId.");
            return;
        }

        Log.Debug("Winnie.Pluggy", "Item received; sending it to the backend.");
        try
        {
            await Finance.Android.AppServices.Api.Send(
                HttpMethod.Post,
                "open-finance/connections",
                new { itemId });
            Log.Debug("Winnie.Pluggy", "Connection saved in the backend.");
            RunOnUiThread(() =>
            {
                Toast.MakeText(this, "Banco conectado e salvo no Winnie.", ToastLength.Long)?.Show();
                Finish();
            });
        }
        catch (Exception exception) when (exception is Finance.Mobile.Core.Api.ApiFailure
            or HttpRequestException
            or TaskCanceledException)
        {
            Log.Error("Winnie.Pluggy", $"Failed to save the connection in the backend: {exception.GetType().Name}");
            RunOnUiThread(() =>
                Toast.MakeText(this, "O banco foi autorizado, mas não foi possível salvar a conexão no Winnie.", ToastLength.Long)?.Show());
        }
    }

    private void ReportFailure(string message)
    {
        Log.Error("Winnie.Pluggy", message);
        RunOnUiThread(() => Toast.MakeText(this, message, ToastLength.Long)?.Show());
    }

    private bool TrySaveItem(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId) || _itemIdInProgress == itemId)
            return false;
        _itemIdInProgress = itemId;
        _ = SaveConnectionAsync(itemId);
        return true;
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

    private sealed class WidgetWebViewClient(ConnectOpenFinanceActivity activity) : WebViewClient
    {
        public override void OnPageStarted(WebView? view, string? url, global::Android.Graphics.Bitmap? favicon)
        {
            base.OnPageStarted(view, url, favicon);
            if (url is null || !Uri.TryCreate(url, UriKind.Absolute, out var callbackUri)
                || !callbackUri.AbsolutePath.Equals("/oauthCallback.html", StringComparison.OrdinalIgnoreCase))
                return;

            var itemId = ReadParameter(callbackUri, "itemId");
            if (!string.IsNullOrWhiteSpace(itemId))
            {
                Log.Debug("Winnie.Pluggy", "ItemId detectado no callback OAuth.");
                activity.TrySaveItem(itemId);
            }
        }

        public override bool ShouldOverrideUrlLoading(WebView? view, IWebResourceRequest? request)
        {
            var url = request?.Url?.ToString();
            if (url is not null)
                DetectCallback(url);
            return base.ShouldOverrideUrlLoading(view, request);
        }

        private void DetectCallback(string url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var callbackUri)
                || !callbackUri.AbsolutePath.Equals("/oauthCallback.html", StringComparison.OrdinalIgnoreCase))
                return;
            var itemId = ReadParameter(callbackUri, "itemId");
            if (!string.IsNullOrWhiteSpace(itemId))
                activity.TrySaveItem(itemId);
        }

        public override void OnReceivedError(
            WebView? view,
            IWebResourceRequest? request,
            WebResourceError? error)
        {
            base.OnReceivedError(view, request, error);
            if (request?.IsForMainFrame == true)
            {
                Log.Error("Winnie.Pluggy",
                    $"Falha ao carregar página: {error?.ErrorCode} {error?.Description}");
                activity.RunOnUiThread(() =>
                    Toast.MakeText(activity, "Falha de rede ao carregar o Pluggy Connect.", ToastLength.Long)?.Show());
            }
        }

        public override void OnPageFinished(WebView? view, string? url)
        {
            base.OnPageFinished(view, url);
            Log.Debug("Winnie.Pluggy", $"Pluggy page loaded: {url}");
            view?.EvaluateJavascript(
                "typeof window.PluggyConnect",
                new JavascriptValueCallback());
        }
    }

    private sealed class WidgetChromeClient : WebChromeClient
    {
        public override bool OnConsoleMessage(ConsoleMessage? consoleMessage)
        {
            if (consoleMessage is not null)
                Log.Error("Winnie.Pluggy",
                    $"{consoleMessage.Message()} ({consoleMessage.SourceId()}:{consoleMessage.LineNumber()})");
            return true;
        }
    }

    private sealed class JavascriptValueCallback : Java.Lang.Object, IValueCallback
    {
        public void OnReceiveValue(Java.Lang.Object? value) =>
            Log.Debug("Winnie.Pluggy", $"PluggyConnect available: {value}");
    }
}
