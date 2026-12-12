using Finance.Domain.Assistant;

namespace Finance.Domain.Tests.Assistant;

public sealed class InstallationTests
{
    private static readonly DateTimeOffset Now = new(2026, 10, 3, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void StartsInactiveForItsPerson()
    {
        var personId = Guid.NewGuid();

        var installation = new Installation(Guid.NewGuid(), personId);

        Assert.False(installation.IsActive);
        Assert.Equal(personId, installation.PersonId);
    }

    [Fact]
    public void RequiresAPerson()
        => Assert.Throws<ArgumentException>(() => new Installation(Guid.NewGuid(), Guid.Empty));

    [Fact]
    public void AuthorizesOnlyTheConfiguredBanks()
    {
        var installation = NewInstallation();

        installation.Configure(["nubank"], true, Now);

        Assert.True(installation.Authorizes("nubank"));
        Assert.False(installation.Authorizes("itau"));
    }

    [Fact]
    public void UnsupportedBankKeepsThePreviousConsent()
    {
        var installation = NewInstallation();
        installation.Configure(["nubank"], true, Now);

        Assert.Throws<ArgumentException>(() => installation.Configure(["outro"], false, Now.AddHours(1)));

        Assert.True(installation.Authorizes("nubank"));
        Assert.Equal(Now, installation.ConsentedAt);
    }

    [Fact]
    public void CannotBeActivatedWithoutBanks()
        => Assert.Throws<ArgumentException>(() => NewInstallation().Configure([], true, Now));

    [Fact]
    public void PausedInstallationAuthorizesNothing()
    {
        var installation = NewInstallation();
        installation.Configure(["itau"], true, Now);

        installation.Configure(["itau"], false, Now);

        Assert.False(installation.Authorizes("itau"));
    }

    private static Installation NewInstallation() => new(Guid.NewGuid(), Guid.NewGuid());
}
