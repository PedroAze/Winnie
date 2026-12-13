using Android.Util;
using Android.Views;
using Android.Webkit;
using Android.Widget;
using Finance.Mobile.Core.Presentation;

namespace Finance.Android.Screens;

[Activity(Name = "br.com.finance.assistente.ConnectOpenFinanceActivity", Label = "Conectar banco", Exported = false)]
public sealed class ConnectOpenFinanceActivity : Activity
{
    private readonly BankConnectionService _connection = new(Finance.Android.AppServices.Api);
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
            var connectToken = await _connection.CreateConnectTokenAsync();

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
                PluggyConnectPage.BaseUrl,
                PluggyConnectPage.Create(connectToken),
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
                Text = BankConnectionService.StartFailed + "\n\n"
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
            await _connection.SaveAsync(itemId);
            Log.Debug("Winnie.Pluggy", "Connection saved in the backend.");
            RunOnUiThread(() =>
            {
                Toast.MakeText(this, BankConnectionService.Saved, ToastLength.Long)?.Show();
                Finish();
            });
        }
        catch (Exception exception) when (exception is Finance.Mobile.Core.Api.ApiFailure
            or HttpRequestException
            or TaskCanceledException)
        {
            Log.Error("Winnie.Pluggy", $"Failed to save the connection in the backend: {exception.GetType().Name}");
            RunOnUiThread(() =>
                Toast.MakeText(this, BankConnectionService.SaveFailed, ToastLength.Long)?.Show());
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

    private sealed class WidgetWebViewClient(ConnectOpenFinanceActivity activity) : WebViewClient
    {
        public override void OnPageStarted(WebView? view, string? url, global::Android.Graphics.Bitmap? favicon)
        {
            base.OnPageStarted(view, url, favicon);
            var itemId = PluggyConnectPage.CallbackItemId(url);
            if (itemId is not null)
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
            var itemId = PluggyConnectPage.CallbackItemId(url);
            if (itemId is not null)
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
                    Toast.MakeText(activity, BankConnectionService.PageFailed, ToastLength.Long)?.Show());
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
