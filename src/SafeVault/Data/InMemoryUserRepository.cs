using SafeVault.Models;

namespace SafeVault.Data;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<string, User> _users = new(StringComparer.OrdinalIgnoreCase);

    public User? GetByUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return null;
        }

        return _users.TryGetValue(username.Trim(), out var user) ? user : null;
    }

    public void Add(User user)
    {
        _users[user.Username] = user;
    }
}
