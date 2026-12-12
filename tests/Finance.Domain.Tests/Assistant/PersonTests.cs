using Finance.Domain.Assistant;

namespace Finance.Domain.Tests.Assistant;

public sealed class PersonTests
{
    [Fact]
    public void DisplayNameIsTrimmed()
        => Assert.Equal("Ana", new Person(Guid.NewGuid(), " Ana ").DisplayName);

    [Fact]
    public void RequiresAnId()
        => Assert.Throws<ArgumentException>(() => new Person(Guid.Empty, "Ana"));

    [Fact]
    public void AcceptsANameOf100Characters()
        => Assert.Equal(100, new Person(Guid.NewGuid(), new string('a', 100)).DisplayName.Length);

    [Fact]
    public void RejectsANameLongerThan100Characters()
        => Assert.Throws<ArgumentException>(() => new Person(Guid.NewGuid(), new string('a', 101)));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void BlankNameKeepsThePreviousOne(string blank)
    {
        var person = new Person(Guid.NewGuid(), "Ana");

        Assert.Throws<ArgumentException>(() => person.Rename(blank));

        Assert.Equal("Ana", person.DisplayName);
    }
}
