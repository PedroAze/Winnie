using System.Text.Json;
using Android.Util;
using Android.Views;
using Android.Webkit;
using Android.Widget;

namespace Finance.Android.Telas;

[Activity(Name = "br.com.finance.assistente.ConectarOpenFinanceActivity", Label = "Conectar banco", Exported = false)]
public sealed class ConectarOpenFinanceActivity : Activity
{
    private WebView? _webView;
    private string? _itemIdEmProcessamento;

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
            var response = await Finance.Android.AppServices.Api.Enviar(
                HttpMethod.Post,
                "open-finance/connect-token",
                new { });
            var connectToken = response.Dados.GetProperty("accessToken").GetString();
            if (string.IsNullOrWhiteSpace(connectToken))
                throw new InvalidOperationException("A API não devolveu um Connect Token.");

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
                CriarPagina(connectToken),
                "text/html",
                "UTF-8",
                null);
        }
        catch (Exception exception) when (exception is Finance.Mobile.Core.Api.FalhaApi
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

    private string CriarPagina(string connectToken)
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
                      window.Winnie.falha("A biblioteca do Pluggy não ficou disponível.");
                      return;
                    }
                    const pluggyConnect = new window.PluggyConnect({
                      connectToken: {{token}},
                      includeSandbox: false,
                      onSuccess: (itemData) => {
                        const itemId = itemData?.item?.id;
                        if (itemId) {
                          window.Winnie.conexaoCriada(itemId);
                        } else {
                          window.Winnie.falha("A Pluggy não devolveu o identificador da conexão.");
                        }
                      },
                      onError: (error) => {
                        window.Winnie.falha("A conexão bancária foi cancelada ou falhou.");
                      },
                      onClose: () => {
                        window.Winnie.fechado();
                      }
                    });
                    pluggyConnect.init();
                  } catch (error) {
                    window.Winnie.falha("Não foi possível inicializar o Pluggy Connect.");
                  }
                };
                script.onerror = () => window.Winnie.falha("Não foi possível carregar a biblioteca do Pluggy.");
                document.head.appendChild(script);
              </script>
            </body>
            </html>
            """;
    }

    private sealed class WidgetBridge(ConectarOpenFinanceActivity activity) : Java.Lang.Object
    {
        [JavascriptInterface]
        [Java.Interop.Export("conexaoCriada")]
        public async void ConexaoCriada(string itemId)
            => await activity.SalvarConexaoAsync(itemId);

        [JavascriptInterface]
        [Java.Interop.Export("fechado")]
        public void Fechado() =>
            activity.RunOnUiThread(activity.Finish);

        [JavascriptInterface]
        [Java.Interop.Export("falha")]
        public void Falha(string mensagem) => activity.InformarFalha(mensagem);
    }

    private async Task SalvarConexaoAsync(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId))
        {
            Log.Error("Winnie.Pluggy", "Callback recebido sem itemId.");
            return;
        }

        Log.Debug("Winnie.Pluggy", "Item recebido; enviando para o backend.");
        try
        {
            await Finance.Android.AppServices.Api.Enviar(
                HttpMethod.Post,
                "open-finance/connections",
                new { itemId });
            Log.Debug("Winnie.Pluggy", "Conexão salva no backend com sucesso.");
            RunOnUiThread(() =>
            {
                Toast.MakeText(this, "Banco conectado e salvo no Winnie.", ToastLength.Long)?.Show();
                Finish();
            });
        }
        catch (Exception exception) when (exception is Finance.Mobile.Core.Api.FalhaApi
            or HttpRequestException
            or TaskCanceledException)
        {
            Log.Error("Winnie.Pluggy", $"Falha ao salvar conexão no backend: {exception.GetType().Name}");
            RunOnUiThread(() =>
                Toast.MakeText(this, "O banco foi autorizado, mas não foi possível salvar a conexão no Winnie.", ToastLength.Long)?.Show());
        }
    }

    private void InformarFalha(string mensagem)
    {
        Log.Error("Winnie.Pluggy", mensagem);
        RunOnUiThread(() => Toast.MakeText(this, mensagem, ToastLength.Long)?.Show());
    }

    private bool TentarSalvarItem(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId) || _itemIdEmProcessamento == itemId)
            return false;
        _itemIdEmProcessamento = itemId;
        _ = SalvarConexaoAsync(itemId);
        return true;
    }

    private static string? LerParametro(Uri uri, string nome)
    {
        foreach (var trecho in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var partes = trecho.Split('=', 2);
            if (partes.Length == 2 && string.Equals(partes[0], nome, StringComparison.Ordinal))
                return Uri.UnescapeDataString(partes[1].Replace('+', ' '));
        }
        return null;
    }

    private sealed class WidgetWebViewClient(ConectarOpenFinanceActivity activity) : WebViewClient
    {
        public override void OnPageStarted(WebView? view, string? url, global::Android.Graphics.Bitmap? favicon)
        {
            base.OnPageStarted(view, url, favicon);
            if (url is null || !Uri.TryCreate(url, UriKind.Absolute, out var callbackUri)
                || !callbackUri.AbsolutePath.Equals("/oauthCallback.html", StringComparison.OrdinalIgnoreCase))
                return;

            var itemId = LerParametro(callbackUri, "itemId");
            if (!string.IsNullOrWhiteSpace(itemId))
            {
                Log.Debug("Winnie.Pluggy", "ItemId detectado no callback OAuth.");
                activity.TentarSalvarItem(itemId);
            }
        }

        public override bool ShouldOverrideUrlLoading(WebView? view, IWebResourceRequest? request)
        {
            var url = request?.Url?.ToString();
            if (url is not null)
                DetectarCallback(url);
            return base.ShouldOverrideUrlLoading(view, request);
        }

        private void DetectarCallback(string url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var callbackUri)
                || !callbackUri.AbsolutePath.Equals("/oauthCallback.html", StringComparison.OrdinalIgnoreCase))
                return;
            var itemId = LerParametro(callbackUri, "itemId");
            if (!string.IsNullOrWhiteSpace(itemId))
                activity.TentarSalvarItem(itemId);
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
            Log.Debug("Winnie.Pluggy", $"Página do Pluggy carregada: {url}");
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
            Log.Debug("Winnie.Pluggy", $"PluggyConnect disponível: {value}");
    }
}
