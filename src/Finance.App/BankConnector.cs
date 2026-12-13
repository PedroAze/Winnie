using Finance.App.Ui;
using Finance.Mobile.Core.Presentation;

namespace Finance.App;

/// <summary>Opens <see cref="ConnectBankPage"/> over the Blazor page and waits for it to close.</summary>
public sealed class BankConnector(BankConnectionService connection) : IBankConnector
{
    public async Task<bool> ConnectAsync()
    {
        var host = Application.Current?.Windows.FirstOrDefault()?.Page
            ?? throw new InvalidOperationException("The app has no window to open the bank connection on.");
        var page = new ConnectBankPage(connection);
        await host.Navigation.PushModalAsync(page);
        return await page.Result;
    }
}
