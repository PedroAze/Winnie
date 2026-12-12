using Finance.Domain.Assistant;

namespace Finance.Domain.Tests.Assistant;

public sealed class InstallationTests
{
    private static readonly DateTimeOffset Now = new(2026, 10, 3, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Starts_inactive_for_its_person()
    {
        var personId = Guid.NewGuid();

        var installation = new Installation(Guid.NewGuid(), personId);

        Assert.False(installation.IsActive);
        Assert.Equal(personId, installation.PersonId);
    }

    [Fact]
    public void Requires_a_person()
        => Assert.Throws<ArgumentException>(() => new Installation(Guid.NewGuid(), Guid.Empty));

    [Fact]
    public void Authorizes_only_the_configured_banks()
    {
        var installation = NewInstallation();

        installation.Configure(["nubank"], true, Now);

        Assert.True(installation.Authorizes("nubank"));
        Assert.False(installation.Authorizes("itau"));
    }

    [Fact]
    public void Unsupported_bank_keeps_the_previous_consent()
    {
        var installation = NewInstallation();
        installation.Configure(["nubank"], true, Now);

        Assert.Throws<ArgumentException>(() => installation.Configure(["outro"], false, Now.AddHours(1)));

        Assert.True(installation.Authorizes("nubank"));
        Assert.Equal(Now, installation.ConsentedAt);
    }

    [Fact]
    public void Cannot_be_activated_without_banks()
        => Assert.Throws<ArgumentException>(() => NewInstallation().Configure([], true, Now));

    [Fact]
    public void Paused_installation_authorizes_nothing()
    {
        var installation = NewInstallation();
        installation.Configure(["itau"], true, Now);

        installation.Configure(["itau"], false, Now);

        Assert.False(installation.Authorizes("itau"));
    }

    private static Installation NewInstallation() => new(Guid.NewGuid(), Guid.NewGuid());
}
