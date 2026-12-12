namespace Finance.Api.Tests.Lab;
public class DatabaseIsolationTests
{
    [Fact]
    public void RejectsAManualDatabaseAndMissingConfiguration()
    {
        Assert.Throws<InvalidOperationException>(() => SqlServerFixture.ValidateAdminConnection(
            "Server=.\\SQLEXPRESS;Database=FinanceEstudos;Integrated Security=True"));
        Assert.Throws<InvalidOperationException>(() => SqlServerFixture.ValidateAdminConnection(null));
    }
    [Fact]
    public void CleanupKeepsAnotherFixturesDatabase()
    {
        using var sentinel = new SqlServerFixture();
        using (var another = new SqlServerFixture())
        {
            Assert.Throws<InvalidOperationException>(() => another.ValidateOwnership(sentinel.DatabaseName));
            Assert.Throws<InvalidOperationException>(() => another.ValidateOwnership("FinanceEstudos"));
        }
        using var db = sentinel.Context();
        Assert.True(db.Database.CanConnect());
        Assert.Empty(db.Accounts);
    }
}
