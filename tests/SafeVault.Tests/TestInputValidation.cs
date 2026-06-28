using NUnit.Framework;
using SafeVault.Security;

namespace SafeVault.Tests;

[TestFixture]
public sealed class TestInputValidation
{
    [Test]
    public void ValidUsername_ReturnsTrue()
    {
        Assert.That(InputValidator.IsValidUsername("Omar_User-1"), Is.True);
    }

    [Test]
    public void SqlInjectionUsername_ReturnsFalse()
    {
        var attack = "admin' OR '1'='1";

        Assert.That(InputValidator.IsValidUsername(attack), Is.False);
    }

    [Test]
    public void ValidEmail_ReturnsTrue()
    {
        Assert.That(InputValidator.IsValidEmail("omar@example.com"), Is.True);
    }

    [Test]
    public void XssPayload_IsEncodedForHtmlOutput()
    {
        var attack = "<script>alert('xss')</script>";
        var encoded = InputValidator.EncodeForHtml(attack);

        Assert.That(encoded, Does.Not.Contain("<script>"));
        Assert.That(encoded, Does.Contain("&lt;script&gt;"));
    }
}
