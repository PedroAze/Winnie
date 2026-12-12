namespace Finance.Mobile.Core.Capture;
public sealed record Occurrence(Guid EventId, long PostTime, string Hash, DateTimeOffset FirstReceivedAt, bool Removed, Guid? Related);
public static class NotificationIdentity
{
    public static Occurrence Receive(Occurrence? previous, long postTime, string hash, DateTimeOffset now) 
    {
        if (previous is { Removed: false } && previous.PostTime == postTime && previous.Hash == hash) return previous;
        return new(Guid.NewGuid(), postTime, hash, now, false, previous is { Removed: false } ? previous.EventId : null);
    }
}
