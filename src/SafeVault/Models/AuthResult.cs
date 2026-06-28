namespace SafeVault.Models;

public sealed class AuthResult
{
    public bool IsAuthenticated { get; init; }
    public User? User { get; init; }
    public string Message { get; init; } = string.Empty;

    public static AuthResult Success(User user) => new()
    {
        IsAuthenticated = true,
        User = user,
        Message = "Login successful."
    };

    public static AuthResult Failure(string message = "Invalid username or password.") => new()
    {
        IsAuthenticated = false,
        User = null,
        Message = message
    };
}
