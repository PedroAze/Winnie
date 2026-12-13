namespace Finance.App.Ui.Tests;

/// <summary>Stands in for the native Pluggy page: answers as told and counts the openings.</summary>
public sealed class FakeBankConnector : IBankConnector
{
    public bool Connected { get; set; }

    public int Opened { get; private set; }

    public Task<bool> ConnectAsync()
    {
        Opened++;
        return Task.FromResult(Connected);
    }
}
