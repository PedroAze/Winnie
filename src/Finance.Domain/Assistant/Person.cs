namespace Finance.Domain.Assistant;

public sealed class Person
{
    public Guid Id { get; private set; }
    public string DisplayName { get; private set; } = "";

    private Person() { }

    public Person(Guid id, string displayName)
    {
        if (id == Guid.Empty) throw new ArgumentException("The id is required.", nameof(id));
        Rename(displayName);
        Id = id;
    }

    public void Rename(string displayName)
    {
        ArgumentNullException.ThrowIfNull(displayName);
        var trimmed = displayName.Trim();
        if (trimmed.Length is < 1 or > 100)
            throw new ArgumentException("The name must have between 1 and 100 characters.", nameof(displayName));
        DisplayName = trimmed;
    }
}
