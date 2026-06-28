using SafeVault.Data;
using SafeVault.Models;
using SafeVault.Security;

namespace SafeVault.Services;

public sealed class AuthService
{
    private readonly IUserRepository _users;

    public AuthService(IUserRepository users)
    {
        _users = users;
    }

    public AuthResult Login(string? username, string? password)
    {
        if (!InputValidator.IsValidUsername(username) || string.IsNullOrWhiteSpace(password))
        {
            return AuthResult.Failure();
        }

        var user = _users.GetByUsername(username!.Trim());
        if (user is null)
        {
            return AuthResult.Failure();
        }

        return PasswordHasher.VerifyPassword(password, user.PasswordHash)
            ? AuthResult.Success(user)
            : AuthResult.Failure();
    }
}
