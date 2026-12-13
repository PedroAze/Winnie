using Android.Util;
using Android.Views;
using Android.Webkit;
using Finance.Mobile.Core.Presentation;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using AndroidWebView = Android.Webkit.WebView;

namespace Finance.App.Platforms.Android;

/// <summary>
/// The Android side of <see cref="ConnectBankPage"/>, ported from the old
/// ConnectOpenFinanceActivity: WebView settings, the <c>window.Winnie</c> bridge, the OAuth
/// callback detection and the logcat diagnostics (tag Winnie.Pluggy).
/// </summary>
internal static class PluggyWidget
{
    private const string Tag = "Winnie.Pluggy";

    public static void Configure(WebViewHandler handler, ConnectBankPage page)
    {
        var view = handler.PlatformView;
        view.Settings.JavaScriptEnabled = true;
        view.Settings.DomStorageEnabled = true;
        view.Settings.UserAgentString += " WinnieAndroid";
        CookieManager.Instance?.SetAcceptCookie(true);
        CookieManager.Instance?.SetAcceptThirdPartyCookies(view, true);
        view.SetWebViewClient(new Client(handler, page));
        view.SetWebChromeClient(new ChromeClient(handler));
        view.AddJavascriptInterface(new Bridge(page), "Winnie");
    }

    /// <summary>Hides the widget from screenshots and the recent-apps preview (bank login on screen).</summary>
    public static void Protect(bool on)
    {
        var window = Platform.CurrentActivity?.Window;
        if (on) window?.SetFlags(WindowManagerFlags.Secure, WindowManagerFlags.Secure);
        else window?.ClearFlags(WindowManagerFlags.Secure);
    }

    public static void Toast(string message)
    {
        Log.Error(Tag, message);
        MainThread.BeginInvokeOnMainThread(() =>
            global::Android.Widget.Toast.MakeText(Platform.AppContext, message, global::Android.Widget.ToastLength.Long)?.Show());
    }

    // JavaScript calls arrive on a background thread; the page moves them to the main thread.
    private sealed class Bridge(ConnectBankPage page) : Java.Lang.Object
    {
        [JavascriptInterface]
        [Java.Interop.Export("connectionCreated")]
        public void ConnectionCreated(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                Log.Error(Tag, "Callback recebido sem itemId.");
                return;
            }
            Log.Debug(Tag, "Item received; sending it to the backend.");
            page.OnConnectionCreated(itemId);
        }

        [JavascriptInterface]
        [Java.Interop.Export("closed")]
        public void Closed() => page.OnClosed();

        [JavascriptInterface]
        [Java.Interop.Export("failed")]
        public void Failed(string message) => ConnectBankPage.Notify(message);
    }

    // Extends MAUI's own client, so the WebView keeps working as MAUI expects.
    private sealed class Client(WebViewHandler handler, ConnectBankPage page) : MauiWebViewClient(handler)
    {
        public override void OnPageStarted(AndroidWebView? view, string? url, global::Android.Graphics.Bitmap? favicon)
        {
            base.OnPageStarted(view, url, favicon);
            Detect(url, logged: true);
        }

        public override bool ShouldOverrideUrlLoading(AndroidWebView? view, IWebResourceRequest? request)
        {
            Detect(request?.Url?.ToString(), logged: false);
            return base.ShouldOverrideUrlLoading(view, request);
        }

        private void Detect(string? url, bool logged)
        {
            var itemId = PluggyConnectPage.CallbackItemId(url);
            if (itemId is null) return;
            if (logged) Log.Debug(Tag, "ItemId detectado no callback OAuth.");
            page.OnCallback(itemId);
        }

        public override void OnReceivedError(AndroidWebView? view, IWebResourceRequest? request, WebResourceError? error)
        {
            base.OnReceivedError(view, request, error);
            if (request?.IsForMainFrame != true) return;
            Log.Error(Tag, $"Falha ao carregar página: {error?.ErrorCode} {error?.Description}");
            ConnectBankPage.Notify(BankConnectionService.PageFailed);
        }

        public override void OnPageFinished(AndroidWebView? view, string? url)
        {
            base.OnPageFinished(view, url);
            Log.Debug(Tag, $"Pluggy page loaded: {url}");
            view?.EvaluateJavascript("typeof window.PluggyConnect", new ValueCallback());
        }
    }

    private sealed class ChromeClient(WebViewHandler handler) : MauiWebChromeClient(handler)
    {
        public override bool OnConsoleMessage(ConsoleMessage? consoleMessage)
        {
            if (consoleMessage is not null)
                Log.Error(Tag, $"{consoleMessage.Message()} ({consoleMessage.SourceId()}:{consoleMessage.LineNumber()})");
            return true;
        }
    }

    private sealed class ValueCallback : Java.Lang.Object, IValueCallback
    {
        public void OnReceiveValue(Java.Lang.Object? value) => Log.Debug(Tag, $"PluggyConnect available: {value}");
    }
}
