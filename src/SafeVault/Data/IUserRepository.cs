using SafeVault.Models;

namespace SafeVault.Data;

public interface IUserRepository
{
    User? GetByUsername(string username);
    void Add(User user);
}
