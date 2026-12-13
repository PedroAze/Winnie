using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.App;

/// <summary>
/// The bank connection, as the old ConnectOpenFinanceActivity: asks the API for a Connect Token,
/// opens the widget and saves the item it creates. <see cref="Result"/> completes when the page
/// closes, with true when a connection was saved.
/// </summary>
public partial class ConnectBankPage : ContentPage
{
    private readonly BankConnectionService connection;
    private readonly TaskCompletionSource<bool> result = new();
    private string? itemInProgress;
    private bool started;

    public ConnectBankPage(BankConnectionService connection)
    {
        this.connection = connection;
        InitializeComponent();
    }

    public Task<bool> Result => result.Task;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (started) return;
        started = true;
#if ANDROID && !DEBUG
        Platforms.Android.PluggyWidget.Protect(true);
#endif
        try
        {
            var token = await connection.CreateConnectTokenAsync();
            Widget.Source = new HtmlWebViewSource { Html = PluggyConnectPage.Create(token), BaseUrl = PluggyConnectPage.BaseUrl };
            Widget.IsVisible = true;
        }
        catch (Exception exception) when (exception is ApiFailure or HttpRequestException or TaskCanceledException
            or InvalidOperationException)
        {
            Failure.Text = BankConnectionService.StartFailed + "\n\nConfira o logcat com a tag Winnie.Pluggy.";
            Failure.IsVisible = true;
        }
        finally
        {
            Loading.IsVisible = false;
        }
    }

    // Leaving by the Back key also ends the wait, with nothing saved.
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
#if ANDROID && !DEBUG
        Platforms.Android.PluggyWidget.Protect(false);
#endif
        Widget.Handler?.DisconnectHandler();
        result.TrySetResult(false);
    }

    private void OnWidgetHandlerChanged(object? sender, EventArgs e)
    {
#if ANDROID
        if (Widget.Handler is Microsoft.Maui.Handlers.WebViewHandler handler)
            Platforms.Android.PluggyWidget.Configure(handler, this);
#endif
    }

    /// <summary>The widget's own callback; saved even if the OAuth return saved it already.</summary>
    internal void OnConnectionCreated(string itemId) =>
        MainThread.BeginInvokeOnMainThread(async () => await SaveAsync(itemId));

    /// <summary>The bank's OAuth return; an item already being saved is not sent again.</summary>
    internal void OnCallback(string itemId)
    {
        if (itemInProgress == itemId) return;
        itemInProgress = itemId;
        MainThread.BeginInvokeOnMainThread(async () => await SaveAsync(itemId));
    }

    internal void OnClosed() => MainThread.BeginInvokeOnMainThread(async () => await CloseAsync(saved: false));

    private async Task SaveAsync(string itemId)
    {
        try
        {
            await connection.SaveAsync(itemId);
            await CloseAsync(saved: true);
        }
        catch (Exception exception) when (exception is ApiFailure or HttpRequestException or TaskCanceledException)
        {
            Notify(BankConnectionService.SaveFailed);
        }
    }

    private async Task CloseAsync(bool saved)
    {
        // The widget may report "closed" after a success; the first answer is the one that counts.
        if (!result.TrySetResult(saved)) return;
        if (Navigation.ModalStack.LastOrDefault() == this)
            await Navigation.PopModalAsync();
    }

    internal static void Notify(string message)
    {
#if ANDROID
        Platforms.Android.PluggyWidget.Toast(message);
#endif
    }
}
