using Finance.App.Api;
using Finance.App.Storage;
using Finance.App.Ui;
using Finance.Mobile.Core.Api;
using Finance.Mobile.Core.Presentation;

namespace Finance.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();

        // One session and one API client for the whole app, as in the old AppServices.
        builder.Services.AddSingleton<ITokenStore>(_ => new SecureTokenStore(SecureStorage.Default));
        builder.Services.AddSingleton<Session>();
        builder.Services.AddSingleton(services =>
            new AssistantClient(ApiHttpClient.Create(), services.GetRequiredService<Session>()));
        builder.Services.AddSingleton<SignInService>();
        builder.Services.AddSingleton<AccountAccessService>();
        builder.Services.AddSingleton<DashboardLoader>();
        builder.Services.AddSingleton<MonthlyFlowService>();
        builder.Services.AddSingleton<HistoryService>();
        builder.Services.AddSingleton<TransactionReviewService>();
        builder.Services.AddSingleton<CategoryAnalysisService>();
        builder.Services.AddSingleton<CategoryRulesService>();
        builder.Services.AddSingleton<Finance.App.Ui.History.HistoryState>();
        builder.Services.AddSingleton<ConnectionsService>();
        builder.Services.AddSingleton<Finance.App.Ui.Connections.ConnectionsState>();
        builder.Services.AddSingleton<BankConnectionService>();
        builder.Services.AddSingleton<ProfileService>();
        builder.Services.AddSingleton<IBankConnector, BankConnector>();
        builder.Services.AddSingleton<IDisplaySettings>(_ => new PreferencesDisplaySettings(Preferences.Default));

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        return builder.Build();
    }
}
