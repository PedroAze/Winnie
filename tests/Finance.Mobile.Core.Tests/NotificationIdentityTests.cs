using Finance.Mobile.Core.Capture;
namespace Finance.Mobile.Core.Tests;
public class NotificationIdentityTests
{
    [Fact] public void UnchangedCallbackKeepsIdentityAndOriginalDay()
    {
        var now = DateTimeOffset.Parse("2026-10-04T23:59:00-03:00");
        var first = NotificationIdentity.Receive(null, 1, "hash", now);
        Assert.Equal(first, NotificationIdentity.Receive(first, 1, "hash", now.AddDays(1)));
    }
    [Fact] public void RemovalAndRepublishDoNotMergeEqualPurchases()
    {
        var first = NotificationIdentity.Receive(null, 1, "hash", DateTimeOffset.Now);
        var second = NotificationIdentity.Receive(first with { Removed = true }, 1, "hash", DateTimeOffset.Now);
        Assert.NotEqual(first.EventId, second.EventId); Assert.Null(second.Related);
    }
    [Fact] public void UpdateCreatesRelatedIdentityWithoutChangingThePreviousOne()
    {
        var first = NotificationIdentity.Receive(null, 1, "hash", DateTimeOffset.Now);
        var next = NotificationIdentity.Receive(first, 2, "outro", DateTimeOffset.Now);
        Assert.NotEqual(first.EventId, next.EventId); Assert.Equal(first.EventId, next.Related);
        Assert.Equal("hash", first.Hash);
    }
}
