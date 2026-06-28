using NUnit.Framework;
using SafeVault.Data;

namespace SafeVault.Tests;

[TestFixture]
public sealed class TestParameterizedQueries
{
    [Test]
    public void FindUserByUsername_UsesParameterPlaceholder()
    {
        var attack = "admin' OR '1'='1";
        var query = SafeUserQueries.FindUserByUsername(attack);

        Assert.That(query.CommandText, Does.Contain("@Username"));
        Assert.That(query.CommandText, Does.Not.Contain(attack));
        Assert.That(query.Parameters["@Username"], Is.EqualTo(attack));
    }

    [Test]
    public void InsertUser_UsesParametersForAllUserValues()
    {
        var query = SafeUserQueries.InsertUser("omar", "omar@example.com", "hashed-password", "user");

        Assert.That(query.CommandText, Does.Contain("@Username"));
        Assert.That(query.CommandText, Does.Contain("@Email"));
        Assert.That(query.CommandText, Does.Contain("@PasswordHash"));
        Assert.That(query.CommandText, Does.Contain("@Role"));
        Assert.That(query.CommandText, Does.Not.Contain("omar@example.com"));
    }
}
