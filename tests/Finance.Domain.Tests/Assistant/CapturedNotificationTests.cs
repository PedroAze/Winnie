using Finance.Domain.Assistant;
using States = Finance.Domain.Assistant.CapturedNotification.States;

namespace Finance.Domain.Tests.Assistant;

public sealed class CapturedNotificationTests
{
    private static readonly DateTimeOffset ReceivedAt = new(2026, 10, 3, 23, 30, 0, TimeSpan.FromHours(-3));
    private static readonly PersonalTransactionData ValidData = new(10, "BRL", "outflow", new DateOnly(2026, 10, 2));

    [Fact]
    public void InvalidConfirmationKeepsThePendingReview()
    {
        var notification = PendingNotification();

        Assert.ThrowsAny<ArgumentException>(() => notification.Confirm(ValidData with { Amount = 0 }, ReceivedAt));

        Assert.Equal(States.Pending, notification.Status);
        Assert.Equal("dados_incompletos", notification.Reason);
    }

    [Fact]
    public void KeepsTheLocalDateAndInstantOfTheFirstReceipt()
    {
        var notification = PendingNotification();

        Assert.Equal(new DateOnly(2026, 10, 3), notification.LocalReceivedDate);
        Assert.Equal(ReceivedAt, notification.FirstReceivedAt);
    }

    [Fact]
    public void ConfirmationCreatesATransactionDatedByThePerson()
    {
        var notification = PendingNotification();

        var transaction = notification.Confirm(ValidData, ReceivedAt);

        Assert.Equal(States.Confirmed, notification.Status);
        Assert.Equal(PersonalTransaction.ConfirmedByPerson, transaction.DateSource);
    }

    [Fact]
    public void ConfirmedNotificationCannotBeReviewedOrConfirmedAgain()
    {
        var notification = PendingNotification();
        notification.Confirm(ValidData, ReceivedAt);

        Assert.Throws<InvalidOperationException>(() => notification.AwaitReview("reprocessar"));
        Assert.Throws<InvalidOperationException>(() => notification.Confirm(ValidData, ReceivedAt));
    }

    [Fact]
    public void DeletingTheTransactionMarksTheNotificationDeleted()
    {
        var notification = PendingNotification();
        notification.Confirm(ValidData, ReceivedAt);

        notification.DeleteTransaction();

        Assert.Equal(States.Deleted, notification.Status);
    }

    [Fact]
    public void ExpiresExactlyAtTheEndOfTheReviewWindow()
    {
        var notification = PendingNotification();

        Assert.False(notification.Expire(ReceivedAt + CapturedNotification.ReviewWindow - TimeSpan.FromTicks(1)));
        Assert.True(notification.Expire(ReceivedAt + CapturedNotification.ReviewWindow));
        Assert.Equal(States.Expired, notification.Status);
    }

    [Fact]
    public void ExpiredNotificationCannotBeConfirmed()
    {
        var notification = PendingNotification();
        var expiry = ReceivedAt + CapturedNotification.ReviewWindow;
        notification.Expire(expiry);

        Assert.Throws<InvalidOperationException>(() => notification.Confirm(ValidData, expiry));
    }

    [Fact]
    public void DiscardedNotificationNeitherExpiresNorReopens()
    {
        var notification = PendingNotification();
        notification.Discard();

        Assert.False(notification.Expire(ReceivedAt.AddDays(31)));
        Assert.Throws<InvalidOperationException>(() => notification.AwaitReview("reprocessar"));
        Assert.Equal(States.Discarded, notification.Status);
    }

    [Fact]
    public void IgnoredNotificationCannotBeReopenedOrConfirmed()
    {
        var notification = NewNotification();
        notification.Ignore();

        Assert.Equal(States.Ignored, notification.Status);
        Assert.Throws<InvalidOperationException>(() => notification.AwaitReview("reprocessar"));
        Assert.Throws<InvalidOperationException>(() => notification.Confirm(ValidData, ReceivedAt));
    }

    private static CapturedNotification PendingNotification()
    {
        var notification = NewNotification();
        notification.AwaitReview("dados_incompletos");
        return notification;
    }

    private static CapturedNotification NewNotification() => new(
        Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
        "nubank", "fixture.sintetica", ReceivedAt, ReceivedAt, "hmac");
}
