using Finance.Domain.Assistant;
using States = Finance.Domain.Assistant.CapturedNotification.States;

namespace Finance.Domain.Tests.Assistant;

public sealed class CapturedNotificationTests
{
    private static readonly DateTimeOffset ReceivedAt = new(2026, 10, 3, 23, 30, 0, TimeSpan.FromHours(-3));
    private static readonly PersonalTransactionData ValidData = new(10, "BRL", "outflow", new DateOnly(2026, 10, 2));

    [Fact]
    public void Invalid_confirmation_keeps_the_pending_review()
    {
        var notification = PendingNotification();

        Assert.ThrowsAny<ArgumentException>(() => notification.Confirm(ValidData with { Amount = 0 }, ReceivedAt));

        Assert.Equal(States.Pending, notification.Status);
        Assert.Equal("dados_incompletos", notification.Reason);
    }

    [Fact]
    public void Keeps_the_local_date_and_instant_of_the_first_receipt()
    {
        var notification = PendingNotification();

        Assert.Equal(new DateOnly(2026, 10, 3), notification.LocalReceivedDate);
        Assert.Equal(ReceivedAt, notification.FirstReceivedAt);
    }

    [Fact]
    public void Confirmation_creates_a_transaction_dated_by_the_person()
    {
        var notification = PendingNotification();

        var transaction = notification.Confirm(ValidData, ReceivedAt);

        Assert.Equal(States.Confirmed, notification.Status);
        Assert.Equal(PersonalTransaction.ConfirmedByPerson, transaction.DateSource);
    }

    [Fact]
    public void Confirmed_notification_cannot_be_reviewed_or_confirmed_again()
    {
        var notification = PendingNotification();
        notification.Confirm(ValidData, ReceivedAt);

        Assert.Throws<InvalidOperationException>(() => notification.AwaitReview("reprocessar"));
        Assert.Throws<InvalidOperationException>(() => notification.Confirm(ValidData, ReceivedAt));
    }

    [Fact]
    public void Deleting_the_transaction_marks_the_notification_deleted()
    {
        var notification = PendingNotification();
        notification.Confirm(ValidData, ReceivedAt);

        notification.DeleteTransaction();

        Assert.Equal(States.Deleted, notification.Status);
    }

    [Fact]
    public void Expires_exactly_at_the_end_of_the_review_window()
    {
        var notification = PendingNotification();

        Assert.False(notification.Expire(ReceivedAt + CapturedNotification.ReviewWindow - TimeSpan.FromTicks(1)));
        Assert.True(notification.Expire(ReceivedAt + CapturedNotification.ReviewWindow));
        Assert.Equal(States.Expired, notification.Status);
    }

    [Fact]
    public void Expired_notification_cannot_be_confirmed()
    {
        var notification = PendingNotification();
        var expiry = ReceivedAt + CapturedNotification.ReviewWindow;
        notification.Expire(expiry);

        Assert.Throws<InvalidOperationException>(() => notification.Confirm(ValidData, expiry));
    }

    [Fact]
    public void Discarded_notification_neither_expires_nor_reopens()
    {
        var notification = PendingNotification();
        notification.Discard();

        Assert.False(notification.Expire(ReceivedAt.AddDays(31)));
        Assert.Throws<InvalidOperationException>(() => notification.AwaitReview("reprocessar"));
        Assert.Equal(States.Discarded, notification.Status);
    }

    [Fact]
    public void Ignored_notification_cannot_be_reopened_or_confirmed()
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
