using Finance.Domain.Assistant;

namespace Finance.Domain.Tests.Assistant;

public sealed class PersonTests
{
    [Fact]
    public void Display_name_is_trimmed()
        => Assert.Equal("Ana", new Person(Guid.NewGuid(), " Ana ").DisplayName);

    [Fact]
    public void Requires_an_id()
        => Assert.Throws<ArgumentException>(() => new Person(Guid.Empty, "Ana"));

    [Fact]
    public void Accepts_a_name_of_100_characters()
        => Assert.Equal(100, new Person(Guid.NewGuid(), new string('a', 100)).DisplayName.Length);

    [Fact]
    public void Rejects_a_name_longer_than_100_characters()
        => Assert.Throws<ArgumentException>(() => new Person(Guid.NewGuid(), new string('a', 101)));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Blank_name_keeps_the_previous_one(string blank)
    {
        var person = new Person(Guid.NewGuid(), "Ana");

        Assert.Throws<ArgumentException>(() => person.Rename(blank));

        Assert.Equal("Ana", person.DisplayName);
    }
}
