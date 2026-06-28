using NUnit.Framework;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public sealed class TestAuthorization
{
    private readonly AuthorizationService _authorizationService = new();

    [Test]
    public void AdminUser_CanAccessAdminDashboard()
    {
        var admin = new User { Username = "admin", Role = "admin" };

        Assert.That(_authorizationService.CanAccess(admin, "AdminDashboard"), Is.True);
    }

    [Test]
    public void NormalUser_CannotAccessAdminDashboard()
    {
        var user = new User { Username = "student", Role = "user" };

        Assert.That(_authorizationService.CanAccess(user, "AdminDashboard"), Is.False);
    }

    [Test]
    public void UnauthenticatedUser_CannotAccessProtectedFeature()
    {
        Assert.That(_authorizationService.CanAccess(null, "AdminDashboard"), Is.False);
    }

    [Test]
    public void FinanceUser_CanAccessFinancialRecords()
    {
        var financeUser = new User { Username = "finance", Role = "finance" };

        Assert.That(_authorizationService.CanAccess(financeUser, "FinancialRecords"), Is.True);
    }
}
