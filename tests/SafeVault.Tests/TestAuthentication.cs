using NUnit.Framework;
using SafeVault.Data;
using SafeVault.Models;
using SafeVault.Security;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public sealed class TestAuthentication
{
    private InMemoryUserRepository _repository = null!;
    private AuthService _authService = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new InMemoryUserRepository();
        _repository.Add(new User
        {
            UserId = 1,
            Username = "admin",
            Email = "admin@safevault.test",
            PasswordHash = PasswordHasher.HashPassword("SecurePass123!"),
            Role = "admin"
        });

        _authService = new AuthService(_repository);
    }

    [Test]
    public void Login_WithCorrectCredentials_ReturnsAuthenticatedUser()
    {
        var result = _authService.Login("admin", "SecurePass123!");

        Assert.That(result.IsAuthenticated, Is.True);
        Assert.That(result.User?.Role, Is.EqualTo("admin"));
    }

    [Test]
    public void Login_WithWrongPassword_ReturnsFailure()
    {
        var result = _authService.Login("admin", "wrong-password");

        Assert.That(result.IsAuthenticated, Is.False);
        Assert.That(result.User, Is.Null);
    }

    [Test]
    public void Login_WithUnknownUsername_ReturnsFailure()
    {
        var result = _authService.Login("unknown", "SecurePass123!");

        Assert.That(result.IsAuthenticated, Is.False);
    }

    [Test]
    public void Login_WithSqlInjectionStyleUsername_DoesNotBypassAuthentication()
    {
        var result = _authService.Login("admin' OR '1'='1", "anything");

        Assert.That(result.IsAuthenticated, Is.False);
    }
}
